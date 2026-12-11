using Microsoft.Extensions.Options;

namespace TrackMap.Api.Options;

public sealed class DatabaseOptionsSetup(IConfiguration configuration) : IConfigureOptions<DatabaseOptions>
{
    private readonly IConfiguration _configuration = configuration;

    public void Configure(DatabaseOptions options)
    {
        var connectionString = _configuration.GetConnectionString("Default");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("ConnectionStrings:Default is not set. Use 'dotnet user-secrets set \"ConnectionStrings:Default\" \"<connection string>\"' in TrackMap.Api, or the environment variable ConnectionStrings__Default.");
        }

        options.ConnectionString = connectionString;
    }
}
