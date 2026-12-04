using System.Text.Json.Serialization;

namespace CalendlyIntegration.Core.Model.Webhooks
{
    public class CreateWebhookSubscription
    {

        //https://developer.calendly.com/api-docs/69c58da556b61-webhook-payload

        [JsonPropertyName("url")]
        public string Url { get; set; }

        [JsonPropertyName("events")]
        public string[] Events { get; set; }

        [JsonPropertyName("organization")]
        public string Organization { get; set; }

        [JsonPropertyName("user")]
        public string User { get; set; }

        [JsonPropertyName("scope")]
        public string Scope { get; set; }

        //[JsonPropertyName("signing_key")]
        //  public string SigningKey { get; set; }

    }
}
