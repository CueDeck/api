using System.Collections.ObjectModel;

namespace DTO
{
    public class UserDTO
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
        public string Email { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string PasswordHash { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool IsAdmin { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public Collection<FixtureDTO> Fixtures { get; set; } = [];

        /// <summary>
        /// 
        /// </summary>
        public Collection<SceneDTO> Scenes { get; set; } = [];

        /// <summary>
        /// 
        /// </summary>
        public Collection<SequenceDTO> Sequences { get; set; } = [];

        /// <summary>
        /// 
        /// </summary>
        public Collection<CheckListDTO> CheckLists { get; set; } = [];

        /// <summary>
        /// Default constructor
        /// </summary>
        public UserDTO() { }

        /// <summary>
        /// Constructor with parameters
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="email"></param>
        /// <param name="passwordHash"></param>
        /// <param name="isAdmin"></param>
        public UserDTO(int id, string name, string email, string passwordHash, bool isAdmin)
        {
            Id = id;
            Name = name;
            Email = email;
            PasswordHash = passwordHash;
            IsAdmin = isAdmin;
        }

        public void AddFixture(FixtureDTO fixture)
        {

        }

        public void RemoveFixture(FixtureDTO fixture)
        {
        }

        public void AddScene(SceneDTO scene)
        {
        }

        public void RemoveScene(SceneDTO scene)
        {
        }

        public void AddSequence(SequenceDTO sequence)
        {
        }

        public void RemoveSequence(SequenceDTO sequence)
        {
        }

        public void AddCheckList(TaskDTO task)
        {
        }

        public void RemoveCheckList(TaskDTO task)
        {
        }
    }
}