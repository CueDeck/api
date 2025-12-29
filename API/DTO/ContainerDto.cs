using System.Collections.ObjectModel;

namespace DTO
{
    public abstract class ContainerDto : ElementDto
    {
        /// <summary>
        /// Gets or sets the name associated with the object.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the collection of elements represented as <see cref="ElementDto"/> objects.
        /// </summary>
        public Collection<ElementDto> Elements { get; set; } = [];
    }
}
