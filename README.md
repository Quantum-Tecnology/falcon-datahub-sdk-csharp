# QuantumTecnology.FalconDataHub (C# / .NET)

SDK C#/.NET oficial do **[Falcon DataHub](https://datahub.falcon-server.com.br)** — dados públicos do Brasil numa API só: placas de veículo, CNPJ, CEP, Tabela FIPE, ações/FIIs da B3, indicadores do Banco Central, market data cripto, códigos fiscais, localidades e validação de documentos.

- ⚡ **Zero dependências externas** — usa apenas `HttpClient` e `System.Text.Json` do .NET 8.
- 🧩 **Async-first** — `await dh.Vehicle.SearchAsync("ABC1D23")`, resposta normalizada em `ApiResponse`.
- 🧯 **Exceções tipadas** — cota, rate limit, permissão e validação viram exceções próprias.
- 🔑 **Autenticação simples** — chave `fdx_` por parâmetro ou variável de ambiente (`DATAHUB_TOKEN`).

---

## Requisitos

- **.NET 8.0+**

## Instalação

```bash
dotnet add package QuantumTecnology.FalconDataHub
```

---

## Configuração

```csharp
using QuantumTecnology.FalconDataHub;

var dh = new FalconDataHubClient(token: "fdx_sua_chave");
// ou usando DATAHUB_TOKEN no ambiente:
// var dh = new FalconDataHubClient();
```

---

## Uso por Recurso

```csharp
// Veículos (placa Mercosul ou antiga)
var carro = await dh.Vehicle.SearchAsync("ABC1D23");
var imgUrl = dh.Vehicle.ImageUrl("ABC1D23");

// CNPJ (inclusive alfanumérico 2026), CEP, CNAE, NCM, IP e Ações
var empresa = await dh.Cnpj.SearchAsync("11.222.333/0001-44");
var cep = await dh.Cep.SearchAsync("01001-000");
var cnae = await dh.Cnae.SearchAsync("6201-5/01");
var ncm = await dh.Ncm.SearchAsync("8517.12.31");
var geo = await dh.Ip.SearchAsync("8.8.8.8", databaseId: 1);
var petr4 = await dh.Action.SearchAsync("PETR4");

// Market Data / Candles (Cripto)
var candles = await dh.MarketData.CandlesAsync("BTC/USDT", "1h", "2026-07-01", "2026-07-10");
var dump = await dh.MarketData.DumpAsync("BTC/USDT", "5m");
var pairs = await dh.MarketData.PairsAsync();

// Tabela FIPE
var brands = await dh.Fipe.BrandsAsync("cars");
var price = await dh.Fipe.PriceAsync("cars", "59", "5940", "2024-1");

// Banco Central (BCB)
var selic = await dh.Bcb.SelicAsync();
var ipca2025 = await dh.Bcb.IpcaAsync(2025);
var cambio = await dh.Bcb.CurrencyAsync("USD", "BRL");

// Localidades (IBGE)
var states = await dh.States.ListAsync();
var cities = await dh.Cities.ListAsync(stateId: 35);

// Fiscal (CFOP, CST, NFS-e Nacional e Municipal)
var cfop = await dh.Fiscal.CfopAsync("5102");
var servicos = await dh.Fiscal.ServiceCodesListAsync(search: "software", item: 1, page: 1);
var mun = await dh.Fiscal.MunicipalServiceCodesListAsync(municipioIbge: "3501608", cTribNac: "080201");

// Brasil & Validação & Consumo
var ddd = await dh.Brasil.DddAsync("11");
var feriados = await dh.Brasil.HolidaysAsync(2026);
var pix = await dh.Validate.PixAsync("email@exemplo.com");
var uso = await dh.Usage.ShowAsync();
```

---

## Tratamento de Erros

```csharp
using QuantumTecnology.FalconDataHub;
using QuantumTecnology.FalconDataHub.Exceptions;

try
{
    var r = await dh.Vehicle.SearchAsync("ABC1D23");
}
catch (QuotaExceededException ex) when (ex.IsVehicleDailyQuota)
{
    Console.WriteLine($"Cota diária de placa nova esgotada; renova em: {ex.ResetsAt}");
}
catch (RateLimitException ex)
{
    Console.WriteLine($"Limite por hora atingido; aguarde {ex.RetryAfter}s");
}
catch (ForbiddenException ex)
{
    Console.WriteLine($"Falta permissão na chave fdx_: {ex.Ability}");
}
catch (ValidationException ex)
{
    Console.WriteLine($"Parâmetros inválidos: {ex.Errors.Count} campo(s)");
}
catch (NotFoundException)
{
    Console.WriteLine("Não encontrado");
}
```

---

## Licença

[MIT](LICENSE)
