namespace MiApp.Domain.Exceptions;

// Excepción propia del dominio: se lanza cuando se viola una regla de negocio
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
