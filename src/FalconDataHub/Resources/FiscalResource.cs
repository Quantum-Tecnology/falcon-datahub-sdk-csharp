using QuantumTecnology.FalconDataHub.Http;
using QuantumTecnology.FalconDataHub.Response;

namespace QuantumTecnology.FalconDataHub.Resources;

public sealed class FiscalResource(IFalconHttpTransport http, FalconConfig config) : ResourceBase(http, config)
{
    public Task<ApiResponse> CfopListAsync(string? filter = null, CancellationToken ct = default)
    {
        var query = !string.IsNullOrEmpty(filter) ? new Dictionary<string, string?> { ["filter"] = filter } : null;
        return GetAsync("private/v1/fiscal/cfop", query, ct);
    }

    public Task<ApiResponse> CfopAsync(string code, CancellationToken ct = default)
        => GetAsync($"private/v1/fiscal/cfop/{code}", cancellationToken: ct);

    public Task<ApiResponse> CstListAsync(string type, CancellationToken ct = default)
        => GetAsync($"private/v1/fiscal/cst/{type}", cancellationToken: ct);

    public Task<ApiResponse> CstAsync(string type, string code, CancellationToken ct = default)
        => GetAsync($"private/v1/fiscal/cst/{type}/{code}", cancellationToken: ct);

    public Task<ApiResponse> ServiceCodesListAsync(
        string? search = null,
        int? item = null,
        int? page = null,
        CancellationToken ct = default)
    {
        var query = new Dictionary<string, string?>();
        if (!string.IsNullOrEmpty(search)) query["search"] = search;
        if (item is not null) query["filter[item]"] = item.ToString();
        if (page is not null) query["page"] = page.ToString();
        return GetAsync("private/v1/service-codes", query.Count > 0 ? query : null, ct);
    }

    public Task<ApiResponse> ServiceCodeAsync(int codeId, CancellationToken ct = default)
        => GetAsync($"private/v1/service-codes/{codeId}", cancellationToken: ct);

    public Task<ApiResponse> MunicipalServiceCodesListAsync(
        string? municipioIbge = null,
        string? cTribNac = null,
        string? search = null,
        int? page = null,
        CancellationToken ct = default)
    {
        var query = new Dictionary<string, string?>();
        if (!string.IsNullOrEmpty(municipioIbge)) query["filter[municipio_ibge]"] = municipioIbge;
        if (!string.IsNullOrEmpty(cTribNac)) query["filter[c_trib_nac]"] = cTribNac;
        if (!string.IsNullOrEmpty(search)) query["search"] = search;
        if (page is not null) query["page"] = page.ToString();
        return GetAsync("private/v1/municipal-service-codes", query.Count > 0 ? query : null, ct);
    }

    public Task<ApiResponse> MunicipalServiceCodeAsync(int codeId, CancellationToken ct = default)
        => GetAsync($"private/v1/municipal-service-codes/{codeId}", cancellationToken: ct);
}
