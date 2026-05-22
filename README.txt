MiApp Stock API - .NET 8

COMO EJECUTAR

1. Abrir terminal en la carpeta del proyecto

2. Restaurar paquetes:
   dotnet restore

3. Ejecutar la API:
   dotnet run --project src/MiApp.WebApi

4. Abrir Swagger:
   http://localhost:5000/swagger


LOGIN DE PRUEBA

POST /api/Auth/login

{
  "email": "admin@test.com",
  "password": "123456"
}

Copiar el token y usarlo en Authorize.


ENDPOINTS

Auth
- POST /api/Auth/login

Categories
- GET /api/Categories
- GET /api/Categories/{id}
- POST /api/Categories
- PUT /api/Categories/{id}
- DELETE /api/Categories/{id}

Products
- GET /api/Products
- GET /api/Products/{id}
- POST /api/Products
- PUT /api/Products/{id}
- DELETE /api/Products/{id}


TECNOLOGIAS USADAS

- ASP.NET Core 8
- Entity Framework Core
- SQLite
- JWT
- MediatR
- Swagger


ESTRUCTURA

- MiApp.Domain
- MiApp.Application
- MiApp.Infrastructure
- MiApp.WebApi