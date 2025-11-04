using Microsoft.EntityFrameworkCore;
using Entities;
using Microsoft.Data.Sqlite;

namespace ContextLib
{
    public class RegieMasterContext : DbContext
    {
        public DbSet<SequenceEntity> SequencesSet { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=lol.db");

            //var connection = new SqliteConnection("DataSource=:memory:");
            //connection.Open();
            //optionsBuilder.UseSqlite(connection);
        }

    }
}
