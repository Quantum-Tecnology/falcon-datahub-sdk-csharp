using QuantumTecnology.FalconDataHub.Http;
using QuantumTecnology.FalconDataHub.Response;

namespace QuantumTecnology.FalconDataHub.Resources;

public sealed class BrasilResource(IFalconHttpTransport http, FalconConfig config) : ResourceBase(http, config)
{
    public Task<ApiResponse> DddAsync(string ddd, CancellationToken ct = default)
        => GetAsync($"private/v1/brasil/ddd/{Digits(ddd)}", cancellationToken: ct);

    public Task<ApiResponse> BanksAsync(CancellationToken ct = default)
        => GetAsync("private/v1/brasil/banks", cancellationToken: ct);

    public Task<ApiResponse> BankAsync(string code, CancellationToken ct = default)
        => GetAsync($"private/v1/brasil/banks/{code}", cancellationToken: ct);

    public Task<ApiResponse> HolidaysAsync(int year, CancellationToken ct = default)
        => GetAsync($"private/v1/brasil/holidays/{year}", cancellationToken: ct);
}
