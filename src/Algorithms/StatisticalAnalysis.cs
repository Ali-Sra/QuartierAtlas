public static class StatisticalAnalysis
{
    public static StatisticsDto Summary(IEnumerable<SocialRequest> rows)
    {
        int total = 0, served = 0;
        foreach (var row in rows) { total++; served += row.Served; }
        return new(total, served, total-served,
            total == 0 ? null : (double)Math.Round(100m * served / total, 1, MidpointRounding.AwayFromZero));
    }
}
