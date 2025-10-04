using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerKoDan.Models;
using ServerKoDan.ThreadPool.BatchAggregator;
using System.Text.Json;

namespace ServerKoDan.Controllers
{
    [ApiController]
    [Route("/go/")]
    public class ApiController : ControllerBase
    {

        private readonly ILogger<ApiController> _logger;
        private readonly dbkodanContext _db;
        private static BatchAggregator _aggregator;

        public ApiController(ILogger<ApiController> logger, dbkodanContext db, BatchAggregator aggregator)
        {
            _logger = logger;
            _db = db;
            _aggregator = aggregator;
        }

        [HttpGet("/test", Name = "Test")]
        public async Task<IEnumerable<string>> Get()
        {
            return await _db.MyUsers
                   .Select(p => p.Name)
                   .ToListAsync();
        }

        [HttpPost("/upload/model", Name = "UploladModel")]
        public async Task<IActionResult> UploadModel([FromBody] JsonElement json)
        {
            object model = null;

            if (json.TryGetProperty("Stamp", out _))
                model = JsonSerializer.Deserialize<MyAuto>(json.GetRawText());
            else if (json.TryGetProperty("Price", out _))
                model = JsonSerializer.Deserialize<MyProduct>(json.GetRawText());
            else if (json.TryGetProperty("Surname", out _))
                model = JsonSerializer.Deserialize<MyUser>(json.GetRawText());
            else
                return BadRequest("Unknown model");

            _aggregator.Enqueue(model);

            return Ok(new { message = "Added to batch" });
        }
    }
}
