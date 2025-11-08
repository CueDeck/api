using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace StubbedContextLib
{
    public class StubbedContext : RegieMasterContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlite($"Data Source=LeNomDe.MaBase.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SequenceEntity>().HasData(
                new SequenceEntity
                {
                    Id = 1,
                    Name = "sequence1",
                    DateCreation = DateTime.Now,
                    DateLastModif = DateTime.Now
                },
                new SequenceEntity
                {
                    Id = 2,
                    Name = "sequence2",
                    DateCreation = DateTime.Now,
                    DateLastModif = DateTime.Now
                }
            );
        }

        public void GetAllSequences()
        {
            try
            {
                foreach (var sequence in this.SequencesSet)
                {
                    Console.WriteLine($"{sequence.ToString()}");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Erreur lors de la récupération des champions: {e.Message}");
            }
        }

        public void AddSequence(SequenceEntity sequence)
        {
            try
            {
                this.SequencesSet.Add(sequence);
                this.SaveChanges();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Erreur lors de l'ajout de la séquence: {e.Message}");
            }
        }

        public void UpdateSequence(SequenceEntity sequence)
        {
            try
            {
                var existing = this.SequencesSet.Find(sequence.Id);
                if (existing != null)
                {
                    existing.Name = sequence.Name;
                    existing.DateCreation = sequence.DateCreation;
                    existing.DateLastModif = sequence.DateLastModif;
                    this.SaveChanges();
                }
                else
                {
                    Console.WriteLine("Séquence non trouvée.");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Erreur lors de la mise à jour de la séquence: {e.Message}");
            }
        }

        public void DeleteSequence(int id)
        {
            try
            {
                var s = this.SequencesSet.Find(id);
                this.SequencesSet.Remove(s);
                this.SaveChanges();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Erreur lors de la suppression de la séquence: {e.Message}");
            }
        }

    }
}
