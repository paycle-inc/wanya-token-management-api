namespace TokenManagementAPI.Extensions.Services
{
    /// <summary>
    /// Extension methods for configuring core application services
    /// </summary>
    public static class CoreServiceExtensions
    {
        /// <summary>
        /// Adds core API services (controllers, CORS, etc.)
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection AddCoreServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Add controllers with custom JSON options
            services.AddControllers(options =>
            {
                // Add custom model binding and validation options
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            })
            .ConfigureApiBehaviorOptions(options =>
            {
                // Customize validation error responses
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .ToDictionary(
                            kvp => kvp.Key,
                            kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray()
                        );

                    return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(new
                    {
                        message = "Validation failed",
                        errors
                    });
                };
            });

            // Add CORS if needed
            services.AddCors(options =>
            {
                options.AddPolicy("AllowedOrigins", builder =>
                {
                    var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                                       ?? new[] { "http://localhost:3000", "https://localhost:3001" };

                    builder.WithOrigins(allowedOrigins)
                           .AllowAnyMethod()
                           .AllowAnyHeader()
                           .AllowCredentials();
                });
            });

            // Add health checks
            services.AddHealthChecks();

            // Add memory caching
            services.AddMemoryCache();

            // Add HTTP client factory
            services.AddHttpClient();

            return services;
        }

        /// <summary>
        /// Adds logging configuration
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection AddCustomLogging(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddLogging(builder =>
            {
                builder.ClearProviders();
                builder.AddConsole();
                builder.AddDebug();

                // Add custom log levels from configuration
                var logLevel = configuration.GetValue("Logging:LogLevel:Default", LogLevel.Information);
                builder.SetMinimumLevel(logLevel);
            });

            return services;
        }
    }
}