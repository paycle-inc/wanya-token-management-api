using Amazon;
using Amazon.S3;
using TokenManagementShared.Services.FileStorage;

namespace TokenManagementAPI.Extensions.Services
{
    /// <summary>
    /// Extension methods for configuring file storage services
    /// </summary>
    public static class FileStorageServiceExtensions
    {
        /// <summary>
        /// Adds AWS S3 file storage services to the service collection
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection AddFileStorageServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Validate AWS S3 configuration
            var awsSection = configuration.GetSection("AWS:S3");
            if (!awsSection.Exists())
            {
                throw new InvalidOperationException("AWS S3 configuration section is missing from appsettings.json");
            }

            var accessKey = awsSection["AccessKey"];
            var secretKey = awsSection["SecretKey"];
            var bucketName = awsSection["BucketName"];
            var regionString = awsSection["Region"];

            if (string.IsNullOrEmpty(accessKey))
                throw new InvalidOperationException("AWS S3 AccessKey is missing from configuration");

            if (string.IsNullOrEmpty(secretKey))
                throw new InvalidOperationException("AWS S3 SecretKey is missing from configuration");

            if (string.IsNullOrEmpty(bucketName))
                throw new InvalidOperationException("AWS S3 BucketName is missing from configuration");

            if (string.IsNullOrEmpty(regionString))
                throw new InvalidOperationException("AWS S3 Region is missing from configuration");

            // Parse region
            RegionEndpoint region;
            try
            {
                region = RegionEndpoint.GetBySystemName(regionString);
            }
            catch (Exception)
            {
                throw new InvalidOperationException($"Invalid AWS region: {regionString}");
            }

            // Configure AWS S3 client
            services.AddSingleton<IAmazonS3>(provider =>
            {
                var config = new AmazonS3Config
                {
                    RegionEndpoint = region,
                    UseHttp = false, // Force HTTPS
                };

                return new AmazonS3Client(accessKey, secretKey, config);
            });

            // Register file storage implementation
            services.AddScoped<IFileStorage, AwsS3FileStorage>();

            return services;
        }
    }
}