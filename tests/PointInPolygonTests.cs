public class PointInPolygonTests
{
    [Theory]
    [InlineData(1,1,true)]
    [InlineData(3,1,false)]
    [InlineData(0,1,false)]
    [InlineData(2,2,false)]
    public void StrictInterior(double x,double y,bool expected)
    {
        double[][] square = [[0,0],[2,0],[2,2],[0,2],[0,0]];
        Assert.Equal(expected, PointInPolygon.Contains(square,new(x,y)));
    }
}
