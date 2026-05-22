using MediatR;
using MiApp.Application.Commands;
using MiApp.Application.DTOs.Categories;
using MiApp.Application.Interfaces;
using MiApp.Domain.Entities;
using MiApp.Domain.Exceptions;

namespace MiApp.Application.Handlers;

public class CreateCategoryHandler : IRequestHandler<CreateCategoryCommand, CategoryDto>
{
    private readonly ICategoryRepository _categoryRepository;

    public CreateCategoryHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<CategoryDto> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new DomainException("El nombre de la categoría es obligatorio.");

        var category = new Category { Name = request.Name };

        await _categoryRepository.AddAsync(category);

        return new CategoryDto { Id = category.Id, Name = category.Name };
    }
}
