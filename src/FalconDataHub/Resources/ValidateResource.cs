using QuantumTecnology.FalconDataHub.Http;
using QuantumTecnology.FalconDataHub.Response;

namespace QuantumTecnology.FalconDataHub.Resources;

public sealed class ValidateResource(IFalconHttpTransport http, FalconConfig config) : ResourceBase(http, config)
{
    public Task<ApiResponse> CpfAsync(string cpf, CancellationToken ct = default)
        => GetAsync($"private/v1/validate/cpf/{Digits(cpf)}", cancellationToken: ct);

    public Task<ApiResponse> CnpjAsync(string cnpj, CancellationToken ct = default)
        => GetAsync($"private/v1/validate/cnpj/{Document(cnpj)}", cancellationToken: ct);

    public Task<ApiResponse> PixAsync(string key, CancellationToken ct = default)
        => GetAsync($"private/v1/validate/pix/{Uri.EscapeDataString(key)}", cancellationToken: ct);

    public Task<ApiResponse> GenerateCpfAsync(CancellationToken ct = default)
        => GetAsync("private/v1/validate/generate/cpf", cancellationToken: ct);

    public Task<ApiResponse> GenerateCnpjAsync(CancellationToken ct = default)
        => GetAsync("private/v1/validate/generate/cnpj", cancellationToken: ct);
}
