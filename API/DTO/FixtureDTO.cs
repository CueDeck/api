using System.Diagnostics.CodeAnalysis;

namespace DTO
{
    public class FixtureDto : ContainerDto
    {
        /// <summary>
        /// Gets or sets the name of the manufacturer.
        /// </summary>
        [ExcludeFromCodeCoverage]
        public string Manufacturer { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the reference identifier associated with the object.
        /// </summary>
        [ExcludeFromCodeCoverage]
        public string Reference { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the address value represented as an integer.
        /// </summary>
        public int Address { get; set; }
    }
}
