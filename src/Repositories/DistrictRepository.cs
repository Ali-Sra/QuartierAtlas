public class DistrictRepository(IDataImportService source) : IDistrictRepository
{
    public District[] All { get; } = source.Areas();
}
