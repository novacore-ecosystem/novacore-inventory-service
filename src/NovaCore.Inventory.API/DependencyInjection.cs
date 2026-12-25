using System.Text.Json.Serialization;

using System.Text;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

using NovaCore.BuildingBlock.Grpc.Interceptors;
using NovaCore.BuildingBlock.Grpc.Server;
using NovaCore.BuildingBlock.MultiTenancy.Web;
using NovaCore.BuildingBlock.Web.Audit;
using NovaCore.BuildingBlock.Web.Cors;
using NovaCore.BuildingBlock.Web.CurrentUser;
using NovaCore.BuildingBlock.Web.DeadLetters;
using NovaCore.BuildingBlock.Web.DeadLetters.Configuration;
using NovaCore.BuildingBlock.Web.ExceptionHandling;
using NovaCore.BuildingBlock.Web.HealthChecks;
using NovaCore.BuildingBlock.Web.Swagger;
using NovaCore.BuildingBlock.Web.Swagger.Configuration;
using NovaCore.Inventory.API.Security;
using NovaCore.Inventory.Infrastructure;

namespace NovaCore.Inventory.API;

public static class DependencyInjection
{
    /// <summary>CORS policy of browser callers</summary>
    internal const string CorsPolicy = "browser";

    internal static readonly SwaggerDocOptions SwaggerOptions = new()
    {
        ServiceTitle = "NovaCore Inventory Service",
        ServiceDescription = "Warehouses, stock and reservations API",
        RoutePrefix = "/api/inventory",
        ContactUrl = "http://localhost:5100",
        UiTitle = "Inventory Service",
        IncludeJwtBearerAuth = true,
    };

    /// <summary>
    /// Registers the HTTP surface
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddPresentation(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddExceptionHandling()
            .AddCurrentUser()
            .AddTokenAuthentication(configuration)
            .AddBuildingBlockAuthorization()
            .AddTenantResolution()
            .AddSwaggerDocumentation(SwaggerOptions)
            .AddHttpAuditMetadataProvider(ServiceNames.Self)
            .AddCors(configuration)
            .ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(
                new JsonStringEnumConverter(allowIntegerValues: false)))
            .AddCarter(
                new DependencyContextAssemblyCatalog(
                    typeof(DependencyInjection).Assembly))
            .AddHealthCheckServices()
            .AddDeadLetters()
            .AddServiceGrpc(configuration);

        return services;
    }

    /// <summary>
    /// Reads the browser origins
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <returns>A collection of origins</returns>
    internal static string[] GetAllowedOrigins(IConfiguration configuration)
        => configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? [];

    /// <summary>
    /// Validates access tokens
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddTokenAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.Section))
            .Validate(
                HasSigningSettings,
                "Jwt needs SecretKey of at least 32 characters, Issuer and Audience.")
            .ValidateOnStart();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();
        services
            .AddOptions<JwtBearerOptions>(
                JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtSettings>>((bearer, jwt) =>
            {
                var settings = jwt.Value;
                bearer.TokenValidationParameters.IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(settings.SecretKey));
                bearer.TokenValidationParameters.ValidIssuer = settings.Issuer;
                bearer.TokenValidationParameters.ValidAudience = settings.Audience;
                bearer.TokenValidationParameters.ValidateIssuerSigningKey = true;
                bearer.TokenValidationParameters.ClockSkew = TimeSpan.Zero;
            });

        return services;
    }

    /// <summary>
    /// Allows the configured browser origins; none means no cross-origin access
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var origins = GetAllowedOrigins(configuration);

        return origins.Length == 0
            ? services.AddCors()
            : services.AddCorsPolicy(CorsPolicy, origins);
    }

    /// <summary>
    /// Exposes events that kept failing, to read them and run them again
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddDeadLetters(
        this IServiceCollection services)
    {
        var read = new DeadLetterEndpoint
        {
            Protect = builder => builder.RequirePermissions(
                InventoryPermissions.DeadLetter.View),
        };
        var retry = new DeadLetterEndpoint
        {
            Protect = builder => builder.RequirePermissions(
                InventoryPermissions.DeadLetter.Manage),
        };
        var options = new DeadLetterEndpointOptions
        {
            Search = read,
            Count = read,
            Get = read,
            Retry = retry,
            RetryMany = retry,
            RetryAll = retry,
        };
        services.AddDeadLetterEndpoints(options);

        return services;
    }

    /// <summary>
    /// Whether the signing settings are complete
    /// </summary>
    /// <param name="settings">JWT settings</param>
    /// <returns>True when complete</returns>
    private static bool HasSigningSettings(JwtSettings settings)
        => settings.SecretKey.Length >= 32
            && !string.IsNullOrWhiteSpace(settings.Issuer)
            && !string.IsNullOrWhiteSpace(settings.Audience);

    /// <summary>
    /// Registers gRPC with the caller check
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddServiceGrpc(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services.AddGrpcServer(options => options.Interceptors.Add<ServiceKeyInterceptor>(
            configuration["ServiceAccess:ApiKey"] ?? string.Empty));
    }
}
