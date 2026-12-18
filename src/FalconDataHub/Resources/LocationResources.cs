using QuantumTecnology.FalconDataHub.Http;
using QuantumTecnology.FalconDataHub.Response;

namespace QuantumTecnology.FalconDataHub.Resources;

public sealed class StateResource(IFalconHttpTransport http, FalconConfig config) : ResourceBase(http, config)
{
    public Task<ApiResponse> ListAsync(CancellationToken ct = default)
        => GetAsync("private/v1/states", cancellationToken: ct);

    public Task<ApiResponse> ShowAsync(int stateId, CancellationToken ct = default)
        => GetAsync($"private/v1/states/{stateId}", cancellationToken: ct);
}

public sealed class CityResource(IFalconHttpTransport http, FalconConfig config) : ResourceBase(http, config)
{
    public Task<ApiResponse> ListAsync(int? stateId = null, CancellationToken ct = default)
    {
        var query = stateId is not null ? new Dictionary<string, string?> { ["state_id"] = stateId.ToString() } : null;
        return GetAsync("private/v1/cities", query, ct);
    }

    public Task<ApiResponse> ShowAsync(int cityId, CancellationToken ct = default)
        => GetAsync($"private/v1/cities/{cityId}", cancellationToken: ct);
}
