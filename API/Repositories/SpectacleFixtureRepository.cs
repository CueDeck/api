using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;
using Shared;
using Shared.OrderingCriteria;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;

namespace Repositories
{
    public class SpectacleFixtureRepository
        : GenericRepository<SpectacleFixtureEntity>, ISpectacleFixtureRepository
    {
        private readonly RegieMasterDbContext _context;

        [ExcludeFromCodeCoverage]
        public SpectacleFixtureRepository(RegieMasterDbContext context)
            : base(context)
        {
            _context = context;
        }

        public Task<PagingResult<SpectacleFixtureEntity>> GetBySpectacle(
            long spectacleId,
            SpectacleFixtureOrderingCriteria criterium = SpectacleFixtureOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(sf => sf.IdSpectacle == spectacleId, index, count);
        }

        public Task<PagingResult<SpectacleFixtureEntity>> GetByMode(
            long modeId,
            SpectacleFixtureOrderingCriteria criterium = SpectacleFixtureOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(sf => sf.IdMode == modeId, index, count);
        }

        /// <summary>
        /// Prépare et ajoute une SpectacleFixture au contexte après validation de non-chevauchement.
        /// Ne persiste pas (SaveChanges doit être appelé par l'appelant).
        /// </summary>
        public async Task<SpectacleFixtureEntity> AddFixtureToSpectacleAsync(long spectacleId, long modeId, int address)
        {
            // Récupérer le nombre de channels du mode à ajouter (priorité aux données chargées)
            var modeWithChannels = await _context.ModesSet
                .Include(m => m.Channels)
                .FirstOrDefaultAsync(m => m.Id == modeId);

            int newChannelCount = modeWithChannels?.Channels?.Count ?? 0;
            if (newChannelCount <= 0)
            {
                // fallback : compter depuis la table Channels si le navigation property n'est pas présent
                newChannelCount = await _context.ChannelsSet.CountAsync(c => c.IdMode == modeId); 
            }
            if (newChannelCount <= 0) newChannelCount = 1; // conservateur : au moins 1 adresse

            var newStart = address;
            var newEnd = address + newChannelCount - 1;

            // Récupérer les SpectacleFixtures existantes en base pour ce spectacle
            var existingFromDb = await _context.SpectacleFixturesSet
                .Where(sf => sf.IdSpectacle == spectacleId)
                .Select(sf => new { sf.Id, sf.Address, sf.IdMode })
                .ToListAsync();

            // Récupérer les fixtures déjà trackées dans ce contexte (au cas où on appelle plusieurs fois avant SaveChanges)
            var trackedEntities = _context.ChangeTracker
                .Entries<SpectacleFixtureEntity>()
                .Where(e => e.State != EntityState.Detached && e.State != EntityState.Deleted)
                .Select(e => e.Entity)
                .Where(e => e.IdSpectacle == spectacleId)
                .ToList();

            // Fusionner tous les IdMode nécessaires pour récupérer les comptes de channels
            var modeIds = existingFromDb.Select(x => x.IdMode)
                .Concat(trackedEntities.Select(t => t.IdMode))
                .Distinct()
                .ToList();

            var countsDict = new Dictionary<long, int>();
            if (modeIds.Any())
            {
                var counts = await _context.ChannelsSet
                    .Where(c => modeIds.Contains(c.IdMode))
                    .GroupBy(c => c.IdMode)
                    .Select(g => new { IdMode = g.Key, Count = g.Count() })
                    .ToListAsync();

                countsDict = counts.ToDictionary(x => x.IdMode, x => (int)x.Count);
            }

            // Construire la liste effective d'existants (DB + trackés non-dupliqués)
            var existingRecords = new List<(long Id, int Address, long IdMode, int ChannelCount)>();

            // DB entries
            foreach (var ex in existingFromDb)
            {
                int existingCount = countsDict.TryGetValue(ex.IdMode, out var ccount) ? ccount : 1;
                if (existingCount <= 0) existingCount = 1;
                existingRecords.Add((ex.Id, ex.Address, ex.IdMode, existingCount));
            }

            // Tracked entries (éviter doublons si Id > 0 déjà présent dans DB)
            foreach (var t in trackedEntities)
            {
                if (t.Id > 0 && existingRecords.Any(er => er.Id == t.Id))
                    continue;

                int trackedCount = 0;
                if (t.Mode != null && t.Mode.Channels != null && t.Mode.Channels.Any())
                {
                    trackedCount = t.Mode.Channels.Count;
                }
                else
                {
                    trackedCount = countsDict.TryGetValue(t.IdMode, out var ccount) ? ccount : 1;
                }
                if (trackedCount <= 0) trackedCount = 1;

                existingRecords.Add((t.Id, t.Address, t.IdMode, trackedCount));
            }

            // Vérifier chevauchements
            foreach (var ex in existingRecords)
            {
                var exStart = ex.Address;
                var exEnd = exStart + ex.ChannelCount - 1;

                if (!(newEnd < exStart || exEnd < newStart))
                {
                    throw new ValidationException(
                        $"Plage d'adresses {newStart}-{newEnd} chevauche la plage existante {exStart}-{exEnd} du SpectacleFixture (Id={ex.Id}).");
                }
            }

            // Si tout est OK, ajouter la nouvelle entité au contexte (non persistée)
            var spectacleFixture = new SpectacleFixtureEntity
            {
                IdSpectacle = spectacleId,
                IdMode = modeId,
                Address = address
            };

            await _context.SpectacleFixturesSet.AddAsync(spectacleFixture);

            // Retourner l'entité ajoutée ; le service appellera SaveChangesAsync()
            return spectacleFixture;
        }

        public async Task RemoveFixtureFromSpectacleAsync(long fixtureId)
        {
            var spectacleFixture = await _context.SpectacleFixturesSet
                .FirstOrDefaultAsync(sf => sf.Id == fixtureId);

            if (spectacleFixture != null)
            {
                _context.SpectacleFixturesSet.Remove(spectacleFixture);
            }
        }

        public async Task<bool> UpdateConfigs(long fixtureId, IEnumerable<(long, int)> configs)
        {
            // Vérifie que la fixture existe
            var fixtureExists = await _context.SpectacleFixturesSet.AnyAsync(sf => sf.Id == fixtureId);
            if (!fixtureExists) return false;

            var channelIds = configs.Select(c => c.Item1).ToList();

            // Charger les configurations existantes en une seule requête
            var existingConfs = await _context.SpectacleFixtureConfigurationsSet
                .Where(c => c.IdSpectacleFixture == fixtureId && channelIds.Contains(c.IdChannel))
                .ToListAsync();

            foreach (var (channelId, value) in configs)
            {
                var conf = existingConfs.SingleOrDefault(c => c.IdChannel == channelId);
                if (conf != null)
                {
                    conf.Value = value;
                    // Forcer EF Core à considérer la propriété comme modifiée
                    _context.Entry(conf).Property(nameof(conf.Value)).IsModified = true;
                }
            }

            return true;
        }

        public async Task<bool> UpdateAddress(long fixtureSpectacleId, int address)
        {
            var fixture = await _context.SpectacleFixturesSet
                .FirstOrDefaultAsync(sf => sf.Id == fixtureSpectacleId);
            if (fixture == null) return false;
            fixture.Address = address;
            _context.Entry(fixture).Property(f => f.Address).IsModified = true;
            return true;
        }
    }
}
