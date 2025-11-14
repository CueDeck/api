using DTO;
using Shared;
using System.Xml.Linq;

namespace StubbedDtoLib
{
    public class StubbedSequenceService : IService<SequenceDTO>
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

        public Task<bool> Delete(int id)
        {
            var sequenceToDelete = _sequences.SingleOrDefault(s => s.Id == id);
            return Task.FromResult(sequenceToDelete != null && _sequences.Remove(sequenceToDelete!));
        }

        public Task<IEnumerable<SequenceDTO>> GetAsync(int index, int count, string criteria)
        {
            var orderingItem = CriteriaToOrderBy(_sequences, criteria);
            var paginateResult = new PagingResult<SequenceDTO>
            {
                TotalCount = _sequences.Count(),
                CountPerPage = count,
                PageIndex = index,
                Items = orderingItem.Skip(index * count).Take(count).ToList()
            };
            return Task.FromResult(paginateResult.Items);
        }

        private int _lastId = 3;

        public Task<SequenceDTO?> Insert(SequenceDTO sequence)
        {
            if (sequence.Id != 0) return Task.FromResult<SequenceDTO?>(null);
            sequence.Id = ++_lastId;
            _sequences.Add(sequence);
            return Task.FromResult<SequenceDTO?>(sequence);

        }

        public Task<SequenceDTO?> Update(int id, SequenceDTO sequence)
        {
            var existingSequence = _sequences.FirstOrDefault(s => s.Id == id);
            if (existingSequence == null) return Task.FromResult<SequenceDTO?>(null);
            existingSequence.Name = sequence.Name;
            existingSequence.LastModifiedDate = sequence.LastModifiedDate;
            existingSequence.Scenes = sequence.Scenes;
            return Task.FromResult<SequenceDTO?>(existingSequence);
        }
    }
}
