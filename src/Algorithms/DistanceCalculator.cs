public static class DistanceCalculator
{
    public static double Kilometres(GeoPoint a, GeoPoint b)
    {
        const double rad = Math.PI / 180;
        var h = Math.Pow(Math.Sin((a.Lat-b.Lat)*rad/2), 2)
              + Math.Cos(a.Lat*rad)*Math.Cos(b.Lat*rad)*Math.Pow(Math.Sin((a.Lon-b.Lon)*rad/2), 2);
        return 12742 * Math.Asin(Math.Sqrt(Math.Clamp(h, 0, 1)));
    }
}
