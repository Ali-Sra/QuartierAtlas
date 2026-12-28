using Microsoft.AspNetCore.Mvc;

[ApiController, Route("api/requests.csv")]
public class ExportController(IExportService export) : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => File(export.Csv(), "text/csv; charset=utf-8", "QuartierAtlas-2026.csv");
}
