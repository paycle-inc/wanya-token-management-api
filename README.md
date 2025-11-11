# TokenManagementAPI

A .NET API for managing token listings and related operations.

## Prerequisites

- .NET SDK (compatible with the project version)
- MySQL Server
- Visual Studio 2017 or later (recommended)

## Project Structure

This solution includes the following projects:

- **TokenManagementAPI**: Main API project
- **TokenManagementShared**: Shared project containing common code and resources
- **GlobalShared**: Global shared project for cross-cutting concerns
- **TradeShared**: Shared project for trading-related functionality

All shared projects must be present and properly referenced for the solution to build successfully.

## Database Setup

1. Ensure MySQL Server is installed and running
2. Import the database schema:
   ```bash
   mysql -u your_username -p < TokenManagementShared/Database.sql
   ```
3. Note the database name, username, and password for configuration

## Configuration

Configure the application by editing `TokenManagementAPI/appsettings.json`:

### Connection Strings

Update both connection strings with your MySQL server details:

```json
"ConnectionStrings": {
  "TokenListingConnection": "Server=localhost;Port=6033;Database=db_name;Uid=db_user;Pwd=your_password;Convert Zero DateTime=True;",
  "TradingConnection": "Server=localhost;Port=6033;Database=new-trading;Uid=db_user;Pwd=your_password;Convert Zero DateTime=True;"
}
```

- **Server**: MySQL server address (default: localhost)
- **Port**: MySQL server port (default: 6033)
- **Database**: Database name created from Database.sql import
- **Uid**: MySQL username
- **Pwd**: MySQL password

### Database Settings

```json
"Database": {
  "EnableDetailedErrors": true,
  "EnableSensitiveDataLogging": false
}
```

- **EnableDetailedErrors**: Set to `true` for development, `false` for production
- **EnableSensitiveDataLogging**: Set to `false` in production to prevent logging sensitive data

### JWT Configuration

```json
"Jwt": {
  "SecretKey": "YourSecretKeyHereThatShouldBeAtLeast32CharactersLongForProduction!",
  "Issuer": "TokenManagementAPI",
  "Audience": "TokenManagementAPI"
}
```

- **SecretKey**: Replace with a secure key (minimum 32 characters) for production
- **Issuer**: Token issuer identifier
- **Audience**: Token audience identifier

### CORS Configuration

```json
"Cors": {
  "AllowedOrigins": [
    "http://localhost:3000",
    "https://localhost:3001",
    "http://localhost:5173"
  ]
}
```

Add or modify allowed origins based on your client application URLs.

### AWS S3 Configuration

```json
"AWS": {
  "S3": {
    "AccessKey": "your-aws-access-key-here",
    "SecretKey": "your-aws-secret-access-key-here",
    "BucketName": "your-token-management-bucket",
    "Region": "us-east-1"
  }
}
```

- **AccessKey**: AWS IAM access key
- **SecretKey**: AWS IAM secret access key
- **BucketName**: S3 bucket name for file storage
- **Region**: AWS region (e.g., us-east-1, eu-west-1)

### Private Web API Configuration

```json
"PrivateWebAPI": {
  "UserName": "your-username",
  "PrivateKey": "your-private-key",
  "BasePath": "https://your-api-base-url"
}
```

- **UserName**: API authentication username
- **PrivateKey**: API authentication private key
- **BasePath**: Base URL for the private API endpoint

### Logging Configuration

```json
"Logging": {
  "LogLevel": {
    "Default": "Information",
    "Microsoft.AspNetCore": "Warning",
    "Microsoft.EntityFrameworkCore": "Information"
  }
}
```

Adjust log levels as needed:
- **Default**: General application logging level
- **Microsoft.AspNetCore**: ASP.NET Core framework logging level
- **Microsoft.EntityFrameworkCore**: Entity Framework logging level

## Build and Run

1. Open `TokenManagementAPI.sln` in Visual Studio
2. Restore NuGet packages
3. Build the solution
4. Run the TokenManagementAPI project

Alternatively, using the command line:

```bash
dotnet restore
dotnet build
dotnet run --project TokenManagementAPI/TokenManagementAPI.csproj
```

## Notes

- Ensure all shared projects (TokenManagementShared, GlobalShared, TradeShared) are in the same directory as the solution file
- Verify MySQL server is accessible with the configured connection strings before running the application
- Update all placeholder values in appsettings.json before deploying to production
