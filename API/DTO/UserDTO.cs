using System.Collections.ObjectModel;
using Microsoft.AspNet.Identity.EntityFramework;

namespace DTO
{
    public class UserDTO : IdentityUser
    {
        /// <summary>
        /// Gets or sets the nickname of the user.
        /// </summary>
        public string? Nickname { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user has administrative privileges.
        /// </summary>
        public bool IsAdmin { get; set; }

    }

    public class UserDetailedDTO : UserDTO
    {
        public Collection<ElementDTO> ElementDTOs { get; set; } = [];
    }
}