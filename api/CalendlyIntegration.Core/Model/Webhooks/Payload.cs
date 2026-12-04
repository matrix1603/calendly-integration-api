using System.Text.Json.Serialization;

namespace CalendlyIntegration.Core.Model.Webhooks
{
    public class Payload
    {
        [JsonPropertyName("cancel_url")]
        public string CancelUrl { get; set; }

        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("event")]
        public string Event { get; set; }

        [JsonPropertyName("first_name")]
        public string? FirstName { get; set; }

        [JsonPropertyName("last_name")]
        public string? LastName { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("new_invitee")]
        public string? NewInvitee { get; set; }

        [JsonPropertyName("old_invitee")]
        public string? OldInvitee { get; set; }

        [JsonPropertyName("payment")]
        public string? Payment { get; set; }

        [JsonPropertyName("questions_and_answers")]
        public string[] QuestionsAndAnswers { get; set; }

        [JsonPropertyName("reconfirmation")]
        public string? Reconfirmation { get; set; }

        [JsonPropertyName("reschedule_url")]
        public string? RescheduleUrl { get; set; }

        [JsonPropertyName("rescheduled")]
        public bool Rescheduled { get; set; }

        [JsonPropertyName("routing_form_submission")]
        public string? RoutingFormSubmission { get; set; }

        [JsonPropertyName("status")]
        public string? Status { get; set; }

        [JsonPropertyName("text_reminder_number")]
        public string? TextReminderNumber { get; set; }

        [JsonPropertyName("timezone")]
        public string? Timezone { get; set; }
        public Tracking Tracking { get; set; }

        [JsonPropertyName("updated_at")]
        public string UpdatedAt { get; set; }
        [JsonPropertyName("uri")]
        public string Uri { get; set; }
    }
}
