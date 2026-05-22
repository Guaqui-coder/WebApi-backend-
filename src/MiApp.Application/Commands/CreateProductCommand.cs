using MediatR;
using MiApp.Application.DTOs.Products;

namespace MiApp.Application.Commands;

// Command = "pedido de modificación" → crea un producto y devuelve el DTO creado
public record CreateProductCommand(string Name, decimal Price, int Stock) : IRequest<ProductDto>;
