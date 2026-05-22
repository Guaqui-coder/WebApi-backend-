using MiApp.Domain.Entities;

namespace MiApp.Application.Interfaces;

// Solo lo que necesita el login: buscar usuario por email
public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
}
