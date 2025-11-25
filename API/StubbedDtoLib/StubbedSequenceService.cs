using DTO;
using Shared;
using System.Xml.Linq;

namespace StubbedDtoLib
{
    public class StubbedSequenceService : IGenericRespository<SequenceDTO>
    {
        private List<SequenceDTO> _sequences;
        public StubbedSequenceService()
        {
            _sequences =
            [
                new SequenceDTO { Id = 1, Name = "Sequence 1", Scenes = [new SceneDTO { Id = 1, Name = "Scene 1" }]},
                new SequenceDTO { Id = 2, Name = "Sequence 2",},
                new SequenceDTO { Id = 3, Name = "Sequence 3",}
            ];
        }

        private IEnumerable<SequenceDTO> CriteriaToOrderBy(IEnumerable<SequenceDTO> sequences, string criteria)
        {
            switch (criteria)
            {
                case "ById":
                    return sequences.OrderBy(item => item.Id);
                case "ByName":
                    return sequences.OrderBy(item => item.Name);
                case "ByLastModifiedDate":
                    return sequences.OrderBy(item => item.LastModifiedDate);
                default:
                    return sequences.OrderBy(item => item.Id);
            }
        }

        /// <summary>
        /// Delete a sequence by id
        /// </summary>
        /// <param name="id"> The id of the sequence to delete </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains true if the sequence was deleted, false otherwise. </returns>
        public Task<bool> Delete(object id)
        {
            if (id.GetType() == typeof(int))
            {
                var sequenceToDelete = _sequences.SingleOrDefault(s => s.Id == (int)id);
                return Task.FromResult(sequenceToDelete != null && _sequences.Remove(sequenceToDelete!));
            }
            return Task.FromResult(false);
        }

        /// <summary>
        /// Fetches a paginated list of SequenceDTO objects based on the provided index, count, and criteria.
        /// </summary>
        /// <param name="index"> The page index (0-based) </param>
        /// <param name="count"> The number of items per page </param>
        /// <param name="criteria"> The criteria to order the sequences by (e.g., "ById", "ByName", "ByDate") </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains an enumerable of SequenceDTO objects. </returns>
        public Task<PagingResult<SequenceDTO>> GetAll(int index, int count)
        {
            var orderingItem = CriteriaToOrderBy(_sequences, "ById");
            var paginateResult = new PagingResult<SequenceDTO>
            {
                TotalCount = _sequences.Count(),
                CountPerPage = count,
                PageIndex = index,
                Items = orderingItem.Skip(index * count).Take(count).ToList()
            };
            return Task.FromResult(paginateResult);
        }

        private int _lastId = 3;

        /// <summary>
        /// Inserts a new SequenceDTO into the collection.
        /// </summary>
        /// <param name="sequence"> The SequenceDTO object to insert. Its Id should be 0, as it will be assigned a new unique Id. </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains the inserted SequenceDTO with its new Id, or null if the insertion failed. </returns>
        public Task<SequenceDTO?> Insert(SequenceDTO sequence)
        {
            if (sequence.Id != 0) return Task.FromResult<SequenceDTO?>(null);
            sequence.Id = ++_lastId;
            _sequences.Add(sequence);
            return Task.FromResult<SequenceDTO?>(sequence);

        }

        /// <summary>
        /// Updates an existing SequenceDTO in the collection.
        /// </summary>
        /// <param name="id"> The id of the SequenceDTO to update. </param>
        /// <param name="sequence"> The SequenceDTO object containing the updated data. </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains the updated SequenceDTO, or null if no SequenceDTO with the specified id was found. </returns>
        public Task<SequenceDTO?> Update(object id, SequenceDTO sequence)
        {
            if (id.GetType() == typeof(int))
            {
                var existingSequence = _sequences.FirstOrDefault(s => s.Id == (int)id);
                if (existingSequence == null) return Task.FromResult<SequenceDTO?>(null);
                existingSequence.Name = sequence.Name;
                existingSequence.LastModifiedDate = sequence.LastModifiedDate;
                existingSequence.Scenes = sequence.Scenes;
                return Task.FromResult<SequenceDTO?>(existingSequence);
            }
            return Task.FromResult<SequenceDTO?>(null);
        }

        public Task<SequenceDTO?> GetById(object id)
        {
            if (id.GetType() == typeof(int))
            {
                foreach (SequenceDTO sequence in _sequences)
                {
                    if (sequence.Id == (int)id)
                    {
                        return Task.FromResult<SequenceDTO?>(sequence);
                    }
                }
            }
            return Task.FromResult<SequenceDTO?>(null);
        }
    }
}
