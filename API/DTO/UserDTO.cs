using System.Collections.ObjectModel;


namespace DTO
{
    public class UserDTO 
    {
        public string Id { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? Nickname { get; set; }
        public bool IsAdmin { get; set; }
    }

    public class UserDetailedDTO : UserDTO
    {
        public Collection<ElementDTO> ElementDTOs { get; set; } = [];
    }
}