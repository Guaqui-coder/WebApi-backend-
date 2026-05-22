using MediatR;
using MiApp.Application.Commands;
using MiApp.Application.DTOs.Products;
using MiApp.Application.Interfaces;
using MiApp.Domain.Entities;
using MiApp.Domain.Exceptions;

namespace MiApp.Application.Handlers;

// Handler del Command → valida, crea la entidad y la persiste via repositorio
public class CreateProductHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IProductRepository _productRepository;

    public CreateProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Validaciones de dominio (reglas de negocio)
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new DomainException("El nombre del producto es obligatorio.");

        if (request.Price <= 0)
            throw new DomainException("El precio debe ser mayor a 0.");

        if (request.Stock < 0)
            throw new DomainException("El stock no puede ser negativo.");

        // Crear entidad de dominio
        var product = new Product
        {
            Name  = request.Name,
            Price = request.Price,
            Stock = request.Stock
        };

        // Persistir via repositorio (no toca DbContext directamente)
        await _productRepository.AddAsync(product);

        return new ProductDto
        {
            Id    = product.Id,
            Name  = product.Name,
            Price = product.Price,
            Stock = product.Stock
        };
    }
}
