using DTO;
using Shared;
using System.Xml.Linq;

namespace StubbedDtoLib
{
    public class StubbedSequenceService : IService<SequenceDTO>
    {
        private IEnumerable<SequenceDTO> _sequences;
        public StubbedSequenceService()
        {
            _sequences =
            [
                new SequenceDTO { Id = 1, Name = "Sequence 1", Scenes = [new SceneDTO { Id = 1, Name = "Scene 1" }]},
                new SequenceDTO { Id = 2, Name = "Sequence 2",},
                new SequenceDTO { Id = 3, Name = "Sequence 3",}
            ];
        }

        public Task<IEnumerable<SequenceDTO>> GetAsync()
        {
            return Task.FromResult(_sequences);
        }
    }
}
