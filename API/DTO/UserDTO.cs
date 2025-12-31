using System.Collections.ObjectModel;


namespace DTO
{
    public class UserDto 
    {
        public string Id { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? Nickname { get; set; }
        public bool IsAdmin { get; set; }

        public Collection<ElementDto> ElementDtos { get; set; } = [];
    }
}