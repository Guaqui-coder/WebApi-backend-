using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MiApp.Infrastructure.Data;

// Necesario para que "dotnet ef migrations add" pueda encontrar el DbContext
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite("Data Source=miapp.db")
            .Options;

        return new ApplicationDbContext(options);
    }
}
