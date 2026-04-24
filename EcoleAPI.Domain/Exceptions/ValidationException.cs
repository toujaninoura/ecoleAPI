namespace EcoleAPI.Domain.Exceptions;

public class DomainValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public DomainValidationException(IDictionary<string, string[]> errors)
        : base("Une ou plusieurs erreurs de validation se sont produites.")
    {
        Errors = errors;
    }
}
