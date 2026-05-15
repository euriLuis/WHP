using InventarioApp.Application;
using InventarioApp.Infrastructure.Data;
using InventarioApp.Presentation.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace InventarioApp.Presentation;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        var databasePath = Path.Combine(AppContext.BaseDirectory, "inventario.db");

        services.AddDbContext<InventarioDbContext>(options => options.UseSqlite($"Data Source={databasePath}"));
        services.AddInventarioApplication();

        using var serviceProvider = services.BuildServiceProvider();
        using (var scope = serviceProvider.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<InventarioDbContext>();
            dbContext.Database.EnsureCreated();
        }

        System.Windows.Forms.Application.Run(new FormPrincipal(serviceProvider));
    }
}
