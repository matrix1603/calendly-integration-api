using Microsoft.AspNetCore.Mvc;
using CalendlyIntegration.Core.Providers;

namespace CalendlyIntegration.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CalendlyController : ControllerBase
    {
        private readonly ILogger<CalendlyController> _logger;
        private readonly ICalendlyProvider calendlyProvider;

        public CalendlyController(ILogger<CalendlyController> logger, ICalendlyProvider calendlyProvider)
        {
            this.calendlyProvider = calendlyProvider;
        }

        [HttpPost("token")]
        public async Task<IActionResult> GetTokenAsync([FromBody] string code)
        {
            var result =await calendlyProvider.GetTokenAsync(code);

            return Ok(result);
        }

        [HttpPost("fefresh-token")]
        public async Task<IActionResult> RefreshAccessTokenAsync([FromBody] string code)
        {
            var result = await calendlyProvider.RefreshAccessTokenAsync(code);

            return Ok(result);
        }

        [HttpGet("app-url")]
        public async Task<IActionResult> GetAppUrl()
        {
            var result = calendlyProvider.GetAppUrl();

            return Ok(result);
        }

        [HttpGet("user-profile")]
        public async Task<IActionResult> GetUserAsync(string code)
        {
            var result = await calendlyProvider.GetUserAsync(code);

            return Ok(result);
        }

        [HttpGet("callback")]
        public async Task<IActionResult> CallBack(string code)
        {
            var result = await calendlyProvider.GetTokenAsync(code);

            var user = await calendlyProvider.GetUserAsync(result.AccessToken);

            return Ok(result.AccessToken);
        }
    }
}