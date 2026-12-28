public static class PointInPolygon
{
    // Reject boundary points so that a shared border never silently selects a district.
    public static bool Contains(double[][] ring, GeoPoint point)
    {
        var (x, y) = point;
        bool inside = false;
        for (int i = 1; i < ring.Length; i++)
        {
            var a = ring[i-1];
            var b = ring[i];
            var cross = (x-a[0])*(b[1]-a[1]) - (y-a[1])*(b[0]-a[0]);
            if (Math.Abs(cross) < 1e-14 && (x-a[0])*(x-b[0]) <= 0 && (y-a[1])*(y-b[1]) <= 0)
                return false;
            if ((a[1] > y) == (b[1] > y)) continue;
            if (x < a[0] + (b[0]-a[0])*(y-a[1])/(b[1]-a[1])) inside = !inside;
        }
        return inside;
    }
}
