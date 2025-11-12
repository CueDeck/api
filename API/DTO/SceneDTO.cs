using System.Collections.ObjectModel;

namespace DTO
{
    public class SceneDTO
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
        public int Fadeout { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int Fadein { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int Intensity { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public Collection<FixtureDTO> Configuration { get; set; } = [];

        /// <summary>
        /// Default constructor
        /// </summary>
        public SceneDTO() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="fadeout"></param>
        /// <param name="fadein"></param>
        /// <param name="intensity"></param>
        /// <param name="date"></param>
        public SceneDTO(int id, string name, int fadeout, int fadein, int intensity, DateTime date)
        {
            Id = id;
            Name = name;
            Fadeout = fadeout;
            Fadein = fadein;
            Intensity = intensity;
            Date = date;
        }

        /// <summary>
        /// 
        /// </summary>
        public void AddFixture(FixtureDTO fixture) 
        {
            if (Configuration.Contains(fixture))
                return;
            Configuration.Add(fixture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fixture"></param>
        public void RemoveFixture(FixtureDTO fixture) {
            if (!Configuration.Contains(fixture))
                return;
            Configuration.Remove(fixture);
        }
    }
}
