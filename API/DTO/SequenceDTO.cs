using System.Collections.ObjectModel;

namespace DTO
{
    public class SequenceDTO
    {
        /// <summary>
        /// 
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateOnly CreationDate { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateOnly LastModifiedDate { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public Collection<SceneDTO> Scenes { get; set; } = [];

        /// <summary>
        /// Default constructor
        /// </summary>
        public SequenceDTO() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="creationDate"></param>
        /// <param name="lastModifiedDate"></param>
        public SequenceDTO(int id, string name, DateOnly creationDate, DateOnly lastModifiedDate)
        {
            Id = id;
            Name = name;
            CreationDate = creationDate;
            LastModifiedDate = lastModifiedDate;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="scene"></param>
        public void AddScene(SceneDTO scene)
        {
            if (Scenes.Contains(scene))
                return;
            Scenes.Add(scene);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="scene"></param>
        public void RemoveScene(SceneDTO scene) 
        {
            if (!Scenes.Contains(scene))
                return;
            Scenes.Remove(scene);
        }
    }
}
