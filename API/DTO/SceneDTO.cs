using System.Collections.ObjectModel;

namespace DTO
{
    public class SceneDTO
    {
        /// <summary>
        /// Gets or sets the unique identifier of the scene.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the scene.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the fade-out duration of the scene in milliseconds.
        /// </summary>
        public int Fadeout { get; set; }

        /// <summary>
        /// Gets or sets the fade-in duration of the scene in milliseconds.
        /// </summary>
        public int Fadein { get; set; }

        /// <summary>
        /// Gets or sets the intensity level of the scene.
        /// </summary>
        public int Intensity { get; set; }

        /// <summary>
        /// Gets or sets the date associated with the scene.
        /// </summary>
        public DateOnly Date { get; set; }

        /// <summary>
        /// The configuration of fixtures in the scene.
        /// </summary>
        public Collection<FixtureDTO> Configuration { get; set; } = [];
    }
}
