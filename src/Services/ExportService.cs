using System.Text;

public class ExportService(IRequestRepository requests) : IExportService
{
    public byte[] Csv()
    {
        var csv = new StringBuilder("Monat;Angebot;Quartier;Versorgt\r\n");
        foreach (var r in requests.All)
            csv.Append($"{r.Month};{r.Service};{r.District};{r.Served}\r\n");
        return [..Encoding.UTF8.GetPreamble(), ..Encoding.UTF8.GetBytes(csv.ToString())];
    }
}
