using System.Globalization;
using System.Text.Json;

public class DataImportService(IGeoService geo) : IDataImportService
{
    static string Read(string name) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", name));
    public District[] Areas()
    {
        using var doc = JsonDocument.Parse(Read("GeoJSON/districts.geojson"));
        var areas = doc.RootElement.GetProperty("features").EnumerateArray().Select(feature =>
        {
            var shape = feature.GetProperty("geometry").Deserialize<GeoPolygon>()!;
            var name = feature.GetProperty("properties").GetProperty("name").GetString()!;
            if (shape.type != "Polygon" || shape.coordinates.Length != 1 || string.IsNullOrEmpty(name)
                || !name.All(char.IsLetter)) throw new InvalidDataException("Ungültiges Gebiet.");
            var ring = shape.coordinates[0];
            if (ring.Length < 4 || !ring[0].SequenceEqual(ring[^1]) ||
                ring.Any(p => p.Length != 2 || Math.Abs(p[0])>180 || Math.Abs(p[1])>90))
                throw new InvalidDataException(name);
            return new District(name, ring);
        }).ToArray();
        if (areas.Length == 0 || areas.DistinctBy(a=>a.Name).Count() != areas.Length)
            throw new InvalidDataException("Gebietsliste prüfen.");
        return areas;
    }

    public SocialRequest[] Requests(District[] areas)
    {
        var categories = JsonSerializer.Deserialize<ServiceCategory[]>(Read("JSON/categories.json"),
            JsonSerializerOptions.Web)!.Select(s=>s.Name).ToHashSet();
        using var reader = new StringReader(Read("CSV/requests.csv"));
        if (reader.ReadLine() != "Id;Month;Service;Lon;Lat;Served") throw new InvalidDataException("CSV-Kopf prüfen.");
        var ids = new HashSet<int>();
        var result = new List<SocialRequest>();
        while (reader.ReadLine() is string line)
        {
            var c = line.Split(';');
            if (c.Length != 6 || !int.TryParse(c[0], out int id) || !ids.Add(id) ||
                !int.TryParse(c[1], out int month) || month is < 1 or > 12 ||
                !categories.Contains(c[2]) || c[5] is not ("0" or "1"))
                throw new InvalidDataException($"Ungültiger Datensatz {c[0]}");
            var lon = double.Parse(c[3], NumberStyles.Float, CultureInfo.InvariantCulture);
            var lat = double.Parse(c[4], NumberStyles.Float, CultureInfo.InvariantCulture);
            var district = geo.Locate(new(lon,lat), areas);
            result.Add(new(id, month, c[2], lon, lat, int.Parse(c[5]), district.Name));
        }
        return result.ToArray();
    }
}
