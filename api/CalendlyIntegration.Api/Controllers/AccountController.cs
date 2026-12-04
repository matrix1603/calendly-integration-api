using Microsoft.AspNetCore.Mvc;
using CalendlyIntegration.Core.Providers;

namespace CalendlyIntegration.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly ICalendlyProvider _calendlyProvider;

        public AccountController(ICalendlyProvider calendlyProvider)
        {
            _calendlyProvider = calendlyProvider;
        }

        [HttpGet("connect")]
        public async Task<IActionResult> Connect(string token)
        {
            return Ok();
        }

        [HttpGet("disconnect")]
        public async Task<IActionResult> Disconnect(string token)
        {
            return Ok();
        }
    }
}