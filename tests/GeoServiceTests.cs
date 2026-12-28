public class GeoServiceTests
{
    [Fact]
    public void RejectsAmbiguityAndMissingAreas()
    {
        var geo = new GeoService();
        var area = new District("A",[[0,0],[2,0],[2,2],[0,2],[0,0]]);
        Assert.Throws<InvalidDataException>(()=>geo.Locate(new(1,1),[area,area]));
        Assert.Throws<InvalidDataException>(()=>geo.Locate(new(3,1),[area]));
        Assert.Equal(area, geo.Locate(new(1,1),[area]));
    }

    [Fact]
    public void OneDegreeAtEquator() =>
        Assert.InRange(DistanceCalculator.Kilometres(new(0,0),new(1,0)),111,112);
}
