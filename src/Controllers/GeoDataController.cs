using Microsoft.AspNetCore.Mvc;

[ApiController, Route("api")]
public class GeoDataController(IGeoService geo, IDistrictRepository districts) : ControllerBase
{
    [HttpGet("areas.geojson")]
    public IActionResult Areas() => PhysicalFile(Path.Combine(AppContext.BaseDirectory,
        "Data", "GeoJSON", "districts.geojson"), "application/geo+json", "districts.geojson");

    [HttpGet("locate")]
    public IActionResult Locate([FromQuery] double lon, [FromQuery] double lat)
    {
        try
        {
            var district = geo.Locate(new(lon,lat), districts.All);
            var vertices = district.Ring.Skip(1).ToArray();
            var center = new GeoPoint(vertices.Average(p=>p[0]),vertices.Average(p=>p[1]));
            return Ok(new { district.Name, kmToVertexMean = DistanceCalculator.Kilometres(new(lon,lat),center) });
        }
        catch (InvalidDataException) { return NotFound(); }
    }
}
