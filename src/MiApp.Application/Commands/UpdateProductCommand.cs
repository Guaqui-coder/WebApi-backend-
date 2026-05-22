using MediatR;
using MiApp.Application.DTOs.Products;

namespace MiApp.Application.Commands;

public record UpdateProductCommand(int Id, string Name, decimal Price, int Stock) : IRequest<ProductDto>;
