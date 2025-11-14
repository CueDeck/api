using DTO;
using Shared;

namespace StubbedDtoLib
{
    public class StubbedSceneService : IService<SceneDTO>
    {
        private List<SceneDTO> _scenes;

        public StubbedSceneService()
        {
            _scenes =
            [
                new SceneDTO { Id = 1, Name = "Scene 1",},
                new SceneDTO { Id = 2, Name = "Scene 2",},
                new SceneDTO { Id = 3, Name = "Scene 3",}
            ];
        }

        private IEnumerable<SceneDTO> CriteriaToOrderBy(IEnumerable<SceneDTO> scenes, string criteria)
        {
            switch (criteria)
            {
                case "ById":
                    return scenes.OrderBy(item => item.Id);
                case "ByName":
                    return scenes.OrderBy(item => item.Name);
                case "ByDate":
                    return scenes.OrderBy(item => item.Date);
                default:
                    return scenes.OrderBy(item => item.Id);
            }
        }

        public Task<bool> Delete(int id)
        {
            var sceneToDelete = _scenes.SingleOrDefault(s => s.Id == id);
            return Task.FromResult(sceneToDelete != null && _scenes.Remove(sceneToDelete));
        }

        public Task<IEnumerable<SceneDTO>> GetAsync(int index, int count, string criteria)
        {
            var orderingItem = CriteriaToOrderBy(_scenes, criteria);
            var paginateResult = new PagingResult<SceneDTO>
            {
                TotalCount = _scenes.Count(),
                CountPerPage = count,
                PageIndex = index,
                Items = orderingItem.Skip(index * count).Take(count).ToList()
            };
            return Task.FromResult(paginateResult.Items);
        }

        private int _lastId = 3;

        public Task<SceneDTO?> Insert(SceneDTO scene)
        {
            if (scene.Id != 0) return Task.FromResult<SceneDTO?>(null);
            scene.Id = ++_lastId;
            _scenes.Add(scene);
            return Task.FromResult<SceneDTO?>(scene);
        }

        public Task<SceneDTO?> Update(int id, SceneDTO scene)
        {
            var existingScene = _scenes.SingleOrDefault(s => s.Id == id);
            if (existingScene == null) return Task.FromResult<SceneDTO?>(null);
            existingScene.Name = scene.Name;
            existingScene.Fadeout = scene.Fadeout;
            existingScene.Fadein = scene.Fadein;
            existingScene.Intensity = scene.Intensity;
            existingScene.Date = scene.Date;
            existingScene.Configuration = scene.Configuration;
            return Task.FromResult<SceneDTO?>(existingScene);
        }
    }
}
