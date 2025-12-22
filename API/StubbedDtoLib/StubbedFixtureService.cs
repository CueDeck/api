using DTO;
using Shared;


namespace StubbedDtoLib
{
    public class StubbedFixtureService : IGenericRespository<FixtureDto>
    {
        private List<FixtureDto> _fixtures;

        public StubbedFixtureService()
        {

            _fixtures =
            [
               new FixtureDto
               {
                    Id = 1,
                    Name = "Fixture One",
                    Manufacturer = "Manufacturer A",
                    Reference = "Ref001"                    
               },
               new FixtureDto
               {
                   Id = 2,
                   Name = "Fixture Two",
                   Manufacturer = "Manufacturer B",
                   Reference = "Ref002"
               },
               new FixtureDto
               {
                   Id = 3,
                   Name = "Fixture Three",
                   Manufacturer = "Manufacturer C",
                   Reference = "Ref003",
               }
            ];
        }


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

        /// <summary>
        /// Inserts a new FixtureDto object into the collection.
        /// </summary>
        /// <param name="fixture"> The FixtureDto object to insert. </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains the inserted FixtureDto object, or null if the insertion failed. </returns>
        public Task<FixtureDto?> Insert(FixtureDto fixture)
        {
            if (fixture.Id != 0) return Task.FromResult<FixtureDto?>(null);
            fixture.Id = ++_lastId;
            _fixtures.Add(fixture);
            return Task.FromResult<FixtureDto?>(fixture);
        }

        /// <summary>
        /// Updates an existing FixtureDto object in the collection.
        /// </summary>
        /// <param name="id"> The ID of the FixtureDto object to update. </param>
        /// <param name="fixture"> The FixtureDto object with updated values. </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains the updated FixtureDto object, or null if the update failed.
        /// </returns>
        public Task<FixtureDto?> Update(object id, FixtureDto fixture)
        {
            if (id.GetType() == typeof(int))
            {
                var fixtureToUpdate = _fixtures.SingleOrDefault(f => f.Id == (int)id);
                if (fixtureToUpdate == null) return Task.FromResult<FixtureDto?>(null);
                fixtureToUpdate.Name = fixture.Name;
                fixtureToUpdate.Manufacturer = fixture.Manufacturer;
                fixtureToUpdate.Reference = fixture.Reference;
                return Task.FromResult<FixtureDto?>(fixtureToUpdate);
            }
            return Task.FromResult<FixtureDto?>(null);
        }

        /// <summary>
        /// Deletes a FixtureDto object from the collection by its ID.
        /// </summary>
        /// <param name="id"> The ID of the FixtureDto object to delete. </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains true if the deletion was successful; otherwise, false. </returns>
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

        public Task<FixtureDto?> GetById(params object[] id)
        {
            throw new NotImplementedException();
        }
    }
}