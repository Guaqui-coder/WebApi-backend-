using MiApp.Application.DTOs.Auth;
using MiApp.Application.Interfaces;
using MiApp.Domain.Exceptions;

namespace MiApp.Application.UseCases.Auth;

// Caso de uso de autenticación: recibe credenciales y devuelve JWT
public class LoginUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;

    public LoginUseCase(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }

    public async Task<LoginResponseDto> ExecuteAsync(LoginRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            throw new DomainException("Email y contraseña son obligatorios.");

        var user = await _userRepository.GetByEmailAsync(request.Email)
            ?? throw new DomainException("Email o contraseña incorrectos.");

        if (user.Password != request.Password)
            throw new DomainException("Email o contraseña incorrectos.");

        var token = _tokenService.GenerateToken(user);

        return new LoginResponseDto
        {
            Token = token,
            Name  = user.Name,
            Email = user.Email
        };
    }
}
