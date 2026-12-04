# Calendly Integration API

An ASP.NET Core Web API that connects a Calendly account through OAuth 2.0, reads the user's profile and scheduled events, and manages webhook subscriptions for invitee bookings and cancellations, with a small Vue client for the sign-in flow.

## Key features

- **OAuth 2.0 connection**: builds the Calendly authorisation link and exchanges the authorisation code for access and refresh tokens on the server, where the client secret stays.
- **User profile**: reads the signed-in user and their current organisation (`/users/me`).
- **Scheduled events**: lists the user's scheduled events.
- **Webhook subscriptions**: creates, lists, reads and deletes user-scoped subscriptions for `invitee.created` and `invitee.canceled`.
- **Webhook receiver**: accepts Calendly webhook callbacks and parses the payload.
- **Vue client**: a Vite + Vue 3 app with a login button that starts the OAuth flow and a callback page that hands the code to the API.

## Technologies

- .NET 6, ASP.NET Core Web API
- System.Text.Json and HttpClient against the Calendly REST API v2
- Swagger (Swashbuckle)
- Vue 3, Vite, TypeScript, Vue Router, Pinia

## Project structure

```
api/
├── CalendlyIntegration.sln
├── CalendlyIntegration.Api/         Web API host: Program.cs, CORS and error handling, controllers
├── CalendlyIntegration.Core/        Calendly provider, request and response models, settings
└── CalendlyIntegration.Managers/    Webhook subscription and callback handling
client/                              Vite + Vue 3 client for the sign-in flow
```

## Getting started

### Prerequisites

- .NET 6 SDK or later
- Node.js 18 or later (for the client)
- A Calendly OAuth application with a client ID, client secret and redirect URI
- A public HTTPS address for webhook callbacks (for local development, a tunnelling tool)

### Configuration

API settings are in `api/CalendlyIntegration.Api/appsettings.json`. Replace the placeholders. Keep real values out of source control by using `appsettings.Development.json` (ignored by git), user secrets or environment variables.

| Setting | Description |
|---|---|
| `Calendly:ClientId`, `Calendly:ClientSecret` | Calendly OAuth application credentials |
| `Calendly:CallBackUrl` | Redirect URI registered in the Calendly application. Use the API's `/calendly/callback` route, or the client's `/about` page (for example `http://localhost:5173/about`) when signing in through the Vue client |
| `Calendly:WebhookCallBack` | Public URL of the API's `/webhook/callback` route |
| `Calendly:OauthAuthorize`, `Calendly:OauthTokenUri`, `Calendly:ApiUrl` | Calendly authorisation, token and API base URLs |
| `Calendly:Scope` | Webhook subscription scope (`user`) |
| `Calendly:GrantType` | OAuth grant type (`authorization_code`) |

Client settings: copy `client/.env.example` to `client/.env.local` and set `VITE_API_BASE_URL` to the API's address.

### Run

```bash
# API
dotnet run --project api/CalendlyIntegration.Api

# Client
cd client
npm ci
npm run dev
```

Swagger is available on the API in the Development environment.

## Usage

The Calendly access token is passed to the endpoints as the `token` (or `code`) parameter.

| Method | Route | Description |
|---|---|---|
| `GET` | `/calendly/app-url` | Returns the Calendly authorisation URL |
| `GET` | `/calendly/callback?code=...` | OAuth redirect target: exchanges the code and returns the access token |
| `POST` | `/calendly/token` | Body: the authorisation code as a JSON string. Returns the token response |
| `GET` | `/calendly/user-profile?code={token}` | Returns the signed-in Calendly user |
| `GET` | `/event/list?token=...` | Lists the user's scheduled events |
| `POST` | `/webhook?token=...` | Creates a webhook subscription for invitee created and cancelled events |
| `GET` | `/webhook/list?token=...` | Lists webhook subscriptions |
| `GET` | `/webhook?token=...&uuid={subscription URI}` | Reads a webhook subscription |
| `DELETE` | `/webhook?token=...&uuid={subscription URI}` | Deletes a webhook subscription |
| `POST` | `/webhook/callback` | Webhook receiver called by Calendly |

## Status

This is an early integration sample, not a production-ready product. Known limitations:

- The API has no authentication of its own, and Calendly access tokens travel in query strings. Add authentication and server-side token storage before any real use.
- Webhook callbacks are parsed but not yet processed or stored, and their signatures aren't verified.
- The `/calendly/fefresh-token` endpoint (spelling as in the code) calls Calendly's revoke endpoint with `GET`. It doesn't refresh tokens.
- Listing webhook subscriptions sends the filters in the body of a `GET` request. Calendly expects them in the query string.
- `/account/connect` and `/account/disconnect` are empty placeholders.
- The client is based on the Vite starter template and stores tokens in `localStorage`. It's for local testing only.
- Targets .NET 6, which is out of support. Some referenced package versions have published security advisories. Upgrade the target framework and packages before production use.
- There are no automated tests.

## Disclaimer

This project is not affiliated with, endorsed by or sponsored by Calendly LLC. Calendly is a trademark of its respective owner. It is used here only to describe the service this code integrates with.
