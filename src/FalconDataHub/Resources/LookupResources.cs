using QuantumTecnology.FalconDataHub.Http;
using QuantumTecnology.FalconDataHub.Response;

namespace QuantumTecnology.FalconDataHub.Resources;

public sealed class VehicleResource(IFalconHttpTransport http, FalconConfig config) : ResourceBase(http, config)
{
    public Task<ApiResponse> SearchAsync(string placa, CancellationToken ct = default)
        => GetAsync($"private/v1/vehicles/{Document(placa)}/search", cancellationToken: ct);

    public string ImageUrl(string placa)
        => $"{Config.BaseUrl}/private/v1/vehicles/{Document(placa)}/image";
}

public sealed class CnpjResource(IFalconHttpTransport http, FalconConfig config) : ResourceBase(http, config)
{
    public Task<ApiResponse> SearchAsync(string cnpj, CancellationToken ct = default)
        => GetAsync($"private/v1/cnpj/{Document(cnpj)}/search", cancellationToken: ct);
}

public sealed class CepResource(IFalconHttpTransport http, FalconConfig config) : ResourceBase(http, config)
{
    public Task<ApiResponse> SearchAsync(string cep, CancellationToken ct = default)
        => GetAsync($"private/v1/cep/{Digits(cep)}/search", cancellationToken: ct);
}

public sealed class CnaeResource(IFalconHttpTransport http, FalconConfig config) : ResourceBase(http, config)
{
    public Task<ApiResponse> SearchAsync(string cnae, CancellationToken ct = default)
        => GetAsync($"private/v1/cnae/{Digits(cnae)}/search", cancellationToken: ct);
}

public sealed class NcmResource(IFalconHttpTransport http, FalconConfig config) : ResourceBase(http, config)
{
    public Task<ApiResponse> SearchAsync(string ncm, CancellationToken ct = default)
        => GetAsync($"private/v1/ncm/{Digits(ncm)}/search", cancellationToken: ct);
}

public sealed class IpResource(IFalconHttpTransport http, FalconConfig config) : ResourceBase(http, config)
{
    public Task<ApiResponse> SearchAsync(string ip, int? databaseId = null, CancellationToken ct = default)
    {
        var path = $"private/v1/ip/{ip}/search";
        if (databaseId is not null)
        {
            path += $"/database-id/{databaseId}";
        }
        return GetAsync(path, cancellationToken: ct);
    }
}

public sealed class ActionResource(IFalconHttpTransport http, FalconConfig config) : ResourceBase(http, config)
{
    public Task<ApiResponse> SearchAsync(string action, CancellationToken ct = default)
        => GetAsync($"private/v1/action/{Uri.EscapeDataString(action.ToUpperInvariant())}/search", cancellationToken: ct);
}
