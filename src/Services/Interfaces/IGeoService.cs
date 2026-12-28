public interface IGeoService
{
    District Locate(GeoPoint point, IEnumerable<District> areas);
}
