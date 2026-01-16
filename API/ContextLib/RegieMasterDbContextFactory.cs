using ContextLib;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ContextLib
{
    public class RegieMasterDbContextFactory : IDesignTimeDbContextFactory<RegieMasterDbContext>
    {
        public RegieMasterDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<RegieMasterDbContext>();

            // On force l'utilisation de Npgsql pour générer du code PostgreSQL
            // La chaîne de connexion ici n'a pas besoin d'être réelle pour générer la migration
            optionsBuilder.UseNpgsql("Host=localhost;Database=dummy;Username=postgres;Password=password");

            return new RegieMasterDbContext(optionsBuilder.Options);
        }
    }
}