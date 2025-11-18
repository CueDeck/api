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
                new SceneDTO { Id = 1, Name = "Scene 1", Fadein = 0, Fadeout = 0, Intensity = 255, Date = new DateOnly(2525,11,18)},
                new SceneDTO { Id = 2, Name = "Scene 2", Fadein = 0, Fadeout = 0, Intensity = 155, Date = new DateOnly(2525,10,12)},
                new SceneDTO { Id = 3, Name = "Scene 3", Fadein = 10, Fadeout = 10, Intensity = 255, Date = new DateOnly(2525,11,18)}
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

        /// <summary>
        /// Delete a scene by id
        /// </summary>
        /// <param name="id"> The id of the scene to delete </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains true if the scene was deleted, false otherwise. </returns>
        public Task<bool> Delete(int id)
        {
            var sceneToDelete = _scenes.SingleOrDefault(s => s.Id == id);
            return Task.FromResult(sceneToDelete != null && _scenes.Remove(sceneToDelete));
        }

        /// <summary>
        /// Fetches a paginated list of SceneDTO objects based on the provided index, count, and criteria.
        /// </summary>
        /// <param name="index"> The page index (0-based) </param>
        /// <param name="count"> The number of items per page </param>
        /// <param name="criteria"> The criteria to order the scenes by (e.g., "ById", "ByName", "ByDate") </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains an enumerable of SceneDTO objects. </returns>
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

        /// <summary>
        /// Inserts a new SceneDTO into the collection.
        /// </summary>
        /// <param name="scene"> The SceneDTO object to insert. Its Id should be 0, as it will be assigned a new unique Id. </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains the inserted SceneDTO with its new Id, or null if the insertion failed. </returns>
        public Task<SceneDTO?> Insert(SceneDTO scene)
        {
            if (scene.Id != 0) return Task.FromResult<SceneDTO?>(null);
            scene.Id = ++_lastId;
            _scenes.Add(scene);
            return Task.FromResult<SceneDTO?>(scene);
        }

        /// <summary>
        /// Updates an existing SceneDTO in the collection.
        /// </summary>
        /// <param name="id"> The id of the SceneDTO to update. </param>
        /// <param name="scene"> The SceneDTO object containing the updated data. </param>
        /// <returns> A task that represents the asynchronous operation. The task result contains the updated SceneDTO, or null if no SceneDTO with the specified id was found. </returns>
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
