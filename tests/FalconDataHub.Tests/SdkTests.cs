using System.Net;
using System.Text;
using QuantumTecnology.FalconDataHub.Exceptions;
using QuantumTecnology.FalconDataHub.Http;
using QuantumTecnology.FalconDataHub.Response;
using Xunit;

namespace QuantumTecnology.FalconDataHub.Tests;

internal sealed class SpyTransport : IFalconHttpTransport
{
    public List<(HttpMethod Method, string Path, IReadOnlyDictionary<string, string?>? Query)> Calls { get; } = [];

    public Task<ApiResponse> RequestAsync(
        HttpMethod method,
        string path,
        string token,
        IReadOnlyDictionary<string, string?>? query = null,
        object? body = null,
        CancellationToken cancellationToken = default)
    {
        Calls.Add((method, path, query));
        return Task.FromResult(ApiResponse.FromJson("{}", 200));
    }
}

internal sealed class StubHandler(HttpStatusCode status, string json, string? retryAfter = null) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var resp = new HttpResponseMessage(status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
        if (retryAfter is not null)
        {
            resp.Headers.TryAddWithoutValidation("Retry-After", retryAfter);
        }
        return Task.FromResult(resp);
    }
}

public class SdkTests
{
    [Fact]
    public async Task VehicleSearchNormalizesPlate()
    {
        var spy = new SpyTransport();
        var dh = new FalconDataHubClient(new FalconConfig("fdx_test"), spy);
        await dh.Vehicle.SearchAsync("abc-1d23");
        Assert.Equal("private/v1/vehicles/ABC1D23/search", spy.Calls[^1].Path);
    }

    [Fact]
    public async Task CnpjKeepsAlphanumericCharacters()
    {
        var spy = new SpyTransport();
        var dh = new FalconDataHubClient(new FalconConfig("fdx_test"), spy);
        await dh.Cnpj.SearchAsync("12.ABC.345/0001-99");
        Assert.Equal("private/v1/cnpj/12ABC345000199/search", spy.Calls[^1].Path);
    }

    [Fact]
    public async Task IpSearchPassesDatabaseIdInPath()
    {
        var spy = new SpyTransport();
        var dh = new FalconDataHubClient(new FalconConfig("fdx_test"), spy);
        await dh.Ip.SearchAsync("8.8.8.8", databaseId: 1);
        Assert.Equal("private/v1/ip/8.8.8.8/search/database-id/1", spy.Calls[^1].Path);
    }

    [Fact]
    public async Task BcbIpcaPassesYearInPath()
    {
        var spy = new SpyTransport();
        var dh = new FalconDataHubClient(new FalconConfig("fdx_test"), spy);
        await dh.Bcb.IpcaAsync(2025);
        Assert.Equal("private/v1/bcb/ipca/2025", spy.Calls[^1].Path);
    }

    [Fact]
    public async Task FiscalServiceCodesPassesFilterItem()
    {
        var spy = new SpyTransport();
        var dh = new FalconDataHubClient(new FalconConfig("fdx_test"), spy);
        await dh.Fiscal.ServiceCodesListAsync(search: "software", item: 1, page: 2);
        Assert.Equal("private/v1/service-codes", spy.Calls[^1].Path);
        Assert.Equal("1", spy.Calls[^1].Query!["filter[item]"]);
    }

    [Fact]
    public void ApiResponseExtractsPaginationMeta()
    {
        var r = ApiResponse.FromJson("""{"data":[{"id":1}],"pagination":{"current_page":2,"total":500}}""", 200);
        Assert.Equal(2, r.Meta["current_page"]);
        Assert.Equal(500, r.Meta["total"]);
    }

    [Fact]
    public async Task HttpClientMapsTypedExceptions()
    {
        var cfg = new FalconConfig("fdx_test", "http://base");

        var forbidden = new FalconHttpClient(cfg, new StubHandler(HttpStatusCode.Forbidden, """{"message":"sem permissao","ability":"data:read"}"""));
        var ex403 = await Assert.ThrowsAsync<ForbiddenException>(() => forbidden.RequestAsync(HttpMethod.Get, "x", "t"));
        Assert.Equal("data:read", ex403.Ability);

        var quota = new FalconHttpClient(cfg, new StubHandler(HttpStatusCode.PaymentRequired, """{"message":"cota","code":"vehicle_daily_quota_exceeded","data":{"resets_at":"2026-12-19T00:00:00Z"}}"""));
        var ex402 = await Assert.ThrowsAsync<QuotaExceededException>(() => quota.RequestAsync(HttpMethod.Get, "x", "t"));
        Assert.True(ex402.IsVehicleDailyQuota);
        Assert.Equal("2026-12-19T00:00:00Z", ex402.ResetsAt);

        var rate = new FalconHttpClient(cfg, new StubHandler(HttpStatusCode.TooManyRequests, """{"message":"devagar"}""", "45"));
        var ex429 = await Assert.ThrowsAsync<RateLimitException>(() => rate.RequestAsync(HttpMethod.Get, "x", "t"));
        Assert.Equal(45, ex429.RetryAfter);
    }
}
