using System.Collections.ObjectModel;

namespace DTO
{
    public class SequenceDTO
    {
        /// <summary>
        /// The unique identifier of the sequence.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The name of the sequence.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The creation date of the sequence.
        /// </summary>
        public DateOnly CreationDate { get; set; }

        /// <summary>
        /// The last modified date of the sequence.
        /// </summary>
        public DateOnly LastModifiedDate { get; set; }

        /// <summary>
        /// The collection of scenes associated with the sequence.
        /// </summary>
        public Collection<SceneDTO> Scenes { get; set; } = [];

        /// <summary>
        /// Constructor with parameters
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
    }
}
