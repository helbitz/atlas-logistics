namespace Atlas.Domain.Exceptions;

public class DomainException : Exception
{
    public virtual string Code { get; protected set; } = "DOMAIN_ERROR";
    public Dictionary<string, string[]> Errors { get; } = new();

    public DomainException(string message) : base(message) { }

    public DomainException(string code, string message) : base(message)
    {
        Code = code;
    }

    public DomainException(string message, Dictionary<string, string[]> errors) : base(message)
    {
        Code = "VALIDATION_ERROR";
        Errors = errors;
    }
}
