using DTO;
using Shared;
using System.Collections.ObjectModel;


namespace StubbedDtoLib
{
    public class StubbedFixtureService : IGenericService<FixtureDto, FixtureDto>
    {
        private readonly List<FixtureDto> _fixtures =
        [
            new FixtureDto
            {
                Id = 1,
                Name = "PAR LED RGB",
                Manufacturer = "Stairville",
                Reference = "PAR-RGB-001",
                Address = 1,
                Elements =
                [
                    new ModeDto
                    {
                        Id = 101,
                        Name = "8 CH",
                        Elements =
                        [
                            new ChannelDto { Id = 1001, Value = 1, ChannelType = "Dimmer", IsTechnical = true },
                            new ChannelDto { Id = 1002, Value = 2, ChannelType = "Red", IsTechnical = false },
                            new ChannelDto { Id = 1003, Value = 3, ChannelType = "Green", IsTechnical = false },
                            new ChannelDto { Id = 1004, Value = 4, ChannelType = "Blue", IsTechnical = false },
                            new ChannelDto { Id = 1005, Value = 5, ChannelType = "Strobe", IsTechnical = true },
                            new ChannelDto { Id = 1006, Value = 6, ChannelType = "Macro", IsTechnical = false },
                            new ChannelDto { Id = 1007, Value = 7, ChannelType = "Speed", IsTechnical = true },
                            new ChannelDto { Id = 1008, Value = 8, ChannelType = "Reset", IsTechnical = true }
                        ]
                    }
                ]
            },
            new FixtureDto
            {
                Id = 2,
                Name = "Moving Head Spot",
                Manufacturer = "Martin",
                Reference = "MH-SPOT-250",
                Address = 20,
                Elements =
                [
                    new ModeDto
                    {
                        Id = 102,
                        Name = "16 CH",
                        Elements =
                        [
                            new ChannelDto { Id = 2001, Value = 1, ChannelType = "Pan", IsTechnical = true },
                            new ChannelDto { Id = 2002, Value = 2, ChannelType = "Tilt", IsTechnical = true },
                            new ChannelDto { Id = 2003, Value = 3, ChannelType = "Pan Fine", IsTechnical = true },
                            new ChannelDto { Id = 2004, Value = 4, ChannelType = "Tilt Fine", IsTechnical = true },
                            new ChannelDto { Id = 2005, Value = 5, ChannelType = "Color", IsTechnical = false },
                            new ChannelDto { Id = 2006, Value = 6, ChannelType = "Gobo", IsTechnical = false },
                            new ChannelDto { Id = 2007, Value = 7, ChannelType = "Gobo Rotate", IsTechnical = false },
                            new ChannelDto { Id = 2008, Value = 8, ChannelType = "Prism", IsTechnical = false },
                            new ChannelDto { Id = 2009, Value = 9, ChannelType = "Focus", IsTechnical = false },
                            new ChannelDto { Id = 2010, Value = 10, ChannelType = "Zoom", IsTechnical = false },
                            new ChannelDto { Id = 2011, Value = 11, ChannelType = "Dimmer", IsTechnical = true },
                            new ChannelDto { Id = 2012, Value = 12, ChannelType = "Strobe", IsTechnical = true },
                            new ChannelDto { Id = 2013, Value = 13, ChannelType = "Macro", IsTechnical = false },
                            new ChannelDto { Id = 2014, Value = 14, ChannelType = "Speed", IsTechnical = true },
                            new ChannelDto { Id = 2015, Value = 15, ChannelType = "Control", IsTechnical = true },
                            new ChannelDto { Id = 2016, Value = 16, ChannelType = "Reset", IsTechnical = true }
                        ]
                    }
                ]
            },

            new FixtureDto
            {
                Id = 3,
                Name = "Blinder 2x650W",
                Manufacturer = "Showtec",
                Reference = "BLINDER-02",
                Address = 50,
                Elements =
                [
                    new ModeDto
                    {
                        Id = 103,
                        Name = "2 CH",
                        Elements =
                        [
                            new ChannelDto { Id = 3001, Value = 1, ChannelType = "Lamp 1", IsTechnical = false },
                            new ChannelDto { Id = 3002, Value = 2, ChannelType = "Lamp 2", IsTechnical = false }
                        ]
                    }
                ]
            },

            new FixtureDto
            {
                Id = 4,
                Name = "Laser RGB",
                Manufacturer = "Cameo",
                Reference = "LASER-RGB-500",
                Address = 60,
                Elements =
                [
                    new ModeDto
                    {
                        Id = 104,
                        Name = "10 CH",
                        Elements =
                        [
                            new ChannelDto { Id = 4001, Value = 1, ChannelType = "Dimmer", IsTechnical = true },
                            new ChannelDto { Id = 4002, Value = 2, ChannelType = "Red", IsTechnical = false },
                            new ChannelDto { Id = 4003, Value = 3, ChannelType = "Green", IsTechnical = false },
                            new ChannelDto { Id = 4004, Value = 4, ChannelType = "Blue", IsTechnical = false },
                            new ChannelDto { Id = 4005, Value = 5, ChannelType = "Pattern", IsTechnical = false },
                            new ChannelDto { Id = 4006, Value = 6, ChannelType = "Rotation", IsTechnical = false },
                            new ChannelDto { Id = 4007, Value = 7, ChannelType = "Zoom", IsTechnical = false },
                            new ChannelDto { Id = 4008, Value = 8, ChannelType = "Speed", IsTechnical = true },
                            new ChannelDto { Id = 4009, Value = 9, ChannelType = "Control", IsTechnical = true },
                            new ChannelDto { Id = 4010, Value = 10, ChannelType = "Reset", IsTechnical = true }
                        ]
                    }
                ]
            }
        ];

        private int _lastId = 4;


        /// <summary>
        /// Orders the fixtures based on the given criteria.
        /// </summary>
        /// <param name="fixtures"></param>
        /// <param name="criteria"></param>
        /// <returns> The ordered list of FixtureDto objects.
        /// </returns>
        private IEnumerable<FixtureDto> CriteriaToOrderBy(IEnumerable<FixtureDto> fixtures, string criteria)
        {
            switch (criteria)
            {
                case "ById":
                    return fixtures.OrderBy(item => item.Id);
                case "ByName":
                    return fixtures.OrderBy(item => item.Name);
                default:
                    return fixtures.OrderBy(item => item.Id);
            }
        }

        /*
        public Task<PagingResult<FixtureDto>> GetAll(int index, int count)
        {
            var orderingItem = CriteriaToOrderBy(_fixtures, "ById");
            var paginateResult = new PagingResult<FixtureDto>
            {
                TotalCount = _fixtures.Count(),
                CountPerPage = count,
                PageIndex = index,
                Items = orderingItem.Skip(index * count).Take(count).ToList()
            };
            return Task.FromResult(paginateResult);
        }

        private int _lastId = 3;

        
        public Task<FixtureDto?> Insert(FixtureDto fixture)
        {
            if (fixture.Id != 0) return Task.FromResult<FixtureDto?>(null);

            fixture.Id = ++_lastId;

            int lastElementId = _fixtures.SelectMany(f => f.Elements).SelectMany(e => (e as ContenerDto)?.Elements ?? new Collection<ElementDto>()).Max(e => (int?)e.Id) ?? 1000;

            foreach (var mode in fixture.Elements.OfType<ContenerDto>())
            {
                mode.Id = ++lastElementId;
                foreach (var channel in mode.Elements)
                {
                    channel.Id = ++lastElementId;
                }
            }

            _fixtures.Add(fixture);
            return Task.FromResult<FixtureDto?>(fixture);
        }

        
        public Task<FixtureDto?> Update(object id, FixtureDto fixture)
        {
            if (id is not int intId) return Task.FromResult<FixtureDto?>(null);

            var existing = _fixtures.SingleOrDefault(f => f.Id == intId);
            if (existing == null) return Task.FromResult<FixtureDto?>(null);

            existing.Name = fixture.Name;
            existing.Manufacturer = fixture.Manufacturer;
            existing.Reference = fixture.Reference;
            existing.Address = fixture.Address;

            if (fixture.Elements != null && fixture.Elements.Any())
            {
                existing.Elements = fixture.Elements;
            }

            return Task.FromResult<FixtureDto?>(existing);
        }

        
        public Task<bool> Delete(object id)
        {
            if (id.GetType() == typeof(int))
            {
                var fixtureToDelete = _fixtures.SingleOrDefault(f => f.Id == (int)id);
                return Task.FromResult(fixtureToDelete != null && _fixtures.Remove(fixtureToDelete));
            }
            return Task.FromResult(false);
        }

        public Task<FixtureDto?> GetById(object id)
        {
            if (id.GetType() == typeof(int))
            {
                foreach (FixtureDto fixture in _fixtures)
                {
                    if (fixture.Id == (int)id)
                    {
                        return Task.FromResult<FixtureDto?>(fixture);
                    }
                }
            }
            return Task.FromResult<FixtureDto?>(null);
        }
        */

        /// <summary>
        /// Fetches a paginated list of FixtureDto objects based on the provided index, count, and criteria.
        /// </summary>
        /// <param name="index"> The page index (0-based). </param>
        /// <param name="count"> The number of items per page. </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains an enumerable of FixtureDto objects.
        /// </returns>
        public Task<PagingResult<FixtureDto>> GetAll(int index = 0, int count = 10)
        {
            var items = _fixtures.Skip(index * count).Take(count).ToList();
            var result = new PagingResult<FixtureDto>(items, _fixtures.Count, index, count);
            return Task.FromResult(result);
        }

        public Task<FixtureDto?> GetById(int id)
        {
            var fixture = _fixtures.SingleOrDefault(f => f.Id == id);
            return Task.FromResult(fixture);
        }

        /// <summary>
        /// Inserts a new FixtureDto object into the collection.
        /// </summary>
        /// <param name="fixture"> The FixtureDto object to insert. </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains the inserted FixtureDto object, or null if the insertion failed. </returns>
        public Task<FixtureDto?> Insert(FixtureDto input)
        {
            input.Id = ++_lastId;
            _fixtures.Add(input);
            return Task.FromResult(input);
        }

        /// <summary>
        /// Updates an existing FixtureDto object in the collection.
        /// </summary>
        /// <param name="id"> The ID of the FixtureDto object to update. </param>
        /// <param name="fixture"> The FixtureDto object with updated values. </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains the updated FixtureDto object, or null if the update failed.
        /// </returns>
        public Task<FixtureDto?> Update(int id, FixtureDto input)
        {
            var existing = _fixtures.SingleOrDefault(f => f.Id == id);
            if (existing == null) return Task.FromResult<FixtureDto?>(null);

            existing.Name = input.Name;
            existing.Manufacturer = input.Manufacturer;
            existing.Reference = input.Reference;
            existing.Address = input.Address;
            existing.Elements = input.Elements;

            return Task.FromResult(existing);
        }

        /// <summary>
        /// Deletes a FixtureDto object from the collection by its ID.
        /// </summary>
        /// <param name="id"> The ID of the FixtureDto object to delete. </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains true if the deletion was successful; otherwise, false. </returns>
        public Task<bool> Delete(int id)
        {
            var existing = _fixtures.SingleOrDefault(f => f.Id == id);
            if (existing == null) return Task.FromResult(false);
            _fixtures.Remove(existing);
            return Task.FromResult(true);
        }
    }
}