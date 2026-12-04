using Microsoft.AspNetCore.Mvc;
using CalendlyIntegration.Core.Providers;
using CalendlyIntegration.Managers;

namespace CalendlyIntegration.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WebhookController : ControllerBase
    {
        private readonly IWebhookManager _webhookManager;

        public WebhookController(IWebhookManager webhookManager, ICalendlyProvider calendlyProvider)
        {
            this._webhookManager = webhookManager;
        }

        [HttpPost("callback")]
        public async Task<IActionResult> Webhook()
        {
            await _webhookManager.ProcessWebhookAsync(HttpContext.Request.Body);

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> CreateWebhookSubscription(string token)
        {
            var result = await _webhookManager.CreateWebhookSubscriptionAsync(token);

            return Ok(result);
        }

        [HttpGet("list")]
        public async Task<IActionResult> ListWebhookSubscription(string token)
        {
            var result = await _webhookManager.ListWebhookSubscriptionAsync(token);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetWebhookSubscription(string token, string uuid)
        {
            var result = await _webhookManager.GetWebhookSubscriptionAsync(token, uuid);

            return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteWebhookSubscription(string token, string uuid)
        {
            await _webhookManager.DeleteWebhookSubscriptionAsync(token, uuid);

            return Ok();
        }
    }
}