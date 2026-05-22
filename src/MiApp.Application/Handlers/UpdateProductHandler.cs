using MediatR;
using MiApp.Application.Commands;
using MiApp.Application.DTOs.Products;
using MiApp.Application.Interfaces;
using MiApp.Domain.Exceptions;

namespace MiApp.Application.Handlers;

public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, ProductDto>
{
    private readonly IProductRepository _productRepository;

    public UpdateProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id)
            ?? throw new DomainException($"Producto con id {request.Id} no encontrado.");

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new DomainException("El nombre del producto es obligatorio.");
        if (request.Price <= 0)
            throw new DomainException("El precio debe ser mayor a 0.");
        if (request.Stock < 0)
            throw new DomainException("El stock no puede ser negativo.");

        product.Name  = request.Name;
        product.Price = request.Price;
        product.Stock = request.Stock;

        await _productRepository.UpdateAsync(product);
        return new ProductDto { Id = product.Id, Name = product.Name, Price = product.Price, Stock = product.Stock };
    }
}
