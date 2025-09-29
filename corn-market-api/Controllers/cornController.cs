using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;

namespace corn_market_api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class cornController : ControllerBase
    {
        // Here we store the last purchase datetime
        private static readonly ConcurrentDictionary<string, DateTime> _lastClientRequests = new();

        [HttpPost("buy")]
        public IActionResult BuyCorn()
        {
            // this way we get the client IP to use as client id
            var clientId = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            var actualDateAndTime = DateTime.UtcNow;

            if (_lastClientRequests.TryGetValue(clientId, out var lastRequest))
            {
                // We check if  the last request was less than 1 minute ago
                if ((actualDateAndTime - lastRequest).TotalSeconds < 60)
                {
                    return StatusCode(429, new { error = "Too Many Requests! you need to Wait a minute." });
                }
            }

            // Update date and time for the last request
            _lastClientRequests[clientId] = actualDateAndTime;

            return Ok(new { message = "Corn purchased successfully!" });
        }
    }
}
