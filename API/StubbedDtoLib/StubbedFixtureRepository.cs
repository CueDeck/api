using Entities;
using Repositories.Interfaces;
using Shared;
using System.Linq.Expressions;

namespace StubbedLib
{
    public class StubbedFixtureRepository : IFixtureRepository
    {
        private readonly List<FixtureEntity> _fixtures =
            [
                new FixtureEntity
                {
                    Id = 1,
                    Name = "PAR LED RGB",
                    Manufacturer = "Stairville",
                    Reference = "PAR-RGB-001",
                    Users = [],
                    Modes =
                    [
                        new ModeEntity
                        {
                            Id = 101,
                            Name = "8 CH",
                            IdFixture = 1,
                            Channels =
                            [
                                new ChannelEntity
                                {
                                    Id = 1011,
                                    Type = ChannelType.DIMMER,
                                    IsTechnical = true,
                                    NumChannel = 1,
                                    IdMode = 101,
                                    Scenes = []
                                },
                                new ChannelEntity
                                {
                                    Id = 1012,
                                    Type = ChannelType.RED,
                                    IsTechnical = false,
                                    NumChannel = 2,
                                    IdMode = 101,
                                    Scenes = []
                                },
                                new ChannelEntity
                                {
                                    Id = 1013,
                                    Type = ChannelType.GREEN,
                                    IsTechnical = false,
                                    NumChannel = 3,
                                    IdMode = 101,
                                    Scenes = []
                                },
                                new ChannelEntity
                                {
                                    Id = 1014,
                                    Type = ChannelType.BLUE,
                                    IsTechnical = false,
                                    NumChannel = 4,
                                    IdMode = 101,
                                    Scenes = []
                                }
                            ],
                            SpectacleFixtures = []
                        },
                        new ModeEntity
                        {
                            Id = 102,
                            Name = "8 CH",
                            IdFixture = 1,
                            Channels =
                            [
                                new ChannelEntity
                                {
                                    Id = 1021,
                                    Type = ChannelType.DIMMER,
                                    IsTechnical = true,
                                    NumChannel = 1,
                                    IdMode = 101,
                                    Scenes = []
                                },
                                new ChannelEntity
                                {
                                    Id = 1022,
                                    Type = ChannelType.RED,
                                    IsTechnical = false,
                                    NumChannel = 2,
                                    IdMode = 101,
                                    Scenes = []
                                },
                                new ChannelEntity
                                {
                                    Id = 1023,
                                    Type = ChannelType.GREEN,
                                    IsTechnical = false,
                                    NumChannel = 3,
                                    IdMode = 101,
                                    Scenes = []
                                },
                                new ChannelEntity
                                {
                                    Id = 1024,
                                    Type = ChannelType.BLUE,
                                    IsTechnical = false,
                                    NumChannel = 4,
                                    IdMode = 101,
                                    Scenes = []
                                }
                            ],
                            SpectacleFixtures = []
                        },
                    ]
                },

                new FixtureEntity
                {
                    Id = 2,
                    Name = "Moving Head Spot",
                    Manufacturer = "Martin",
                    Reference = "MH-SPOT-250",
                    Users = [],
                    Modes =
                    [
                        new ModeEntity
                        {
                            Id = 102,
                            Name = "16 CH",
                            IdFixture = 2,
                            Channels =
                            [
                                new ChannelEntity
                                {
                                    Id = 2001,
                                    Type = ChannelType.PAN,
                                    IsTechnical = true,
                                    NumChannel = 1,
                                    IdMode = 102,
                                    Scenes = []
                                },
                                new ChannelEntity
                                {
                                    Id = 2002,
                                    Type = ChannelType.TILT,
                                    IsTechnical = true,
                                    NumChannel = 2,
                                    IdMode = 102,
                                    Scenes = []
                                },
                                new ChannelEntity
                                {
                                    Id = 2003,
                                    Type = ChannelType.DIMMER,
                                    IsTechnical = true,
                                    NumChannel = 3,
                                    IdMode = 102,
                                    Scenes = []
                                }
                            ],
                            SpectacleFixtures = []
                        }
                    ]
                },

                new FixtureEntity
                {
                    Id = 3,
                    Name = "Blinder 2x650W",
                    Manufacturer = "Showtec",
                    Reference = "BLINDER-02",
                    Users = [new UserEntity { Id = 1 }],
                    Modes =
                    [
                        new ModeEntity
                        {
                            Id = 103,
                            Name = "2 CH",
                            IdFixture = 3,
                            Channels =
                            [
                                new ChannelEntity
                                {
                                    Id = 3001,
                                    Type = ChannelType.GENERIC,
                                    IsTechnical = false,
                                    NumChannel = 1,
                                    IdMode = 103,
                                    Scenes = []
                                },
                                new ChannelEntity
                                {
                                    Id = 3002,
                                    Type = ChannelType.GENERIC,
                                    IsTechnical = false,
                                    NumChannel = 2,
                                    IdMode = 103,
                                    Scenes = []
                                }
                            ],
                            SpectacleFixtures = []
                        }
                    ]
                },

                new FixtureEntity
                {
                    Id = 4,
                    Name = "Laser RGB",
                    Manufacturer = "Cameo",
                    Reference = "LASER-RGB-500",
                    Users = [ new UserEntity { Id = 1}],
                    Modes =
                    [
                        new ModeEntity
                        {
                            Id = 104,
                            Name = "10 CH",
                            IdFixture = 4,
                            Channels =
                            [
                                new ChannelEntity
                                {
                                    Id = 4001,
                                    Type = ChannelType.DIMMER,
                                    IsTechnical = true,
                                    NumChannel = 1,
                                    IdMode = 104,
                                    Scenes = []
                                },
                                new ChannelEntity
                                {
                                    Id = 4002,
                                    Type = ChannelType.RED,
                                    IsTechnical = false,
                                    NumChannel = 2,
                                    IdMode = 104,
                                    Scenes = []
                                },
                                new ChannelEntity
                                {
                                    Id = 4003,
                                    Type = ChannelType.GREEN,
                                    IsTechnical = false,
                                    NumChannel = 3,
                                    IdMode = 104,
                                    Scenes = []
                                },
                                new ChannelEntity
                                {
                                    Id = 4004,
                                    Type = ChannelType.BLUE,
                                    IsTechnical = false,
                                    NumChannel = 4,
                                    IdMode = 104,
                                    Scenes = []
                                }
                            ],
                            SpectacleFixtures = []
                        }
                    ]
                }
            ];

        private int _lastId = 4;

        public Task<PagingResult<FixtureEntity>> GetAll(Expression<Func<FixtureEntity, bool>> predicate, int index = 0, int count = 10)
        {
            return Find(predicate, index, count);
        }

        public Task<FixtureEntity?> GetById(long id)
        {
            return Task.FromResult(_fixtures.SingleOrDefault(f => f.Id == id));
        }

        public Task<PagingResult<FixtureEntity>> Find(Expression<Func<FixtureEntity, bool>> predicate, int index = 0, int count = 10)
        {
            var query = _fixtures.AsQueryable().Where(predicate);
            var items = query.Skip(index * count).Take(count);
            return Task.FromResult(new PagingResult<FixtureEntity>
            {
                TotalCount = query.Count(),
                PageIndex = index,
                CountPerPage = count,
                Items = items
            });
        }

        public Task<FixtureEntity?> Insert(FixtureEntity t)
        {
            t.Id = _fixtures.Max(f => f.Id) + 1;
            _fixtures.Add(t);
            return Task.FromResult(t);
        }

        public Task<FixtureEntity?> Update(long id, FixtureEntity t)
        {
            var existing = _fixtures.SingleOrDefault(f => f.Id == id);
            if (existing == null) return Task.FromResult<FixtureEntity?>(null);

            existing.Name = t.Name;
            existing.Manufacturer = t.Manufacturer;
            existing.Reference = t.Reference;
            existing.Modes = t.Modes;

            return Task.FromResult(existing);
        }

        public Task<bool> Delete(long id)
        {
            var entity = _fixtures.SingleOrDefault(f => f.Id == id);
            if (entity == null) return Task.FromResult(false);
            _fixtures.Remove(entity);
            return Task.FromResult(true);
        }

        /// <summary>
        /// Returns all modes registered for a specific fixture.
        /// </summary>
        public Task<List<ModeEntity>> GetAllModes(long fixtureId)
        {
            var fixture = _fixtures.SingleOrDefault(f => f.Id == fixtureId);
            if (fixture == null) return Task.FromResult(new List<ModeEntity>());
            return Task.FromResult(fixture.Modes?.ToList() ?? []);
        }

        /// <summary>
        /// Returns the total number of fixtures.
        /// </summary>
        public Task<int> GetCount()
        {
            return Task.FromResult(_fixtures.Count);
        }

        /// <summary>
        /// Returns all fixtures used in a specific spectacle.
        /// </summary>
        public Task<List<FixtureEntity>> GetFixturesBySpectacle(long spectacleId)
        {
            var fixtures = _fixtures
                .Where(f => f.Modes.Any(m => m.SpectacleFixtures.Any(sf => sf.IdSpectacle == spectacleId)))
                .ToList();
            return Task.FromResult(fixtures);
        }

        /// <summary>
        /// Returns all fixtures used in a specific scene.
        /// </summary>
        public Task<List<FixtureEntity>> GetFixturesByScene(long sceneId)
        {
            var fixtures = _fixtures
                .Where(f => f.Modes.Any(m => m.Channels.Any(c => c.Scenes.Any(s => s.Id == sceneId))))
                .ToList();
            return Task.FromResult(fixtures);
        }

        /// <summary>
        /// Returns all fixtures not used in a specific spectacle or scene.
        /// </summary>
        public Task<List<FixtureEntity>> GetUnusedFixtures(long? spectacleId = null, long? sceneId = null)
        {
            var fixtures = _fixtures.Where(f =>
                (spectacleId == null || f.Modes.All(m => m.SpectacleFixtures.All(sf => sf.IdSpectacle != spectacleId))) &&
                (sceneId == null || f.Modes.All(m => m.Channels.All(c => c.Scenes.All(s => s.Id != sceneId))))
            ).ToList();

            return Task.FromResult(fixtures);
        }

        public Task<IEnumerable<FixtureEntity>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<FixtureEntity?> GetByIdAsync(long id)
        {
            throw new NotImplementedException();
        }

        public Task<FixtureEntity> AddAsync(string name, string manufacturer, string reference)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(long id, string name, string manufacturer, string reference)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(long id)
        {
            throw new NotImplementedException();
        }

        public Task<(SpectacleFixtureEntity Fixture, List<SpectacleFixtureConfigurationEntity> Configurations)> GetByIdWithConfigurationsAsync(long id)
        {
            throw new NotImplementedException();
        }
    }
}