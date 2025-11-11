namespace TokenManagementAPI.Extensions.Services
{
    /// <summary>
    /// Extension methods for configuring the application pipeline middleware
    /// </summary>
    public static class MiddlewareExtensions
    {
        /// <summary>
        /// Configures the application pipeline with security and middleware components
        /// </summary>
        /// <param name="app">The web application</param>
        /// <returns>The web application for chaining</returns>
        public static WebApplication ConfigureAppPipeline(this WebApplication app)
        {
            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwaggerDocumentation();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts(); // HTTPS Strict Transport Security
            }

            // Security headers middleware
            app.UseSecurityHeaders();

            // HTTPS redirection
            app.UseHttpsRedirection();

            // CORS (if configured)
            app.UseCors("AllowedOrigins");

            // Authentication & Authorization
            app.UseAuthentication();
            app.UseExceptionHandler("/error");
            app.UseAuthorization();
            app.UseResponseCompression();

            // Health checks (including database)
            app.MapHealthChecks("/health");
            app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
            {
                Predicate = check => check.Tags.Contains("ready")
            });

            // Map controllers
            app.MapControllers();

            return app;
        }

        /// <summary>
        /// Adds security headers middleware
        /// </summary>
        /// <param name="app">The web application</param>
        /// <returns>The web application for chaining</returns>
        public static WebApplication UseSecurityHeaders(this WebApplication app)
        {
            app.Use(async (context, next) =>
            {
                // Add security headers
                context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
                context.Response.Headers.Append("X-Frame-Options", "DENY");
                context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
                context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");

                if (app.Environment.IsProduction())
                {
                    context.Response.Headers.Append("Strict-Transport-Security", "max-age=31536000; includeSubDomains");
                }

                await next();
            });

            return app;
        }

        /// <summary>
        /// Adds request logging middleware for development
        /// </summary>
        /// <param name="app">The web application</param>
        /// <returns>The web application for chaining</returns>
        public static WebApplication UseRequestLogging(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.Use(async (context, next) =>
                {
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    logger.LogInformation("Request: {Method} {Path}", context.Request.Method, context.Request.Path);

                    await next();

                    logger.LogInformation("Response: {StatusCode}", context.Response.StatusCode);
                });
            }

            return app;
        }
    }
}