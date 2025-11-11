using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text;

namespace TokenManagementAPI.Extensions.Services
{
    /// <summary>
    /// Extension methods for configuring Swagger/OpenAPI documentation services
    /// </summary>
    public static class SwaggerServiceExtensions
    {
        /// <summary>
        /// Adds Swagger/OpenAPI services with JWT authentication support
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.DocumentFilter<LowercaseDocumentFilter>();
                c.SchemaFilter<EnumSchemaFilter>();
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Token Management API",
                    Version = "v1",
                    Description = "API for managing tokens and authentication with JWT support"
                });

                // Add security definition for JWT Bearer tokens
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] {}
                    }
                });

                // Group endpoints by controller
                c.TagActionsBy(api => new[] { api.GroupName ?? api.ActionDescriptor.RouteValues["controller"] });
                c.DocInclusionPredicate((name, api) => true);
            });

            return services;
        }

        /// <summary>
        /// Configures Swagger UI for development environment
        /// </summary>
        /// <param name="app">The web application</param>
        /// <returns>The web application for chaining</returns>
        public static WebApplication UseSwaggerDocumentation(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Token Management API v1");
                    c.RoutePrefix = "swagger"; // Set Swagger UI at the app's root
                    c.DocumentTitle = "Token Management API - Swagger UI";
                    c.DefaultModelsExpandDepth(-1); // Hide models section by default
                    c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
                    c.DisplayRequestDuration();
                    c.EnableDeepLinking();
                    c.EnableFilter();
                    c.ShowExtensions();
                    c.EnableValidator();
                });
            }

            return app;
        }
    }
    public class LowercaseDocumentFilter : IDocumentFilter
    {
        public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
        {
            var paths = swaggerDoc.Paths
                .ToDictionary(
                    p => p.Key.ToLowerInvariant(),
                    p => p.Value
                );

            swaggerDoc.Paths.Clear();

            foreach (var path in paths)
                swaggerDoc.Paths.Add(path.Key, path.Value);
        }
    }
    public class EnumSchemaFilter : ISchemaFilter
    {
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            if (context.Type.IsEnum)
            {
                var sb = new StringBuilder(schema.Description);
                sb.AppendLine("<p><b>Possible values:</b></p>");
                sb.AppendLine("<ul>");

                // Append each enum name and its value
                foreach (var name in Enum.GetNames(context.Type))
                {
                    // Gets the underlying integer value
                    var value = Convert.ToInt32(Enum.Parse(context.Type, name));
                    sb.AppendLine($"<li>{value} = {name}</li>");
                }

                sb.AppendLine("</ul>");
                schema.Description = sb.ToString();
            }
        }
    }
}