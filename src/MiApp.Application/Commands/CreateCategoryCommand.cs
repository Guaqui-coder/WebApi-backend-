using MediatR;
using MiApp.Application.DTOs.Categories;

namespace MiApp.Application.Commands;

public record CreateCategoryCommand(string Name) : IRequest<CategoryDto>;
