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

        /// <summary>
        /// Constructor with parameters
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="fadeout"></param>
        /// <param name="fadein"></param>
        /// <param name="intensity"></param>
        /// <param name="date"></param>
        public SceneDTO(int id, string name, int fadeout, int fadein, int intensity, DateOnly date)
        {
            Id = id;
            Name = name;
            Fadeout = fadeout;
            Fadein = fadein;
            Intensity = intensity;
            Date = date;
        }
    }
}
