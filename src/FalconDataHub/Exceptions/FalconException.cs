using QuantumTecnology.FalconDataHub.Response;

namespace QuantumTecnology.FalconDataHub.Exceptions;

public class FalconException : Exception
{
    public int? StatusCode { get; }
    public ApiResponse? Response { get; }

    public FalconException(string message, int? statusCode = null, ApiResponse? response = null, Exception? inner = null)
        : base(message, inner)
    {
        StatusCode = statusCode;
        Response = response;
    }
}

public sealed class AuthException : FalconException
{
    public AuthException(string message, int? statusCode = 401, ApiResponse? response = null)
        : base(message, statusCode, response) { }
}

public sealed class ForbiddenException : FalconException
{
    public string? Ability { get; }

    public ForbiddenException(string message, string? ability = null, int? statusCode = 403, ApiResponse? response = null)
        : base(message, statusCode, response)
    {
        Ability = ability;
    }
}

public sealed class NotFoundException : FalconException
{
    public NotFoundException(string message, int? statusCode = 404, ApiResponse? response = null)
        : base(message, statusCode, response) { }
}

public sealed class ValidationException : FalconException
{
    public IReadOnlyDictionary<string, object?> Errors { get; }

    public ValidationException(
        string message,
        IReadOnlyDictionary<string, object?>? errors = null,
        int? statusCode = 422,
        ApiResponse? response = null)
        : base(message, statusCode, response)
    {
        Errors = errors ?? new Dictionary<string, object?>();
    }
}

public sealed class QuotaExceededException : FalconException
{
    public const string VehicleDailyQuota = "vehicle_daily_quota_exceeded";
    public const string AiQuota = "insufficient_quota";

    public string? Reason { get; }
    public string? ResetsAt { get; }

    public bool IsVehicleDailyQuota => Reason == VehicleDailyQuota;

    public QuotaExceededException(
        string message,
        string? reason = null,
        string? resetsAt = null,
        int? statusCode = 402,
        ApiResponse? response = null)
        : base(message, statusCode, response)
    {
        Reason = reason;
        ResetsAt = resetsAt;
    }
}

public sealed class RateLimitException : FalconException
{
    public int? RetryAfter { get; }

    public RateLimitException(string message, int? retryAfter = null, int? statusCode = 429, ApiResponse? response = null)
        : base(message, statusCode, response)
    {
        RetryAfter = retryAfter;
    }
}

public sealed class ServerException : FalconException
{
    public ServerException(string message, int? statusCode = null, ApiResponse? response = null, Exception? inner = null)
        : base(message, statusCode, response, inner) { }
}

public sealed class FalconTimeoutException : FalconException
{
    public FalconTimeoutException(string message, Exception? inner = null)
        : base(message, null, null, inner) { }
}
