using DTO;
using Shared;
using System.Collections.ObjectModel;


namespace StubbedDtoLib
{
    public class StubbedFixtureService : IGenericService<FixtureDto, FixtureDto>
    {
        private static ChannelDto CreateChannel(int id, int value, string type, bool isTechnical) =>
            new()
            {
                Id = id,
                Value = value,
                ChannelType = type,
                IsTechnical = isTechnical
            };

        private static ModeDto CreateMode(int id, string name, params ChannelDto[] channels) =>
            new()
            {
                Id = id,
                Name = name,
                Elements = new Collection<ElementDto>([.. channels.Cast<ElementDto>()])
            };


        private static FixtureDto CreateFixture(int id, string name, string manufacturer, string reference, int address, params ModeDto[] modes) =>
            new()
            {
                Id = id,
                Name = name,
                Manufacturer = manufacturer,
                Reference = reference,
                Address = address,
                Elements = new Collection<ElementDto>([.. modes.Cast<ElementDto>()])
            };

        private readonly List<FixtureDto> _fixtures = new()
{
    CreateFixture(
        1, "PAR LED RGB", "Stairville", "PAR-RGB-001", 1,
        CreateMode(101, "8 CH",
            CreateChannel(1001, 1, "Dimmer", true),
            CreateChannel(1002, 2, "Red", false),
            CreateChannel(1003, 3, "Green", false),
            CreateChannel(1004, 4, "Blue", false),
            CreateChannel(1005, 5, "Strobe", true),
            CreateChannel(1006, 6, "Macro", false),
            CreateChannel(1007, 7, "Speed", true),
            CreateChannel(1008, 8, "Reset", true)
        )
    ),
    CreateFixture(
        2, "Moving Head Spot", "Martin", "MH-SPOT-250", 20,
        CreateMode(102, "16 CH",
            CreateChannel(2001, 1, "Pan", true),
            CreateChannel(2002, 2, "Tilt", true),
            CreateChannel(2003, 3, "Pan Fine", true),
            CreateChannel(2004, 4, "Tilt Fine", true),
            CreateChannel(2005, 5, "Color", false),
            CreateChannel(2006, 6, "Gobo", false),
            CreateChannel(2007, 7, "Gobo Rotate", false),
            CreateChannel(2008, 8, "Prism", false),
            CreateChannel(2009, 9, "Focus", false),
            CreateChannel(2010, 10, "Zoom", false),
            CreateChannel(2011, 11, "Dimmer", true),
            CreateChannel(2012, 12, "Strobe", true),
            CreateChannel(2013, 13, "Macro", false),
            CreateChannel(2014, 14, "Speed", true),
            CreateChannel(2015, 15, "Control", true),
            CreateChannel(2016, 16, "Reset", true)
        )
    ),
    CreateFixture(
        3, "Blinder 2x650W", "Showtec", "BLINDER-02", 50,
        CreateMode(103, "2 CH",
            CreateChannel(3001, 1, "Lamp 1", false),
            CreateChannel(3002, 2, "Lamp 2", false)
        )
    ),
    CreateFixture(
        4, "Laser RGB", "Cameo", "LASER-RGB-500", 60,
        CreateMode(104, "10 CH",
            CreateChannel(4001, 1, "Dimmer", true),
            CreateChannel(4002, 2, "Red", false),
            CreateChannel(4003, 3, "Green", false),
            CreateChannel(4004, 4, "Blue", false),
            CreateChannel(4005, 5, "Pattern", false),
            CreateChannel(4006, 6, "Rotation", false),
            CreateChannel(4007, 7, "Zoom", false),
            CreateChannel(4008, 8, "Speed", true),
            CreateChannel(4009, 9, "Control", true),
            CreateChannel(4010, 10, "Reset", true)
        )
    )
};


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