using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;

namespace CalendlyIntegration.Api
{
    public static class CustomException
    {
      public static void AddCustomExceptionSetup(this WebApplication webApplication)
        {
            webApplication.UseExceptionHandler(exceptionHandlerApp =>
            {
                exceptionHandlerApp.Run(async context =>
                {
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    context.Response.ContentType = "application/problem+json";

                    var exceptionDetails = context.Features.Get<IExceptionHandlerPathFeature>();

                    var ex = exceptionDetails?.Error;

                    if (ex != null)
                    {
                        var title = "An error occured: " + ex.Message;
                        var details = ex.ToString();

                        webApplication.Logger.LogError(ex, title);

                        var problem = new ProblemDetails
                        {
                            Status = 500,
                            Title = title,
                            Detail = details
                        };

                        var traceId = Activity.Current?.Id ?? context?.TraceIdentifier;
                        if (traceId != null)
                        {
                            problem.Extensions["traceId"] = traceId;
                        }

                        var stream = context.Response.Body;
                        await JsonSerializer.SerializeAsync(stream, problem);
                    }
                });
            });
        }
    }
}
