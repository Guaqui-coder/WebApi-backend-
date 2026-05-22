using MediatR;
using MiApp.Application.Commands;
using MiApp.Application.DTOs.Categories;
using MiApp.Application.Interfaces;
using MiApp.Domain.Exceptions;

namespace MiApp.Application.Handlers;

public class UpdateCategoryHandler : IRequestHandler<UpdateCategoryCommand, CategoryDto>
{
    private readonly ICategoryRepository _categoryRepository;

    public UpdateCategoryHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<CategoryDto> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(request.Id)
            ?? throw new DomainException($"Categoría con id {request.Id} no encontrada.");

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new DomainException("El nombre de la categoría es obligatorio.");

        category.Name = request.Name;

        await _categoryRepository.UpdateAsync(category);
        return new CategoryDto { Id = category.Id, Name = category.Name };
    }
}
