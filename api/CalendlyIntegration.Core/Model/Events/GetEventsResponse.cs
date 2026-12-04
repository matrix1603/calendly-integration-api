using System.Text.Json.Serialization;

namespace CalendlyIntegration.Core.Model.Events
{
    public class GetEventsResponse
    {
        [JsonPropertyName("collection")]
        public CalendlyEvent[] Collection { get; set; }
    }
}
