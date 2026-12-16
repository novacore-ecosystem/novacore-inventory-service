using System.Text.Json;

using MediatR;

using NovaCore.BuildingBlock.Messaging.Abstractions;
using NovaCore.Inventory.Infrastructure.Tenancy;

namespace NovaCore.Inventory.Infrastructure.Messaging.Consumers;

/// <summary>
/// Turns one kind of event into one command, run as the tenant it came from
/// </summary>
public abstract class SentCommandConsumer<TEvent>(
    ITenantRunner tenantRunner,
    string source) : IIntegrationEventConsumer
    where TEvent : class, IIntegrationEvent
{
    private const string _tenantHeader = "tenant-id";

    public IEnumerable<string> Topics => [$"{source}.{typeof(TEvent).Name.ToLowerInvariant()}"];

    public async Task HandleAsync(
        string message,
        IReadOnlyDictionary<string, string> headers,
        CancellationToken ct = default)
    {
        var received = JsonSerializer.Deserialize<TEvent>(message)
            ?? throw new InvalidOperationException($"The message is not a {typeof(TEvent).Name}.");
        var command = ToCommand(received);

        await tenantRunner.RunAsync(
            ToTenantId(received, headers),
            (services, token) => services
                .GetRequiredService<ISender>()
                .Send(command, token),
            ct);
    }

    /// <summary>
    /// Says what this service does about the event
    /// </summary>
    /// <param name="received">Event</param>
    /// <returns>Command to send</returns>
    protected abstract IBaseRequest ToCommand(TEvent received);

    /// <summary>
    /// Reads whose data the event is about
    /// </summary>
    /// <param name="received">Event</param>
    /// <param name="headers">Message headers</param>
    /// <returns>Tenant id, or null for the host</returns>
    protected virtual Guid? ToTenantId(
        TEvent received,
        IReadOnlyDictionary<string, string> headers)
        => Guid.TryParse(
            headers.GetValueOrDefault(_tenantHeader),
            out var tenantId)
            ? tenantId
            : null;
}
