using System.Text.Json;

namespace QuantumTecnology.FalconDataHub.Response;

public sealed class ApiResponse
{
    private static readonly string[] PageKeys = ["current_page", "last_page", "per_page", "total", "from", "to"];

    public bool Success { get; }
    public int StatusCode { get; }
    public string Message { get; }
    public JsonElement Data { get; }
    public IReadOnlyDictionary<string, object?> Errors { get; }
    public IReadOnlyDictionary<string, int> Meta { get; }

    public ApiResponse(
        bool success,
        int statusCode,
        string message,
        JsonElement data,
        IReadOnlyDictionary<string, object?>? errors = null,
        IReadOnlyDictionary<string, int>? meta = null)
    {
        Success = success;
        StatusCode = statusCode;
        Message = message;
        Data = data;
        Errors = errors ?? new Dictionary<string, object?>();
        Meta = meta ?? new Dictionary<string, int>();
    }

    public string? GetString(string key, string? defaultValue = null)
    {
        if (Data.ValueKind == JsonValueKind.Object && Data.TryGetProperty(key, out var prop))
        {
            return prop.ValueKind == JsonValueKind.String ? prop.GetString() : prop.ToString();
        }
        return defaultValue;
    }

    public static ApiResponse FromJson(string rawJson, int statusCode)
    {
        var ok = statusCode is >= 200 and < 300;
        if (string.IsNullOrWhiteSpace(rawJson))
        {
            using var emptyDoc = JsonDocument.Parse("{}");
            return new ApiResponse(ok, statusCode, ok ? "OK" : "Error", emptyDoc.RootElement.Clone());
        }

        JsonDocument doc;
        try
        {
            doc = JsonDocument.Parse(rawJson);
        }
        catch (JsonException)
        {
            using var emptyDoc = JsonDocument.Parse("{}");
            return new ApiResponse(ok, statusCode, ok ? "OK" : "Error", emptyDoc.RootElement.Clone());
        }

        using (doc)
        {
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                return new ApiResponse(ok, statusCode, ok ? "OK" : "Error", root.Clone());
            }

            var success = root.TryGetProperty("success", out var succProp) && succProp.ValueKind is JsonValueKind.True or JsonValueKind.False
                ? succProp.GetBoolean()
                : ok;

            var message = root.TryGetProperty("message", out var msgProp) && msgProp.ValueKind == JsonValueKind.String && !string.IsNullOrEmpty(msgProp.GetString())
                ? msgProp.GetString()!
                : (success ? "OK" : "Error");

            var data = root.TryGetProperty("data", out var dataProp) ? dataProp : root;

            var errors = new Dictionary<string, object?>();
            if (root.TryGetProperty("errors", out var errProp) && errProp.ValueKind == JsonValueKind.Object)
            {
                foreach (var prop in errProp.EnumerateObject())
                {
                    errors[prop.Name] = prop.Value.Clone();
                }
            }

            var meta = new Dictionary<string, int>();
            ExtractPageKeys(root, meta);

            if (root.TryGetProperty("pagination", out var pagProp) && pagProp.ValueKind == JsonValueKind.Object)
            {
                ExtractPageKeys(pagProp, meta);
            }

            if (data.ValueKind == JsonValueKind.Object && data.TryGetProperty("current_page", out _))
            {
                ExtractPageKeys(data, meta);
                if (data.TryGetProperty("data", out var innerData))
                {
                    data = innerData;
                }
            }

            return new ApiResponse(success, statusCode, message, data.Clone(), errors, meta);
        }
    }

    private static void ExtractPageKeys(JsonElement element, Dictionary<string, int> meta)
    {
        foreach (var key in PageKeys)
        {
            if (element.TryGetProperty(key, out var val) && val.ValueKind == JsonValueKind.Number && val.TryGetInt32(out var num))
            {
                meta[key] = num;
            }
        }
    }
}
