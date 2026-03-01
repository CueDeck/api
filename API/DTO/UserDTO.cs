using System.Collections.ObjectModel;


namespace DTO
{
    public class UserDto 
    {
        public long Id { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? UserName { get; set; }
        public bool IsAdmin { get; set; }
        public string? Url { get; set; }

        public Collection<ElementDto> ElementDtos { get; set; } = [];
    }
}