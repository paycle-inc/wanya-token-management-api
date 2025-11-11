using TokenManagementAPI.Extensions.Services;

var builder = WebApplication.CreateBuilder(args);

// Register all application services using organized extension methods
builder.Services
    .ValidateConfiguration(builder.Configuration)
    .AddApplicationServices(builder.Configuration);

var app = builder.Build();

// Configure the application pipeline
app.ConfigureAppPipeline()
   .UseRequestLogging();

app.Run();
