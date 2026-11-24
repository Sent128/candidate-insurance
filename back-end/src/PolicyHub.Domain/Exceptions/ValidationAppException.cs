namespace back_end.src.PolicyHub.Domain.Exceptions;

public class ValidationAppException : Exception
{
    public IDictionary<string, string[]> Errors { get; }
    public object Value { get; }

    public ValidationAppException(string message, IDictionary<string, string[]>? errors = null)
        : base(message)
    {
        Errors = errors ?? new Dictionary<string, string[]>();
    }

    public ValidationAppException(IDictionary<string, string[]> errors, string message = "Validation failed")
        : base(message)
    {
        Errors = errors;
    }
}