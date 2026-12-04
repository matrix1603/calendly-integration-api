
namespace CalendlyIntegration.Api
{
    public static class CorsSetup
    {
        public static void AddCorsSetup(this WebApplicationBuilder builder, string MyAllowSpecificOrigins)
        {
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: MyAllowSpecificOrigins,
                    policy =>
                    {
                        policy.WithOrigins("*").AllowAnyHeader()
                            .AllowAnyMethod()
                            .AllowAnyOrigin();

                    });
            });

        }
    }
}
