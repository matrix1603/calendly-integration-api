namespace CalendlyIntegration.Core.Settings
{
    public class ApplicationSettings
    {
        public Calendly Calendly { get; set; }
    }

    public class Calendly
    {
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string WebhookCallBack { get; set; }
        public string CallBackUrl { get; set; }
        public string OauthTokenUri { get; set; }
        public string ApiUrl { get; set; }
        public string OauthAuthorize { get; set; }      
        
        public string Scope { get; set; }

        public string GrantType { get; set; }
    }
}
