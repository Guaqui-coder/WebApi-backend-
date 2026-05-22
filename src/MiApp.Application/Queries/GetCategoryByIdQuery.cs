using MediatR;
using MiApp.Application.DTOs.Categories;

namespace MiApp.Application.Queries;

public record GetCategoryByIdQuery(int Id) : IRequest<CategoryDto?>;
