using System.Collections.ObjectModel;
using Microsoft.AspNetCore.Identity;

namespace DTO
{
    public class UserDTO : IdentityUser
    {
        /// <summary>
        /// 
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool IsAdmin { get; set; }

        
        public string? Nickname { get; set; }

    }

    public class  UserDetailedDTO : UserDTO
    {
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
    }
}