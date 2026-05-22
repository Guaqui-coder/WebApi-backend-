using MediatR;

namespace MiApp.Application.Commands;

public record DeleteProductCommand(int Id) : IRequest<Unit>;
