using ContextLib;
using Microsoft.EntityFrameworkCore;

namespace StubbedContextLib
{
    public class StubbedContext : RegieMasterContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //...
            optionsBuilder.UseSqlite($"Data Source=LeNomDe.MaBase.db");
            //...
        }

    }
}
