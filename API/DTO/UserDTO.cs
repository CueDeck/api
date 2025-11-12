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
            // Not implemented yet
        }

        public void RemoveFixture(FixtureDTO fixture)
        {
            // Not implemented yet
        }

        public void AddScene(SceneDTO scene)
        {
            // Not implemented yet
        }

        public void RemoveScene(SceneDTO scene)
        {
            // Not implemented yet
        }

        public void AddSequence(SequenceDTO sequence)
        {
            // Not implemented yet
        }

        public void RemoveSequence(SequenceDTO sequence)
        {
            // Not implemented yet
        }

        public void AddCheckList(TaskDTO task)
        {
            // Not implemented yet
        }

        public void RemoveCheckList(TaskDTO task)
        {
            // Not implemented yet
        }
    }
}