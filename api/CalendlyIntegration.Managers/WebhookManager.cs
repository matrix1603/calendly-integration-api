using System.Text;
using System.Text.Json;
using CalendlyIntegration.Core.Model.Webhooks;
using CalendlyIntegration.Core.Models.Webhooks;
using CalendlyIntegration.Core.Providers;

namespace CalendlyIntegration.Managers
{
    public interface IWebhookManager
    {
        Task ProcessWebhookAsync(Stream body);
        Task<WebhookSubscription[]> ListWebhookSubscriptionAsync(string token);
        Task<WebhookSubscription> GetWebhookSubscriptionAsync(string token, string uuid);
        Task DeleteWebhookSubscriptionAsync(string token, string uuid);
        Task<WebhookSubscription> CreateWebhookSubscriptionAsync(string token);
    }

    public class WebhookManager : IWebhookManager
    {
        private readonly ICalendlyProvider _calendlyProvider;

        public WebhookManager(ICalendlyProvider calendlyProvider)
        {
            _calendlyProvider = calendlyProvider;
        }

        public async Task ProcessWebhookAsync(Stream body)
        {
            try
            {
                using (var reader = new StreamReader(body, Encoding.UTF8))
                {
                    var jsonString = await reader.ReadToEndAsync();
                    var result = JsonSerializer.Deserialize<WebhookCallbackSubscription>(jsonString);

                    //TODO process and save into database
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<WebhookSubscription[]> ListWebhookSubscriptionAsync(string token)
        {
            try
            {
                return await _calendlyProvider.ListWebhookSubscriptionAsync(token);
            }
            catch (Exception)
            {
                //log error
                throw;
            }
        }

        public async Task<WebhookSubscription> GetWebhookSubscriptionAsync(string token, string uuid)
        {
            try
            {
                return await _calendlyProvider.GetWebhookSubscriptionAsync(token, uuid);
            }
            catch (Exception)
            {
                //log error
                throw;
            }
        }

        public async Task DeleteWebhookSubscriptionAsync(string token, string uuid)
        {
            try
            {
                await _calendlyProvider.DeleteWebhookSubscriptionAsync(token, uuid);
            }
            catch (Exception)
            {
                //log error
                throw;
            }
        }

        public async Task<WebhookSubscription> CreateWebhookSubscriptionAsync(string token)
        {
            try
            {
                return await _calendlyProvider.CreateWebhookSubscriptionAsync(token);
            }
            catch (Exception)
            {
                //log error
                throw;
            }
        }
    }
}