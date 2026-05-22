using MediatR;
using MiApp.Application.DTOs.Products;
using MiApp.Application.Interfaces;
using MiApp.Application.Queries;

namespace MiApp.Application.Handlers;

// Handler de la Query → consulta el repositorio y devuelve los productos como DTOs
public class GetProductsHandler : IRequestHandler<GetProductsQuery, IEnumerable<ProductDto>>
{
    private readonly IProductRepository _productRepository;

    public GetProductsHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<IEnumerable<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetAllAsync();

        return products.Select(p => new ProductDto
        {
            Id    = p.Id,
            Name  = p.Name,
            Price = p.Price,
            Stock = p.Stock
        });
    }
}
