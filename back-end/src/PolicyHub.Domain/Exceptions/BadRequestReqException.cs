namespace back_end.src.PolicyHub.Domain.Exceptions;

public class BadRequestReqException : Exception
{
    public IDictionary<string, string[]>? Errors { get; }
    public BadRequestReqException(IDictionary<string, string[]>? errors = null, string message = "Validation failed")
        : base(message)
    {
        Errors = errors ?? new Dictionary<string, string[]>();
    }
}