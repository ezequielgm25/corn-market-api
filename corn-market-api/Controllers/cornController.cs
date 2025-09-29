using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;

namespace corn_market_api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class cornController : ControllerBase
    {
        // Store client requests (key: clientId/IP, value: last request time)
        private static readonly ConcurrentDictionary<string, DateTime> _lastClientRequests = new();

        [HttpPost("buy")]
        public IActionResult BuyCorn()
        {
            // You could also identify clients by auth token or header
            var clientId = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            var now = DateTime.UtcNow;

            if (_lastClientRequests.TryGetValue(clientId, out var lastRequest))
            {
                // We check if  the last request was less than 1 minute ago
                if ((now - lastRequest).TotalSeconds < 60)
                {
                    return StatusCode(429, new { error = "Too Many Requests! you need to Wait a minute." });
                }
            }

            // Update date and time for the last request
            _lastClientRequests[clientId] = now;

            return Ok(new { message = "Corn purchased successfully!" });
        }
    }
}
