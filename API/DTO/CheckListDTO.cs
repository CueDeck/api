using System.Collections.ObjectModel;

namespace DTO
{
    public class CheckListDTO
    {
        /// <summary>
        /// Gets or sets the unique identifier for the checklist.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the checklist.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the collection of tasks associated with the checklist.
        /// </summary>
        public Collection<TaskDTO> Tasks { get; set; } = [];

        /// <summary>
        /// Constructor with parameters
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        public CheckListDTO(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
