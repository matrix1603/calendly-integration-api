using System.Text.Json.Serialization;

namespace CalendlyIntegration.Core.Model.Events
{
    public class CalendlyEvent
    {
        [JsonPropertyName("uri")]
        public string? Uri { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("start_time")]
        public DateTime StartTime { get; set; }

        [JsonPropertyName("End_time")]
        public DateTime EndTime { get; set; }
    }
}
