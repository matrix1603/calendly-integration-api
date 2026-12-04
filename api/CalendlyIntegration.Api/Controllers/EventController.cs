using Microsoft.AspNetCore.Mvc;
using CalendlyIntegration.Core.Providers;

namespace CalendlyIntegration.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EventController : ControllerBase
    {
        private readonly ICalendlyProvider _calendlyProvider;

        public EventController(ICalendlyProvider calendlyProvider)
        {
            _calendlyProvider = calendlyProvider;
        }

        [HttpGet("list")]
        public async Task<IActionResult> ListEvents(string token)
        {
            var result = await _calendlyProvider.GeEventsAsync(token);

            return Ok(result);
        }
    }
}