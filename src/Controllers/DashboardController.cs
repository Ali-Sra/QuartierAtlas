using Microsoft.AspNetCore.Mvc;

[ApiController, Route("api/atlas")]
public class DashboardController(IStatisticsService stats) : ControllerBase
{
    [HttpGet]
    public DashboardDto Get([FromQuery] FilterDto filter) => stats.Dashboard(filter);
}
