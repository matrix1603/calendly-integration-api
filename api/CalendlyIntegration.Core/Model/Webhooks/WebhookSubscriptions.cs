using System.Text.Json.Serialization;

namespace CalendlyIntegration.Core.Models.Webhooks
{
    public class WebhookSubscription
    {
        [JsonPropertyName("uri")]
        public string Uri { get; set; }

        [JsonPropertyName("callback_url")]
        public string CallbackUrl { get; set; }

        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        public string UpdatedAt { get; set; }

        [JsonPropertyName("retry_started_at")]
        public string? RetryStartedAt { get; set; }

        [JsonPropertyName("state")]
        public string State { get; set; }

        [JsonPropertyName("events")]
        public string[] events { get; set; }

        [JsonPropertyName("scope")]
        public string Scope { get; set; }

        [JsonPropertyName("organization")]
        public string Organization { get; set; }

        [JsonPropertyName("user")]
        public string? User { get; set; }

        [JsonPropertyName("creator")]
        public string Creator { get; set; }

    }
}
