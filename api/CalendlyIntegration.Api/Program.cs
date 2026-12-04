using System.Text.Json.Serialization;
using System.Text.Json;
using CalendlyIntegration.Api;
using Microsoft.AspNetCore.Http.Json;
using CalendlyIntegration.Core.Settings;
using CalendlyIntegration.Managers;
using CalendlyIntegration.Core.Providers;

var builder = WebApplication.CreateBuilder(args);

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Services.AddHttpClient();

builder.AddCorsSetup(MyAllowSpecificOrigins);

builder.Services.AddControllers(
    options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);


builder.Services.AddTransient<ICalendlyProvider, CalendlyProvider>();
builder.Services.AddTransient<IWebhookManager, WebhookManager>();


builder.Services.Configure<ApplicationSettings>(builder.Configuration);

builder.Services.AddControllers(
        options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
    .AddJsonOptions(options => options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.AllowReadingFromString);
builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.AddCustomExceptionSetup();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(MyAllowSpecificOrigins);
app.MapControllers();
app.Run();