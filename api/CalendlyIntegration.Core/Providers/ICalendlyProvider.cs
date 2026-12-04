using CalendlyIntegration.Core.Model.AccessToken;
using CalendlyIntegration.Core.Model.Events;
using CalendlyIntegration.Core.Model.Users;
using CalendlyIntegration.Core.Models.Webhooks;

namespace CalendlyIntegration.Core.Providers
{
    public interface ICalendlyProvider
    {
        Task<AccessTokenResponse> GetTokenAsync(string code);
        Task<WebhookSubscription> RefreshAccessTokenAsync(string token);
        Task<WebhookSubscription> CreateWebhookSubscriptionAsync(string token);
        Task<WebhookSubscription[]> ListWebhookSubscriptionAsync(string token);
        Task<WebhookSubscription> GetWebhookSubscriptionAsync(string token, string uri);
        Task<string> DeleteWebhookSubscriptionAsync(string token, string uri);
        string GetAppUrl();
        Task<CalendlyUser?> GetUserAsync(string token);
        Task<GetEventsResponse?> GeEventsAsync(string token);
    }
}
