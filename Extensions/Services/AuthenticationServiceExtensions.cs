using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TokenManagementAPI.Services;

namespace TokenManagementAPI.Extensions.Services
{
    /// <summary>
    /// Extension methods for configuring authentication and authorization services
    /// </summary>
    public static class AuthenticationServiceExtensions
    {
        /// <summary>
        /// Adds JWT authentication services to the service collection
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            // Register JWT and User services
            services.AddScoped<IJwtService, JwtService>();

            // Configure JWT Authentication
            var jwtSettings = configuration.GetSection("Jwt");
            var secretKey = jwtSettings["SecretKey"];

            if (string.IsNullOrWhiteSpace(secretKey))
            {
                throw new InvalidOperationException($"JWT Secret Key not defined. Here is a sample key {JwtService.GenerateSecretKey()}");
            }

            var key = Encoding.UTF8.GetBytes(secretKey);
            Console.WriteLine($"JWT Secret Key: {secretKey}");
            //var key = Convert.FromBase64String(secretKey);
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidIssuer = jwtSettings["Issuer"] ?? "TokenManagementAPI",
                    ValidAudience = jwtSettings["Audience"] ?? "TokenManagementAPI",
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 }
                };

                // Optional: Add custom events for JWT authentication
                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                        logger.LogError(context.HttpContext.Request.Headers["Authorization"].ToString());
                        logger.LogError(context.Exception.ToString());
                        logger.LogError("Authentication failed: {Error}", context.Exception.Message);
                        return Task.CompletedTask;
                    },
                    OnTokenValidated = context =>
                    {
                        var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                        logger.LogDebug("Token validated for user: {User}", context.Principal?.Identity?.Name);
                        return Task.CompletedTask;
                    }
                };
            });
            return services;
        }
    }
}