using MediatR;
using MiApp.Application.DTOs.Categories;

namespace MiApp.Application.Commands;

public record UpdateCategoryCommand(int Id, string Name) : IRequest<CategoryDto>;
