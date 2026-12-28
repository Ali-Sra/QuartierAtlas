public class RequestRepository : IRequestRepository
{
    public SocialRequest[] All { get; }
    public RequestRepository(IDataImportService source, IDistrictRepository districts, IConfiguration config)
    {
        var rows = source.Requests(districts.All);
        var connection = config.GetConnectionString("Atlas");
        All = string.IsNullOrWhiteSpace(connection) ? rows :
            DatabaseSeeder.Load(connection, districts.All, rows);
    }
}
