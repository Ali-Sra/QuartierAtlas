using Microsoft.AspNetCore.Mvc;

[ApiController, Route("api/statistics")]
public class StatisticsController(IStatisticsService stats) : ControllerBase
{
    [HttpGet]
    public StatisticsDto Get([FromQuery] FilterDto filter) => stats.Dashboard(filter).Summary;
}
