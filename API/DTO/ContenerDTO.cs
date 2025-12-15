using System.Collections.ObjectModel;

namespace DTO
{
    public abstract class ContenerDTO : ElementDTO
    {
        /// <summary>
        /// Gets or sets the name associated with the object.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the collection of elements represented as <see cref="ElementDTO"/> objects.
        /// </summary>
        public Collection<ElementDTO> Elements { get; set; } = [];
    }
}
