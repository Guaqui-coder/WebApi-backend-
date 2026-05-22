using MediatR;
using MiApp.Application.DTOs.Categories;
using MiApp.Application.Interfaces;
using MiApp.Application.Queries;

namespace MiApp.Application.Handlers;

public class GetCategoryByIdHandler : IRequestHandler<GetCategoryByIdQuery, CategoryDto?>
{
    private readonly ICategoryRepository _categoryRepository;

    public GetCategoryByIdHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<CategoryDto?> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(request.Id);
        if (category is null) return null;
        return new CategoryDto { Id = category.Id, Name = category.Name };
    }
}
