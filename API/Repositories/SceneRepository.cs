using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;
using Shared;
using Shared.OrderingCriteria;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;

namespace Repositories
{
    public class SceneRepository
        : GenericRepository<SceneEntity>, ISceneRepository
    {
        private readonly RegieMasterDbContext _context;

        [ExcludeFromCodeCoverage]
        public SceneRepository(RegieMasterDbContext context)
            : base(context)
        {
            _context = context;
        }

        public Task<PagingResult<SceneEntity>> GetAllScenes(
            Expression<Func<SceneEntity, bool>> predicate,
            SceneOrderingCriteria criterium = SceneOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return GetAll(predicate, index, count);
        }

        public Task<PagingResult<SceneEntity>> GetScenesBySpectacle(
            long spectacleId,
            SceneOrderingCriteria criterium = SceneOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(sc => sc.IdSpectacle == spectacleId, index, count);
        }

        public Task<PagingResult<SceneEntity>> GetScenesByName(
            string name,
            SceneOrderingCriteria criterium = SceneOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(sc => sc.Name.Contains(name), index, count);
        }

        public async Task<bool> AddFixture(long sceneId, long fixtureId, long modeId)
        {

            var scene = await _context.ScenesSet
                .Include(s => s.SpectacleFixtures)
                .FirstOrDefaultAsync(s => s.Id == sceneId);

            var spectacleFixture = await _context.SpectacleFixturesSet
                .FirstOrDefaultAsync(sf => sf.Id == fixtureId);

            if (spectacleFixture == null || scene == null 
                || scene.SpectacleFixtures.Contains(spectacleFixture)) return false;

            scene.SpectacleFixtures.Add(spectacleFixture);
            spectacleFixture.Scenes.Add(scene);

            var mode = await _context.ModesSet.Include(s => s.Channels).FirstOrDefaultAsync(c => c.Id == spectacleFixture.IdMode);

            foreach (var ch in mode!.Channels)
            {
                //var exists = await _context.Set<ConfigurationEntity>()
                //    .AnyAsync(c => c.IdScene == sceneId && c.IdChannel == ch.Id);

                //if (!exists)
                //{
                var config = new ConfigurationEntity
                {
                    IdScene = sceneId,
                    IdChannel = ch.Id,
                    IdSpectacleFixture = spectacleFixture.Id,
                    Value = 0 
                };
                _context.Set<ConfigurationEntity>().Add(config);
                //}
            }

            return true;
        }

        public async Task<bool> RemoveFixture(long sceneId, long fixtureId)
        {
            // Charger la scène avec ses SpectacleFixtures pour manipulation et pour être sûr que les entités sont trackées
            var scene = await _context.ScenesSet
                .Include(s => s.SpectacleFixtures)
                    .ThenInclude(sf => sf.Mode)
                .FirstOrDefaultAsync(s => s.Id == sceneId);

            if (scene == null) return false;

            var spectacleFixture = scene.SpectacleFixtures
                .FirstOrDefault(sf => sf.Id == fixtureId);

            if (spectacleFixture == null) return false;

            // Retirer la relation many-to-many entre la scène et la spectacleFixture
            scene.SpectacleFixtures.Remove(spectacleFixture);

            // Retirer la relation inverse si présente (garder le modèle cohérent)
            if (spectacleFixture.Scenes != null && spectacleFixture.Scenes.Contains(scene))
            {
                spectacleFixture.Scenes.Remove(scene);
            }

            // Supprimer toutes les configurations liées à cette scène ET à cette spectacleFixture
            var configsToRemove = await _context.Set<ConfigurationEntity>()
                .Where(c => c.IdScene == sceneId && c.IdSpectacleFixture == spectacleFixture.Id)
                .ToListAsync();

            if (configsToRemove.Any())
            {
                _context.Set<ConfigurationEntity>().RemoveRange(configsToRemove);
            }

            return true;
        }

        public async Task<bool> UpdateChannels(long sceneId, IEnumerable<(long, int)> configs)
        {
            foreach (var config in configs)
            {
                var conf =  _context.ConfigurationsSet.FirstOrDefault(c => c.IdScene == sceneId && c.IdChannel == config.Item1);
                if ( conf == null )
                {
                    return false;
                }
                conf.Value = config.Item2;
            }

            return true;
        }


        public async Task<IEnumerable<SceneEntity>> GetAllAsync()
        {
            return await _context.ScenesSet.ToListAsync();
        }

        public async Task<SceneEntity?> GetByIdAsync(long id)
        {
            return await _context.ScenesSet
                .Include(s => s.Spectacle)
                .Include(s => s.SequenceScenes)
                .Include(s => s.SpectacleFixtures)
                    .ThenInclude(sf => sf.Mode)
                        .ThenInclude(m => m.Fixture)
                // inclure aussi les channels des SpectacleFixtures pour pouvoir déterminer la correspondance exacte
                .Include(s => s.SpectacleFixtures)
                    .ThenInclude(sf => sf.Channels)
                .Include(s => s.Channels)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<(SceneEntity? Scene, List<ConfigurationEntity> Configurations, List<ChannelEntity> Channels)> GetByIdWithConfigurationsAsync(long id)
        {
            var scene = await _context.ScenesSet
                .Include(s => s.Spectacle)
                .Include(s => s.SequenceScenes)
                .Include(s => s.SpectacleFixtures)
                    .ThenInclude(sf => sf.Mode)
                        .ThenInclude(m => m.Fixture)
                // inclure aussi les channels des SpectacleFixtures
                .Include(s => s.SpectacleFixtures)
                    .ThenInclude(sf => sf.Channels)
                .Include(s => s.Channels)
                .FirstOrDefaultAsync(s => s.Id == id);

            var configurations = await _context.Set<ConfigurationEntity>()
                .Where(c => c.IdScene == id)
                .ToListAsync();

            var channelIds = configurations.Select(c => c.IdChannel).Distinct().ToList();
            var channels = new List<ChannelEntity>();
            if (channelIds.Any())
            {
                channels = await _context.ChannelsSet
                    .Where(ch => channelIds.Contains(ch.Id))
                    .Include(ch => ch.Mode)
                        .ThenInclude(m => m.Fixture)
                    .ToListAsync();
            }

            return (scene, configurations, channels);
        }

        public async Task<SceneEntity> AddAsync(long spectacleId, string name, int time, int fadeIn, int fadeOut, int intensity, DateTime date)
        {
            var scene = new SceneEntity
            {
                IdSpectacle = spectacleId,
                Name = name,
                Time = time,
                FadeIn = fadeIn,
                FadeOut = fadeOut,
                Intensity = intensity,
                Date = date
            };

            await _context.ScenesSet.AddAsync(scene);
            return scene;
        }

        public async Task UpdateAsync(long id, string name, int time, int fadeIn, int fadeOut, int intensity, DateTime date)
        {
            var scene = await _context.ScenesSet.FindAsync(id);
            if (scene != null)
            {
                scene.Name = name;
                scene.Time = time;
                scene.FadeIn = fadeIn;
                scene.FadeOut = fadeOut;
                scene.Intensity = intensity;
                scene.Date = date;
            }
        }

        public async Task DeleteAsync(long id)
        {
            var scene = await _context.ScenesSet.FindAsync(id);
            if (scene != null)
            {
                _context.ScenesSet.Remove(scene);
            }            
        }

        public Task<int> GetCountBySpectacle(long spectacleId)
        {
            return _context.ScenesSet.CountAsync(s => s.IdSpectacle == spectacleId);
        }

        public async Task<PagingResult<(long IdSequenceScene, SceneEntity Scene)>> GetScenesBySequence(
            long sequenceId,
            int index = 0,
            int count = 10)
        {
            var query = _context.SequenceScenesSet
                .Where(ss => ss.IdSequence == sequenceId)
                .Include(ss => ss.Scene)
                .AsQueryable();

            var total = await query.CountAsync();

            var page = await query
                .OrderBy(ss => ss.Classify)
                .Skip(index * count)
                .Take(count)
                .ToListAsync();

            var tuples = page.Select(ss => (IdSequenceScene: ss.Id, Scene: ss.Scene!)).ToList();

            return new PagingResult<(long IdSequenceScene, SceneEntity Scene)>(tuples, total, index, count);
        }

        public new async Task<SceneEntity?> Update(long id, SceneEntity t)
        {
            var existing = await _context.ScenesSet.FindAsync(id);
            if (existing == null) return null;

            var entityType = _context.Model.FindEntityType(typeof(SceneEntity));
            if (entityType == null) return null;

            // propriétés scalaires mappées par EF Core (exclut navigations)
            var mappedPropertyNames = entityType.GetProperties().Select(p => p.Name).ToHashSet();

            // récupérer la clé primaire pour l'exclure
            var keyNames = entityType!.FindPrimaryKey()!.Properties.Select(p => p.Name).ToHashSet();

            var props = typeof(SceneEntity).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(pi => pi.CanRead && pi.CanWrite && !keyNames.Contains(pi.Name) && mappedPropertyNames.Contains(pi.Name));

            var entry = _context.Entry(existing);
            foreach (var pi in props)
            {
                var val = pi.GetValue(t);
                var propEntry = entry.Property(pi.Name);
                if (propEntry.Metadata.IsKey()) continue;
                propEntry.CurrentValue = val;
                propEntry.IsModified = true;
            }

            return existing;
        }
    }
}
