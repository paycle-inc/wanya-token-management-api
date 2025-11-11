using TokenManagementShared.Helpers.PrivateWebAPI;

namespace TokenManagementAPI.Extensions.Services
{
    /// <summary>
    /// Extension methods for configuring API clients
    /// </summary>
    public static class ApiServiceExtensions
    {
        /// <summary>
        /// Add Api clients to the services collection like PrivateWebApi client.
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        public static IServiceCollection AddApiClients(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IPrivateWebApiProvider, PrivateWebApiProvider>();
            return services;
        }
    }
}
