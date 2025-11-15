using DTO;
using Shared;

namespace StubbedDtoLib
{
    public class StubbedSceneService : IService<SceneDTO>
    {
        private IEnumerable<SceneDTO> _scenes;

        public StubbedSceneService()
        {
            _scenes =
            [
                new SceneDTO { Id = 1, Name = "Scene 1",},
                new SceneDTO { Id = 2, Name = "Scene 2",},
                new SceneDTO { Id = 3, Name = "Scene 3",}
            ];
        }

        public Task<IEnumerable<SceneDTO>> GetAsync()
        {
            return Task.FromResult(_scenes);
        }
    }
}
