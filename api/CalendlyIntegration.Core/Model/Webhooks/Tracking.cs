using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CalendlyIntegration.Core.Model.Webhooks
{
    public class Tracking
    {
        [JsonPropertyName("utm_campaign")]
        public string? UtmCampaign { get; set; }

        [JsonPropertyName("utm_source")]
        public string? UtmSource { get; set; }

        [JsonPropertyName("utm_medium")]
        public string? UtmMedium { get; set; }

        [JsonPropertyName("utm_content")]
        public string? UtmContent { get; set; }

        [JsonPropertyName("utm_term")]
        public string? UtmTerm { get; set; }

        [JsonPropertyName("salesforce_uuid")]
        public string? SalesforceUuid { get; set; }
    }
}
