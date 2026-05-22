using MediatR;
using MiApp.Application.DTOs.Categories;

namespace MiApp.Application.Queries;

public record GetCategoriesQuery() : IRequest<IEnumerable<CategoryDto>>;
