using static StatisticalAnalysis;

public class StatisticsService(IRequestRepository requests, IDistrictRepository districts) : IStatisticsService
{
    public DashboardDto Dashboard(FilterDto filter)
    {
        var (month, service, district) = filter;
        var year = requests.All.Where(r => service == null || r.Service == service).ToArray();
        if (month is < 1 or > 12 || year.Length == 0 ||
            district != null && !districts.All.Any(a => a.Name == district))
            throw new ArgumentException("Unbekannter Filter.");
        var period = year.Where(r => month == null || r.Month == month).ToLookup(r => r.District);
        var focus = year.Where(r => district == null || r.District == district).ToArray();
        return new(
            Summary(focus.Where(r => month == null || r.Month == month)),
            Enumerable.Range(1,12).Select(m => Summary(focus.Where(r => r.Month == m))).ToArray(),
            districts.All.Select(a => new DistrictDto(a.Name,a.Ring,Summary(period[a.Name]))).ToArray());
    }
}
