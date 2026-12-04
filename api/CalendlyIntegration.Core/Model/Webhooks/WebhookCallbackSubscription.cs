using System.Text.Json.Serialization;

namespace CalendlyIntegration.Core.Model.Webhooks
{
    public class WebhookCallbackSubscription
    {
        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; }

        [JsonPropertyName("created_by")]
        public string CreatedBy { get; set; }

        [JsonPropertyName("event")]
        public string Event { get; set; }

        [JsonPropertyName("payload")]
        public Payload Payload { get; set; }    
    }
}
