using QuantumTecnology.FalconDataHub.Http;
using QuantumTecnology.FalconDataHub.Response;

namespace QuantumTecnology.FalconDataHub.Resources;

public sealed class FipeResource(IFalconHttpTransport http, FalconConfig config) : ResourceBase(http, config)
{
    public Task<ApiResponse> BrandsAsync(string vehicleType, CancellationToken ct = default)
        => GetAsync($"private/v1/fipe/{vehicleType}/brands", cancellationToken: ct);

    public Task<ApiResponse> ModelsAsync(string vehicleType, string brandCode, CancellationToken ct = default)
        => GetAsync($"private/v1/fipe/{vehicleType}/brands/{brandCode}/models", cancellationToken: ct);

    public Task<ApiResponse> YearsAsync(string vehicleType, string brandCode, string modelCode, CancellationToken ct = default)
        => GetAsync($"private/v1/fipe/{vehicleType}/brands/{brandCode}/models/{modelCode}/years", cancellationToken: ct);

    public Task<ApiResponse> PriceAsync(string vehicleType, string brandCode, string modelCode, string yearCode, CancellationToken ct = default)
        => GetAsync($"private/v1/fipe/{vehicleType}/brands/{brandCode}/models/{modelCode}/years/{yearCode}", cancellationToken: ct);
}
