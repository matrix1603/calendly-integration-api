using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using CalendlyIntegration.Core.Model.AccessToken;
using CalendlyIntegration.Core.Model.Events;
using CalendlyIntegration.Core.Model.Users;
using CalendlyIntegration.Core.Model.Webhooks;
using CalendlyIntegration.Core.Models.Webhooks;
using CalendlyIntegration.Core.Settings;
using static System.Net.Mime.MediaTypeNames;

namespace CalendlyIntegration.Core.Providers
{
    public class CalendlyProvider : ICalendlyProvider
    {
        private readonly string _apiBaseUrl;
        private readonly HttpClient _httpClient;
        private readonly ApplicationSettings _applicationSettingsConfiguration;

        public CalendlyProvider(HttpClient httpClient, IOptions<ApplicationSettings> applicationSettingsConfiguration)
        {
            _applicationSettingsConfiguration = applicationSettingsConfiguration.Value;
            _httpClient = httpClient;
            _apiBaseUrl = _applicationSettingsConfiguration.Calendly.ApiUrl;
        }

        public async Task<AccessTokenResponse> GetTokenAsync(string code)
        {
            try
            {
                var request = new AccessTokenRequest
                {
                    GrantType = _applicationSettingsConfiguration.Calendly.GrantType,
                    RedirecUri = _applicationSettingsConfiguration.Calendly.CallBackUrl,
                    Code = code
                };

                var tokenFormat = $"{_applicationSettingsConfiguration.Calendly.ClientId}:{_applicationSettingsConfiguration.Calendly.ClientSecret}";
                var token = Convert.ToBase64String(Encoding.ASCII.GetBytes(tokenFormat));
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", token);

                var json = JsonSerializer.Serialize(request);

                var requestContent = new StringContent(json, Encoding.UTF8, Application.Json);

                using var response = await _httpClient.PostAsync(new Uri($"{_applicationSettingsConfiguration.Calendly.OauthTokenUri}/token"),
                                                                                                                  requestContent);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(content);

                return JsonSerializer.Deserialize<AccessTokenResponse>(content);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<WebhookSubscription> RefreshAccessTokenAsync(string token)
        {
            try
            {
                SetToken(token);
                var user = await GetUserAsync(token);

                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri($"{_applicationSettingsConfiguration.Calendly.OauthTokenUri}/revoke"),
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>()
                    {
                          { "client_id", _applicationSettingsConfiguration.Calendly.ClientId },
        { "client_secret", _applicationSettingsConfiguration.Calendly.ClientSecret },
        { "token", token},
                    })
                };

                using var response = await _httpClient.SendAsync(request);

                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(content);

                var result = JsonSerializer.Deserialize<CreateWebhookSubscriptionResponse>(content);

                return result.Resource;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<WebhookSubscription> CreateWebhookSubscriptionAsync(string token)
        {
            try
            {
                SetToken(token);
                var user = await GetUserAsync(token);

                var request = new CreateWebhookSubscription
                {
                    Url = _applicationSettingsConfiguration.Calendly.WebhookCallBack,
                    Events = new string[] { "invitee.created", "invitee.canceled" },
                    Organization = user.CurrentOrganization,
                    User = user.User,
                    Scope = _applicationSettingsConfiguration.Calendly.Scope
                };

                var json = JsonSerializer.Serialize(request);

                var requestContent = new StringContent(json, Encoding.UTF8, Application.Json);

                using var response = await _httpClient.PostAsync(new Uri($"{_apiBaseUrl}/webhook_subscriptions"), requestContent);

                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(content);

                var result = JsonSerializer.Deserialize<CreateWebhookSubscriptionResponse>(content);

                return result.Resource;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<WebhookSubscription[]> ListWebhookSubscriptionAsync(string token)
        {
            try
            {
                SetToken(token);
                var user = await GetUserAsync(token);

                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri($"{_apiBaseUrl}/webhook_subscriptions"),
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>()
                    {
                        { "organization", user.CurrentOrganization },
                        { "scope", "user" },
                           { "user", user.User },
                    })
                };


                using var response = await _httpClient.SendAsync(request);

                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(content);

                var result = JsonSerializer.Deserialize<GetWebhookSubscriptionsListResponse>(content);

                return result.Collection;
            }
            catch (HttpRequestException ex)
            {
                throw;
            }
        }

        public async Task<WebhookSubscription> GetWebhookSubscriptionAsync(string token, string uuid)
        {
            try
            {
                SetToken(token);

                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri(uuid)
                };

                using var response = await _httpClient.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(content);

                var result = JsonSerializer.Deserialize<GetWebhookSubscriptionResponse>(content);

                return result.Resource;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<string> DeleteWebhookSubscriptionAsync(string token, string uuid)
        {
            try
            {
                SetToken(token);

                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Delete,
                    RequestUri = new Uri(uuid),
                };

                using var response = await _httpClient.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(content);

                return content;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<CalendlyUser?> GetUserAsync(string token)
        {
            try
            {
                SetToken(token);

                var requestMessage = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri($"{_apiBaseUrl}/users/me")
                };

                using var response = await _httpClient.SendAsync(requestMessage);

                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(content);

                var result = JsonSerializer.Deserialize<CalendlyUserMe>(content);

                return result.Resource;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<GetEventsResponse?> GeEventsAsync(string token)
        {
            try
            {
                var user = await GetUserAsync(token);

                SetToken(token);

                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri($"{_apiBaseUrl}/scheduled_events?user={user.User}"),
                };

                var response = await _httpClient.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(content);

                var result = JsonSerializer.Deserialize<GetEventsResponse>(content);

                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void SetToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public string GetAppUrl()
        {
            return $"{_applicationSettingsConfiguration.Calendly.OauthAuthorize}?client_id={_applicationSettingsConfiguration.Calendly.ClientId}&response_type=code&redirect_uri={_applicationSettingsConfiguration.Calendly.CallBackUrl}";
        }
    }
}
