namespace backend_user.Api.Responses;

public record ErrorResponse(string Message, string? Code = null, IDictionary<string, string[]>? Errors = null);
