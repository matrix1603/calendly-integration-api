using System.Text.Json.Serialization;

namespace CalendlyIntegration.Core.Model.Users
{
    public class CalendlyUser
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("current_organization")]
        public string CurrentOrganization { get; set; }

        [JsonPropertyName("uri")]
        public string User { get; set; }

        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; }

        [JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        [JsonPropertyName("updated_at")]
        public string UpdatedAt { get; set; }

        [JsonPropertyName("scheduling_url")]
        public string SchedulingUrl { get; set; }

        [JsonPropertyName("slug")]
        public string Slug { get; set; }
    }
}
