using QuantumTecnology.FalconDataHub.Http;
using QuantumTecnology.FalconDataHub.Resources;

namespace QuantumTecnology.FalconDataHub;

public sealed class FalconDataHubClient
{
    public VehicleResource Vehicle { get; }
    public CnpjResource Cnpj { get; }
    public CepResource Cep { get; }
    public CnaeResource Cnae { get; }
    public NcmResource Ncm { get; }
    public IpResource Ip { get; }
    public ActionResource Action { get; }
    public BcbResource Bcb { get; }
    public MarketDataResource MarketData { get; }
    public FipeResource Fipe { get; }
    public StateResource States { get; }
    public CityResource Cities { get; }
    public FiscalResource Fiscal { get; }
    public BrasilResource Brasil { get; }
    public ValidateResource Validate { get; }
    public UsageResource Usage { get; }

    public FalconDataHubClient(string? token = null, string? baseUrl = null, TimeSpan? timeout = null)
        : this(FalconConfig.FromEnv(token, baseUrl, timeout))
    {
    }

    public FalconDataHubClient(FalconConfig config, IFalconHttpTransport? transport = null)
    {
        var http = transport ?? new FalconHttpClient(config);

        Vehicle = new VehicleResource(http, config);
        Cnpj = new CnpjResource(http, config);
        Cep = new CepResource(http, config);
        Cnae = new CnaeResource(http, config);
        Ncm = new NcmResource(http, config);
        Ip = new IpResource(http, config);
        Action = new ActionResource(http, config);
        Bcb = new BcbResource(http, config);
        MarketData = new MarketDataResource(http, config);
        Fipe = new FipeResource(http, config);
        States = new StateResource(http, config);
        Cities = new CityResource(http, config);
        Fiscal = new FiscalResource(http, config);
        Brasil = new BrasilResource(http, config);
        Validate = new ValidateResource(http, config);
        Usage = new UsageResource(http, config);
    }
}
