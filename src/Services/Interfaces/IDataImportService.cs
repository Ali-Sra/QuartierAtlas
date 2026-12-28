public interface IDataImportService
{
    District[] Areas();
    SocialRequest[] Requests(District[] areas);
}
