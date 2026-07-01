using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Shared.Infrastructure.Persistence.Postgres;

// Esta classe serve como uma "fábrica" que as ferramentas de design do EF Core (como Add-Migration e Update-Database)
// usam para criar uma instância do nosso DbContext fora do ambiente de execução normal da aplicação.
public class FluxoMidiaDbContextFactory : IDesignTimeDbContextFactory<FluxoMidiaDbContext>
{
    public FluxoMidiaDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FluxoMidiaDbContext>();

        // AQUI ESTÁ A MÁGICA:
        // Nós fornecemos uma connection string que funciona a partir da nossa MÁQUINA LOCAL (host),
        // usando 'localhost' em vez de 'postgres'.
        // Esta connection string é usada APENAS pelas ferramentas de linha de comando.
        // A aplicação, quando rodar dentro do Docker, continuará usando a do appsettings.json.
        var connectionString = "Host=localhost;Port=5432;Database=fluxomidia_dev;Username=fluxomidia;Password=localdevpassword";

        optionsBuilder.UseNpgsql(connectionString);

        return new FluxoMidiaDbContext(optionsBuilder.Options);
    }
}