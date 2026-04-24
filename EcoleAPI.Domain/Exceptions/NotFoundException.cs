namespace EcoleAPI.Domain.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string name, object key)
        : base($"Entite '{name}' avec la cle ({key}) est introuvable.")
    {
    }
}
