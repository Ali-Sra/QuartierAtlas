public class GeoService : IGeoService
{
    public District Locate(GeoPoint point, IEnumerable<District> areas)
    {
        var hits = areas.Where(a => PointInPolygon.Contains(a.Ring, point)).Take(2).ToArray();
        return hits.Length == 1 ? hits[0] : throw new InvalidDataException("Keine eindeutige Zuordnung.");
    }
}
