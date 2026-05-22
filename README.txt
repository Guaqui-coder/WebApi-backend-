MiApp Stock API - .NET 8 Web API
COMO CORRER EL PROYECTO

1. Abrir una terminal en la carpeta raiz del proyecto (donde esta MiApp.sln)

2. Restaurar paquetes:
   dotnet restore

3. Compilar:
   dotnet build

4. Correr la API:
   dotnet run --project src/MiApp.WebApi

5. Abrir Swagger en el navegador:
   http://localhost:5000/swagger


COMO PROBAR
-----------
1. Hacer POST /api/Auth/login con:
   {
     "email": "admin@test.com",
     "password": "123456"
   }

2. Copiar el token que devuelve

3. Hacer clic en "Authorize" (arriba a la derecha en Swagger)
   Pegar: Bearer <token>

4. Ya se pueden usar todos los endpoints


ENDPOINTS DISPONIBLES
---------------------
POST   /api/Auth/login

GET    /api/Categories
GET    /api/Categories/{id}
POST   /api/Categories
PUT    /api/Categories/{id}
DELETE /api/Categories/{id}

GET    /api/Products
GET    /api/Products/{id}
POST   /api/Products
PUT    /api/Products/{id}
DELETE /api/Products/{id}


DATOS DE PRUEBA (cargados automaticamente al iniciar)
------------------------------------------------------
Usuario:    admin@test.com / 123456
Categorias: Electronica, Ropa, Alimentos


ESTRUCTURA DEL PROYECTO (Clean Architecture)
--------------------------------------------
MiApp.Domain          -> Entidades y excepciones de dominio
MiApp.Application     -> Casos de uso (Commands, Queries, Handlers, DTOs)
MiApp.Infrastructure  -> EF Core, SQLite, Repositorios, JWT
MiApp.WebApi          -> Controllers, Program.cs, configuracion


TECNOLOGIAS
-----------
- ASP.NET Core 8 (Controllers)
- Entity Framework Core 8 + SQLite
- MediatR 12 (CQRS)
- JWT Bearer Authentication
- Swagger / Swashbuckle
