using DTO;
using Microsoft.AspNetCore.Identity;
using System.Collections.ObjectModel;

namespace RegieMaster_API.Model
{
    /// <summary>
    /// Represents an application user within the RegieMaster system,
    /// extending the default IdentityUser with related project data.
    /// </summary>
    public class User : IdentityUser
    {
        /// <summary>
        /// Gets or sets the nickname of the user.
        /// </summary>
        public string? Nickname { get; internal set; }

        /// <summary>
        /// Gets or sets the collection of fixtures owned or created by this user.
        /// </summary>
        public ICollection<FixtureDTO> Fixtures { get; set; } = [];

        /// <summary>
        /// Gets or sets the collection of scenes associated with this user.
        /// </summary>
        public ICollection<SceneDTO> Scenes { get; set; } = [];

        /// <summary>
        /// Gets or sets the collection of sequences that belong to this user.
        /// </summary>
        public ICollection<SequenceDTO> Sequences { get; set; } = [];

        /// <summary>
        /// Gets or sets the collection of checklists created by this user.
        /// </summary>
        public ICollection<CheckListDTO> CheckLists { get; set; } = [];
    }
}
