using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MiApp.Application.Handlers;
using MiApp.Application.UseCases.Auth;
using MiApp.Infrastructure.Data;
using MiApp.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// ── Controllers ──────────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ── Swagger con soporte JWT Bearer ───────────────────────────────────────────
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "MiApp Stock API",
        Version     = "v1",
        Description = "API de stock con autenticación JWT · Productos · Categorías"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name        = "Authorization",
        Type        = SecuritySchemeType.Http,
        Scheme      = "Bearer",
        BearerFormat = "JWT",
        In          = ParameterLocation.Header,
        Description = "Ingresá el token. Ejemplo: Bearer eyJhbGci..."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// ── JWT Authentication ────────────────────────────────────────────────────────
var jwtKey = builder.Configuration["Jwt:Key"]!;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey        = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer          = false,
            ValidateAudience        = false
        };
    });

builder.Services.AddAuthorization();

// ── Infrastructure: DbContext + Repositories + JwtTokenService ───────────────
builder.Services.AddInfrastructure(builder.Configuration);

// ── MediatR: registra handlers de la capa Application ────────────────────────
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetProductsHandler).Assembly));

// ── Auth Use Case (no usa MediatR, es solo un caso de uso de login) ───────────
builder.Services.AddScoped<LoginUseCase>();

// ─────────────────────────────────────────────────────────────────────────────
var app = builder.Build();

// ── Seed inicial: crea la BD y agrega usuario de prueba ──────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();

    if (!db.Users.Any())
    {
        db.Users.Add(new MiApp.Domain.Entities.User
        {
            Name     = "Admin",
            Email    = "admin@test.com",
            Password = "123456"
        });
        db.SaveChanges();
    }

    if (!db.Categories.Any())
    {
        db.Categories.AddRange(
            new MiApp.Domain.Entities.Category { Name = "Electrónica" },
            new MiApp.Domain.Entities.Category { Name = "Ropa" },
            new MiApp.Domain.Entities.Category { Name = "Alimentos" }
        );
        db.SaveChanges();
    }
}

// ── Middleware pipeline ───────────────────────────────────────────────────────
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
