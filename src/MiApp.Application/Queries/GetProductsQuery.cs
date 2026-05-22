using MediatR;
using MiApp.Application.DTOs.Products;

namespace MiApp.Application.Queries;

// Query = "pedido de consulta sin efecto" → devuelve lista de productos
public record GetProductsQuery() : IRequest<IEnumerable<ProductDto>>;
