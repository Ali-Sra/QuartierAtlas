public class StatisticsServiceTests
{
    [Fact]
    public void EmptyRateIsUndefined() => Assert.Null(StatisticalAnalysis.Summary([]).Rate);

    [Fact]
    public void SampleTotalsAreReproducible()
    {
        var source = new DataImportService(new GeoService());
        var areas = source.Areas();
        var rows = source.Requests(areas);
        Assert.Equal(9,areas.Length);
        Assert.Equal(new StatisticsDto(3257,2547,710,78.2),StatisticalAnalysis.Summary(rows));
        Assert.Equal(240,StatisticalAnalysis.Summary(rows.Where(r=>r.District=="Seegarten")).Open);
    }
}
