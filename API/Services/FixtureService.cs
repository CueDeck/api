using AutoMapper;
using DTO;
using Entities;
using Microsoft.IdentityModel.Tokens;
using RegieMaster.Services.Interfaces;
using RegieMaster.Services.Mappers;
using Shared;
using System.Collections;
using UnitOfWork;
using System.Linq;

namespace RegieMaster.Services
{
    /// <summary>
    /// Provides CRUD operations and additional business logic for managing Fixture objects.
    /// </summary>
    public class FixtureService : IFixtureService
    {
        private readonly IRegieMasterUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the FixtureService class with the specified Unit of Work.
        /// </summary>
        /// <param name="unitOfWork">The Unit of Work used for data access operations.</param>
        public FixtureService(IRegieMasterUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // Implémentation de IGenericService<FixtureDto, FixtureDto>

        public async Task<PagingResult<FixtureDto>> GetAll(long id, int index = 0, int count = 10)
        {
            var entities = await _unitOfWork.Fixtures.GetAll(
                f => f.Users!.Any(u => u.Id == id) || !f.Users.Any(),
                index,
                count
            );

            return new PagingResult<FixtureDto>
            {
                TotalCount = entities.TotalCount,
                PageIndex = entities.PageIndex,
                CountPerPage = entities.CountPerPage,
                Items = _mapper.Map<IEnumerable<FixtureDto>>(entities.Items)
            };
        }

        public async Task<FixtureDto?> GetById(long id)
        {
            var entity = await _unitOfWork.Fixtures.GetById(id);
            if (entity == null) return null;

            var modes = await _unitOfWork.Fixtures.GetAllModes(id);
            entity.Modes = modes;

            return _mapper.Map<FixtureDto>(entity);
        }

        public async Task<FixtureDto?> Insert(long? id, FixtureDto input)
        {
            var entity = FixtureMapper.ToEntity(input);

            if (entity.Modes != null)
            {
                foreach (var mode in entity.Modes)
                {
                    mode.Fixture = entity;
                    if (mode.Channels != null)
                    {
                        foreach (var ch in mode.Channels)
                        {
                            ch.Mode = mode;
                        }
                    }
                }
            }

            if (id.HasValue)
            {
                var user = await _unitOfWork.Users.GetById(id.Value);
                if (user == null)
                {
                    return null;
                }

                entity.Users ??= new List<UserEntity>();
                user.Fixtures ??= new List<FixtureEntity>();

                entity.Users.Add(user);
                user.Fixtures.Add(entity);
            }

            await _unitOfWork.Fixtures.Insert(entity);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<FixtureDto>(entity);
        }

        public async Task<FixtureDto?> Update(long id, FixtureDto input)
        {
            var existing = await _unitOfWork.Fixtures.GetById(id);
            existing!.Modes = await _unitOfWork.Fixtures.GetAllModes(id);
            if (existing == null) return null;

            var incoming = FixtureMapper.ToEntity(input);

            existing.Name = incoming.Name;
            existing.Manufacturer = incoming.Manufacturer;
            existing.Reference = incoming.Reference;

            existing.Modes ??= new List<ModeEntity>();
            incoming.Modes ??= new List<ModeEntity>();

            var toRemoveModes = existing.Modes.Where(em => !incoming.Modes.Any(nm => nm.Id == em.Id)).ToList();
            foreach (var rm in toRemoveModes)
            {
                existing.Modes.Remove(rm);

                await _unitOfWork.Modes.Delete(rm.Id);
            }

            foreach (var nm in incoming.Modes)
            {
                var em = existing.Modes.SingleOrDefault(x => x.Id == nm.Id);
                if (em == null)
                {
                    nm.Fixture = existing;
                    nm.Channels ??= new List<ChannelEntity>();
                    int idx = 0;
                    foreach (var ch in nm.Channels)
                    {
                        ch.Mode = nm;
                        ch.NumChannel = idx++;
                    }
                    existing.Modes.Add(nm);
                }
                else
                {
                    em.Name = nm.Name;
                    em.Channels ??= new List<ChannelEntity>();
                    nm.Channels ??= new List<ChannelEntity>();

                    var toRemoveCh = em.Channels.Where(ec => !nm.Channels.Any(nc => nc.Id == ec.Id)).ToList();
                    foreach (var rc in toRemoveCh)
                    {
                        em.Channels.Remove(rc);
                        await _unitOfWork.Channels.Delete(rc.Id);
                    }

                    // Ajout / mise à jour des channels : si nc.Id == 0 => nouveau, sinon mise à jour
                    foreach (var nc in nm.Channels)
                    {
                        ChannelEntity? ec = null;
                        if (nc.Id != 0)
                        {
                            ec = em.Channels.FirstOrDefault(c => c.Id == nc.Id);
                        }
                        // Si ec == null et nc.Id == 0 => on considère comme nouveau
                        if (ec == null)
                        {
                            nc.Mode = em;
                            em.Channels.Add(nc);
                        }
                        else
                        {
                            ec.IsTechnical = nc.IsTechnical;
                            ec.Type = nc.Type;
                        }
                    }

                    // Réordonner en respectant l'ordre envoyé
                    var ordered = new List<ChannelEntity>();
                    foreach (var nc in nm.Channels)
                    {
                        ChannelEntity? match = null;
                        if (nc.Id != 0)
                        {
                            match = em.Channels.FirstOrDefault(c => c.Id == nc.Id)
                                    ?? em.Channels.FirstOrDefault(c => ReferenceEquals(c, nc));
                        } else
                        {
                            match = em.Channels.FirstOrDefault(c => ReferenceEquals(c, nc));
                        }


                        if (match != null)
                        {
                            ordered.Add(match);
                            match.IsTechnical = nc.IsTechnical;
                            match.Type = nc.Type;
                        }
                    }

                    for (int i = 0; i < ordered.Count; i++)
                    {
                        ordered[i].NumChannel = i;
                    }

                    em.Channels = ordered;
                }
            }

            await _unitOfWork.SaveChangesAsync();
            existing.Modes = await _unitOfWork.Fixtures.GetAllModes(id);
            return _mapper.Map<FixtureDto>(existing);
        }

        public async Task<bool> Delete(long id)
        {
            var result = await _unitOfWork.Fixtures.Delete(id);

            // Sauvegarder les changements via le UnitOfWork
            if (result)
            {
                await _unitOfWork.SaveChangesAsync();
            }

            return result;
        }

        // Méthodes supplémentaires de IFixtureService

        /// <summary>
        /// Gets the total number of fixtures in the system.
        /// </summary>
        /// <returns>The total fixture count.</returns>
        public async Task<int> GetCount()
        {
            return await _unitOfWork.Fixtures.GetCount();
        }

        /// <summary>
        /// Retrieves all modes registered for a specific fixture.
        /// </summary>
        /// <param name="fixtureId">The ID of the fixture.</param>
        /// <returns>A list of ModeDto objects for the fixture.</returns>
        public async Task<IEnumerable<ModeDto>> GetModesForFixture(long fixtureId)
        {
            var modes = await _unitOfWork.Fixtures.GetAllModes(fixtureId);
            return modes.Select(ModeMapper.ToDto).ToList();
        }

        /// <summary>
        /// Gets all fixtures used in a specific spectacle.
        /// </summary>
        /// <param name="spectacleId">The ID of the spectacle.</param>
        /// <returns>A list of FixtureDto objects used in the spectacle.</returns>
        public async Task<IEnumerable<FixtureDto>> GetFixturesBySpectacle(long spectacleId)
        {
            var spectacleFixtures = await _unitOfWork.Spectacles.GetFixturesBySpectacleIdAsync(spectacleId);
            if (spectacleFixtures == null || !spectacleFixtures.Any())
                return Enumerable.Empty<FixtureDto>();


            var result = new List<FixtureDto>(spectacleFixtures.Count());

            foreach (var sf in spectacleFixtures)
            {
                if (sf.Mode == null)
                {
                    sf.Mode = await _unitOfWork.Modes.GetByIdWithChannels(sf.IdMode);
                }

                var model = SpectacleFixtureMapper.ToModel(sf);
                var dto = SpectacleFixtureMapper.ToDto(model);
                result.Add(dto);
            }

            return result;
        }

        /// <summary>
        /// Gets all fixtures used in a specific scene.
        /// </summary>
        /// <param name="sceneId">The ID of the scene.</param>
        /// <returns>A list of FixtureDto objects used in the scene.</returns>
        public async Task<IEnumerable<FixtureDto>> GetFixturesByScene(long sceneId)
        {
            var result = await _unitOfWork.Scenes.GetByIdWithConfigurationsAsync(sceneId);
            var scene = result.Scene;

            if (scene == null || scene.SpectacleFixtures == null || !scene.SpectacleFixtures.Any())
                return Enumerable.Empty<FixtureDto>();

            var resultList = new List<FixtureDto>(scene.SpectacleFixtures.Count);

            foreach (var sf in scene.SpectacleFixtures)
            {
                if (sf.Mode == null)
                {
                    sf.Mode = await _unitOfWork.Modes.GetByIdWithChannels(sf.IdMode);
                }

                var model = SpectacleFixtureMapper.ToModel(sf);
                var dto = SpectacleFixtureMapper.ToDto(model);
                resultList.Add(dto);
            }

            return resultList;
        }

        /// <summary>
        /// Retrieves all fixtures that are not used in a specific spectacle or scene.
        /// </summary>
        /// <param name="spectacleId">spectacle ID to include fixtures.</param>
        /// <param name="sceneId">scene ID to exclude used fixtures.</param>
        /// <returns>A list of unused SpectacleFixtureDto objects.</returns>
        public async Task<IEnumerable<FixtureDto>> GetUnusedFixtures(long spectacleId, long sceneId)
        {
            var spectacleFixtures = await _unitOfWork.Spectacles.GetFixturesBySpectacleIdAsync(spectacleId);
            if (spectacleFixtures == null || !spectacleFixtures.Any())
                return Enumerable.Empty<FixtureDto>();

            var sceneFixturesDto = (await GetFixturesByScene(sceneId)).ToList();
            var sceneSfIds = sceneFixturesDto.Select(d => d.Id).ToHashSet();

            var result = new List<FixtureDto>(spectacleFixtures.Count());

            foreach (var sf in spectacleFixtures)
            {
                if (sceneSfIds.Contains(sf.Id)) continue;

                if (sf.Mode == null)
                {
                    sf.Mode = await _unitOfWork.Modes.GetByIdWithChannels(sf.IdMode);
                }

                var model = SpectacleFixtureMapper.ToModel(sf);
                var dto = SpectacleFixtureMapper.ToDto(model);
                result.Add(dto);
            }

            return result;
        }

        public async Task<IEnumerable<SceneDetailChannelDto>> GetConfig(long id)
        {
            var result = await _unitOfWork.Fixtures.GetByIdWithConfigurationsAsync(id);
            var spectacleFixture = result.Fixture;
            var configurations = result.Configurations;

            var channelById = (spectacleFixture.Channels ?? Enumerable.Empty<ChannelEntity>())
                .ToDictionary(ch => ch.Id, ch => ch);

            var channelsDto = (configurations ?? Enumerable.Empty<SpectacleFixtureConfigurationEntity>())
                .OrderBy(conf => channelById.TryGetValue(conf.IdChannel, out var ch0) ? (ch0.Mode?.Fixture?.Id ?? long.MaxValue) : long.MaxValue)
                .ThenBy(conf => channelById.TryGetValue(conf.IdChannel, out var ch1) ? ch1.NumChannel : int.MaxValue)
                .Select(conf =>
                {
                    channelById.TryGetValue(conf.IdChannel, out var ch);

                    return new SceneDetailChannelDto
                    {
                        Value = conf.Value,
                        ChannelId = conf.IdChannel,
                        ChannelType = ch != null ? ch.Type.ToString() : string.Empty,
                        NumChannel = ch?.NumChannel ?? 0,
                        Address = spectacleFixture.Address,
                        ModeName = ch?.Mode?.Name ?? string.Empty,
                        IsTechnical = ch?.IsTechnical ?? false,
                        FixtureName = ch?.Mode?.Fixture?.Name ?? string.Empty
                    };
                })
                .ToList();
            return channelsDto;
        }

        public async Task<bool> UpdateConfigs(long fixtureId, IEnumerable<ChannelUpdateConfigDto> configs)
        {
            List<(long, int)> tupleConfig = [];
            foreach (var conf in configs)
            {
                tupleConfig.Add((conf.ChannelId, conf.Value));
            }
            var result = await _unitOfWork.SpectacleFixtures.UpdateConfigs(
                fixtureId,
                tupleConfig);

            if (!result) return false;
            
            var saved = await _unitOfWork.SaveChangesAsync();
            
            return saved > 0;
        }

        public IEnumerable<string> GetChannelType()
        {
            var types = Enum.GetNames(typeof(ChannelType));
            
            return types;
        }

        public async Task<bool> UpdateAddress(long fixtureSpectacleId, int address)
        {
            var result = await _unitOfWork.SpectacleFixtures.UpdateAddress(fixtureSpectacleId, address);
            if (!result) return false;
            
            var saved = await _unitOfWork.SaveChangesAsync();
            
            return saved > 0;
        }
    }
}