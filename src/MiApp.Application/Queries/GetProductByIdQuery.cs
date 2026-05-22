using MediatR;
using MiApp.Application.DTOs.Products;

namespace MiApp.Application.Queries;

public record GetProductByIdQuery(int Id) : IRequest<ProductDto?>;
