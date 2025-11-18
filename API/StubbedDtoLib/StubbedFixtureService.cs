using DTO;
using Shared;


namespace StubbedDtoLib
{
    public class StubbedFixtureService : IService<FixtureDTO>
    {
        private List<FixtureDTO> _fixtures;

        public StubbedFixtureService()
        {

            _fixtures =
            [
                new (1, "Fixture One", "Manufacturer A", "Ref001", 15, [
                    new ChannelDTO(1, 0, 1, false, ChannelTypeDTO.BLUE),
                    new ChannelDTO(2, 50, 2, false, ChannelTypeDTO.RED)
                    ]),
                new (2, "Fixture Two", "Manufacturer B", "Ref002", 200, []),
                new (3, "Fixture Three", "Manufacturer C", "Ref003", 256, [
                    new ChannelDTO(1, 255, 1, false, ChannelTypeDTO.GREEN),
                    ])
            ];

        }


        /// <summary>
        /// Orders the fixtures based on the given criteria.
        /// </summary>
        /// <param name="fixtures"></param>
        /// <param name="criteria"></param>
        /// <returns> The ordered list of FixtureDTO objects.
        /// </returns>
        private IEnumerable<FixtureDTO> CriteriaToOrderBy(IEnumerable<FixtureDTO> fixtures, string criteria)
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
        /// Fetches a paginated list of FixtureDTO objects based on the provided index, count, and criteria.
        /// </summary>
        /// <param name="index"> The page index (0-based). </param>
        /// <param name="count"> The number of items per page. </param>
        /// <param name="criteria"> The criteria for ordering the fixtures. </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains an enumerable of FixtureDTO objects.
        /// </returns>
        public Task<IEnumerable<FixtureDTO>> GetAsync(int index, int count, string criteria)
        {
            var orderingItem = CriteriaToOrderBy(_fixtures, criteria);
            var paginateResult = new PagingResult<FixtureDTO> 
            { 
                TotalCount = _fixtures.Count(),
                CountPerPage = count,
                PageIndex = index,
                Items = orderingItem.Skip(index * count).Take(count).ToList()
            };
            return Task.FromResult(paginateResult.Items);
        }

        private int _lastId = 3;

        /// <summary>
        /// Inserts a new FixtureDTO object into the collection.
        /// </summary>
        /// <param name="fixture"> The FixtureDTO object to insert. </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains the inserted FixtureDTO object, or null if the insertion failed. </returns>
        public Task<FixtureDTO?> Insert(FixtureDTO fixture)
        {
            if (fixture.Id != 0) return Task.FromResult<FixtureDTO?>(null);
            fixture.Id = ++_lastId;
            _fixtures.Add(fixture);
            return Task.FromResult<FixtureDTO?>(fixture);
        }

        /// <summary>
        /// Updates an existing FixtureDTO object in the collection.
        /// </summary>
        /// <param name="id"> The ID of the FixtureDTO object to update. </param>
        /// <param name="fixture"> The FixtureDTO object with updated values. </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains the updated FixtureDTO object, or null if the update failed.
        /// </returns>
        public Task<FixtureDTO?> Update(int id, FixtureDTO fixture)
        {
            var fixtureToUpdate = _fixtures.SingleOrDefault(f => f.Id == id);
            if (fixtureToUpdate == null) return Task.FromResult<FixtureDTO?>(null);
            fixtureToUpdate.Name = fixture.Name;
            fixtureToUpdate.Manufacturer = fixture.Manufacturer;
            fixtureToUpdate.Reference = fixture.Reference;
            fixtureToUpdate.StartingAddress = fixture.StartingAddress;
            fixtureToUpdate.Channels = fixture.Channels;
            return Task.FromResult<FixtureDTO?>(fixtureToUpdate);
        }

        /// <summary>
        /// Deletes a FixtureDTO object from the collection by its ID.
        /// </summary>
        /// <param name="id"> The ID of the FixtureDTO object to delete. </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains true if the deletion was successful; otherwise, false. </returns>
        public Task<bool> Delete(int id)
        {
            var fixtureToDelete = _fixtures.SingleOrDefault(f => f.Id == id);
            return Task.FromResult(fixtureToDelete != null && _fixtures.Remove(fixtureToDelete));
        }
    }
}



