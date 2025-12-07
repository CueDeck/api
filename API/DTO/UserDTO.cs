using System.Collections.ObjectModel;
using Microsoft.AspNet.Identity.EntityFramework;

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

    public class UserDetailedDTO : UserDTO
    {
        public Collection<ElementDTO> ElementDTOs { get; set; } = [];
    }
}