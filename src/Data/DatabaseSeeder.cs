using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Text.Json;

public static class DatabaseSeeder
{
    static string Sql(string name) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Sql", name + ".sql"));

    public static SocialRequest[] Load(string connection, District[] districts, SocialRequest[] rows)
    {
        using var db = new AppDbContext(connection);
        using var tx = db.Database.BeginTransaction();
        db.Database.ExecuteSqlRaw("SELECT pg_advisory_xact_lock(421098)");
        db.Database.ExecuteSqlRaw(Sql("schema"));
        if (!db.Requests.Any())
        {
            foreach (var area in districts)
            {
                var polygon = JsonSerializer.Serialize(new GeoPolygon("Polygon", [area.Ring]));
                db.Database.ExecuteSqlInterpolated(
                    $"INSERT INTO quartieratlas.districts VALUES ({area.Name},ST_SetSRID(ST_GeomFromGeoJSON({polygon}),4326)) ON CONFLICT DO NOTHING");
            }
            db.Database.ExecuteSqlRaw(Sql("seed"),
                new NpgsqlParameter("payload", JsonSerializer.Serialize(rows, JsonSerializerOptions.Web)));
        }
        db.Database.ExecuteSqlRaw(Sql("views"));
        var result = db.Requests.AsNoTracking().OrderBy(r=>r.Id).ToArray();
        if (!result.SequenceEqual(rows.OrderBy(r=>r.Id)))
            throw new InvalidDataException("Datenbank und Demodaten unterscheiden sich. Neue leere Datenbank verwenden.");
        var mismatches = db.Database.SqlQueryRaw<int>("""
            SELECT count(*)::int AS "Value" FROM quartieratlas.requests r
            JOIN quartieratlas.districts d ON d.name = r.district
            WHERE NOT ST_Contains(d.boundary,r.position)
            """).Single();
        if (mismatches != 0) throw new InvalidDataException("PostGIS-Zuordnung prüfen.");
        tx.Commit();
        return result;
    }
}
