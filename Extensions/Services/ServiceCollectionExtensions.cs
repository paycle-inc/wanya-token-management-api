namespace TokenManagementAPI.Extensions.Services
{
    /// <summary>
    /// Central service registration class that orchestrates all service configurations
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registers all application services in organized groups
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Core Services (Controllers, CORS, Health Checks, etc.)
            services.AddCoreServices(configuration);

            // Database Services (Entity Framework, Repositories)
            services.AddDatabaseServices(configuration);

            // Authentication & Authorization Services
            services.AddJwtAuthentication(configuration);

            // File Storage Services (AWS S3)
            services.AddFileStorageServices(configuration);

            // API Documentation Services
            services.AddSwaggerDocumentation();

            // Logging Services
            services.AddCustomLogging(configuration);

            // Response Compression Services
            services.AddResponseCompression();

            services.AddApiClients(configuration);

            // Add any future service groups here:
            // services.AddBackgroundServices(configuration);
            // services.AddExternalApiServices(configuration);
            // services.AddCachingServices(configuration);

            return services;
        }

        /// <summary>
        /// Validates that all required configuration sections are present
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection ValidateConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            // Validate JWT configuration
            var jwtSection = configuration.GetSection("Jwt");
            if (!jwtSection.Exists())
            {
                throw new InvalidOperationException("JWT configuration section is missing from appsettings.json");
            }

            var secretKey = jwtSection["SecretKey"];
            if (string.IsNullOrEmpty(secretKey) || secretKey.Length < 32)
            {
                throw new InvalidOperationException("JWT SecretKey must be at least 32 characters long");
            }

            // Validate database configuration (optional - will use default LocalDB if not provided)
            var connectionString = configuration.GetConnectionString("TokenListingConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                // Log warning but don't throw - will use default LocalDB
                Console.WriteLine("Warning: No database connection string configured. Using default LocalDB for development.");
            }

            // Validate AWS S3 configuration
            var awsSection = configuration.GetSection("AWS:S3");
            if (!awsSection.Exists())
            {
                Console.WriteLine("Warning: AWS S3 configuration section is missing from appsettings.json. File storage services may not work properly.");
            }

            return services;
        }
    }
}