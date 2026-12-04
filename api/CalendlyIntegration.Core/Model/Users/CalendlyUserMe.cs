using System.Text.Json.Serialization;

namespace CalendlyIntegration.Core.Model.Users
{
    public class CalendlyUserMe
    {
        [JsonPropertyName("resource")]
        public CalendlyUser Resource { get; set; }
    }
}
