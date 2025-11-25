using DTO;
using Shared;


namespace StubbedDtoLib
{
    public class StubbedFixtureService : IGenericRespository<FixtureDTO>
    {
        private List<FixtureDTO> _fixtures;

        public StubbedFixtureService()
        {

            _fixtures = 
            [
               new FixtureDTO
               {
                    Id = 1,
                    Name = "Fixture One",
                    Manufacturer = "Manufacturer A",
                    Reference = "Ref001",
                    StartingAddress = 15,
                    Channels = [
                    new ChannelDTO(1, 0, 1, false, ChannelTypeDTO.BLUE),
                    new ChannelDTO(2, 50, 2, false, ChannelTypeDTO.RED)
                    ]
               },
               new FixtureDTO
               {
                   Id = 2,
                   Name = "Fixture Two",
                   Manufacturer = "Manufacturer B",
                   Reference = "Ref002",
                   StartingAddress = 200,
                   Channels = []
               },
               new FixtureDTO
               {
                   Id = 3,
                   Name = "Fixture Three",
                   Manufacturer = "Manufacturer C",
                   Reference = "Ref003",
                   StartingAddress = 256,
                   Channels = [
                   new ChannelDTO(1, 255, 1, false, ChannelTypeDTO.GREEN),
                   ]
               }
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
        /// <returns> A task that represents the asynchronous operation. The task result contains an enumerable of FixtureDTO objects.
        /// </returns>
        public Task<PagingResult<FixtureDTO>> GetAll(int index, int count)
        {
            var orderingItem = CriteriaToOrderBy(_fixtures, "ById");
            var paginateResult = new PagingResult<FixtureDTO> 
            { 
                TotalCount = _fixtures.Count(),
                CountPerPage = count,
                PageIndex = index,
                Items = orderingItem.Skip(index * count).Take(count).ToList()
            };
            return Task.FromResult(paginateResult);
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
        public Task<FixtureDTO?> Update(object id, FixtureDTO fixture)
        {
            if(id.GetType() == typeof(int))
            {
                var fixtureToUpdate = _fixtures.SingleOrDefault(f => f.Id == (int)id);
                if (fixtureToUpdate == null) return Task.FromResult<FixtureDTO?>(null);
                fixtureToUpdate.Name = fixture.Name;
                fixtureToUpdate.Manufacturer = fixture.Manufacturer;
                fixtureToUpdate.Reference = fixture.Reference;
                fixtureToUpdate.StartingAddress = fixture.StartingAddress;
                fixtureToUpdate.Channels = fixture.Channels;
                return Task.FromResult<FixtureDTO?>(fixtureToUpdate);
            } 
            return Task.FromResult<FixtureDTO?>(null);
        }

        /// <summary>
        /// Deletes a FixtureDTO object from the collection by its ID.
        /// </summary>
        /// <param name="id"> The ID of the FixtureDTO object to delete. </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains true if the deletion was successful; otherwise, false. </returns>
        public Task<bool> Delete(object id)
        {
            if(id.GetType() == typeof(int))
            {
                var fixtureToDelete = _fixtures.SingleOrDefault(f => f.Id == (int)id);
                return Task.FromResult(fixtureToDelete != null && _fixtures.Remove(fixtureToDelete));
            }
            return Task.FromResult(false);
        }

        public Task<FixtureDTO?> GetById(object id)
        {
            if( id.GetType() == typeof(int))
            {
                foreach(FixtureDTO fixture in _fixtures)
                {
                    if( fixture.Id == (int)id)
                    {
                        return Task.FromResult<FixtureDTO?>(fixture);
                    }
                }
            }
            return Task.FromResult<FixtureDTO?>(null);
        }
    }
}



