using MediatR;
using MiApp.Application.Commands;
using MiApp.Application.Interfaces;
using MiApp.Domain.Exceptions;

namespace MiApp.Application.Handlers;

public class DeleteCategoryHandler : IRequestHandler<DeleteCategoryCommand, Unit>
{
    private readonly ICategoryRepository _categoryRepository;

    public DeleteCategoryHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<Unit> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(request.Id)
            ?? throw new DomainException($"Categoría con id {request.Id} no encontrada.");

        await _categoryRepository.DeleteAsync(category.Id);
        return Unit.Value;
    }
}
