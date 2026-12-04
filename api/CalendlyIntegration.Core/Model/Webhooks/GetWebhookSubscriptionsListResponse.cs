using System.Text.Json.Serialization;
using CalendlyIntegration.Core.Models.Webhooks;

namespace CalendlyIntegration.Core.Model.Webhooks
{
    public class GetWebhookSubscriptionsListResponse
    {
        [JsonPropertyName("collection")]
        public WebhookSubscription[] Collection { get; set; }
    }
}
