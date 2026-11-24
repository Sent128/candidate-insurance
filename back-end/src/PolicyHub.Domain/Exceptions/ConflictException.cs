namespace back_end.src.PolicyHub.Domain.Exceptions;

public class ConflictException : Exception
{
    public IDictionary<string, string[]>? Errors { get; }

    public ConflictException(string message, IDictionary<string, string[]>? errors = null)
        : base(message)
    {
        Errors = errors;
    }
}