using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
services.AddControllers();
services.AddSingleton<IGeoService, GeoService>();
services.AddSingleton<IDataImportService, DataImportService>();
services.AddSingleton<IDistrictRepository, DistrictRepository>();
services.AddSingleton<IRequestRepository, RequestRepository>();
services.AddSingleton<IStatisticsService, StatisticsService>();
services.AddSingleton<IExportService, ExportService>();

var app = builder.Build();
app.Services.GetRequiredService<IRequestRepository>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
if (OperatingSystem.IsWindows() && Environment.GetEnvironmentVariable("ATLAS_DESKTOP") == "1")
{
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        var url = app.Urls.First(u => u.StartsWith("http://127.0.0.1:"));
        Console.WriteLine($"QuartierAtlas: {url}");
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
        catch (Exception) { Console.WriteLine("Bitte die Adresse im Browser öffnen."); }
    });
}
app.Run();
