using MediatR;

namespace MiApp.Application.Commands;

public record DeleteCategoryCommand(int Id) : IRequest<Unit>;
