using MediatR;
using MiApp.Application.Commands;
using MiApp.Application.Interfaces;
using MiApp.Domain.Exceptions;

namespace MiApp.Application.Handlers;

public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, Unit>
{
    private readonly IProductRepository _productRepository;

    public DeleteProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Unit> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id)
            ?? throw new DomainException($"Producto con id {request.Id} no encontrado.");

        await _productRepository.DeleteAsync(product.Id);
        return Unit.Value;
    }
}
