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

        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<SceneDTO>> GetAsync()
        {
            return Task.FromResult(_scenes);
        }

        public Task<IEnumerable<SceneDTO>> GetAsync(int index, int count, string criteria)
        {
            throw new NotImplementedException();
        }

        public Task<SceneDTO?> Insert(SceneDTO t)
        {
            throw new NotImplementedException();
        }

        public Task<SceneDTO?> Update(int id, SceneDTO t)
        {
            throw new NotImplementedException();
        }
    }
}
