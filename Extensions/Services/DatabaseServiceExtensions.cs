using TokenManagementAPI.Data;
using TokenManagementShared.Data;
using TokenManagementShared.Repositories.CryptoCard;
using TokenManagementShared.Repositories.Liquidity;
using TokenManagementShared.Repositories.PricingPlan;
using TokenManagementShared.Repositories.TokenListingRequest;
using TokenManagementShared.Services.OnMemoryData;

namespace TokenManagementAPI.Extensions.Services
{
    /// <summary>
    /// Extension methods for configuring database and Entity Framework services
    /// </summary>
    public static class DatabaseServiceExtensions
    {
        /// <summary>
        /// Adds Entity Framework Core and database services
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection AddDatabaseServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Add Entity Framework Core with MySQL
            TokenListingDbContext.Init(configuration);
            TradingDBContext.Init(configuration);
            services.AddDbContextPool<TokenListingDbContext>(TokenListingDbContext.SingletonInitializer);
            services.AddDbContextPool<TradingDBContext>(TradingDBContext.SingletonInitializer);

            // Add database health checks
            services.AddHealthChecks()
                .AddDbContextCheck<TokenListingDbContext>("Database",
                    tags: new[] { "database", "mysql", "ready" });

            // Register repository pattern services
            services.AddRepositoryServices();

            return services;
        }

        /// <summary>
        /// Adds repository pattern services
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <returns>The service collection for chaining</returns>
        private static IServiceCollection AddRepositoryServices(this IServiceCollection services)
        {
            // Register Token Listing Repository
            services.AddScoped<ITokenListingRequestRepository, TokenListingRequestRepository>();

            // Register Crypto Card Repository
            services.AddScoped<ICryptoCardRepository, CryptoCardRepository>();

            // Register Liquidity Repository
            services.AddScoped<ILiquidityRepository, LiquidityRepository>();

            // Register Pricing Plan Repository
            services.AddScoped<IPricingPlanRepository, PricingPlanRepository>();

            // Register Global Application Context as Singleton
            services.AddSingleton<IGlobalAppContext, GlobalAppContext>();

            return services;
        }
    }
}