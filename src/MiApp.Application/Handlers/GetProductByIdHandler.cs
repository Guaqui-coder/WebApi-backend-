using MediatR;
using MiApp.Application.DTOs.Products;
using MiApp.Application.Interfaces;
using MiApp.Application.Queries;

namespace MiApp.Application.Handlers;

public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    private readonly IProductRepository _productRepository;

    public GetProductByIdHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id);
        if (product is null) return null;
        return new ProductDto { Id = product.Id, Name = product.Name, Price = product.Price, Stock = product.Stock };
    }
}
