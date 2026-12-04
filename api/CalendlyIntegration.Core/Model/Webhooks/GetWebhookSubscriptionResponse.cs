using System.Text.Json.Serialization;
using CalendlyIntegration.Core.Models.Webhooks;

namespace CalendlyIntegration.Core.Model.Webhooks
{
    public class GetWebhookSubscriptionResponse
    {
        [JsonPropertyName("resource")]
        public WebhookSubscription Resource { get; set; }
    }
}
