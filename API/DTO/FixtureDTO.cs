using System.Collections.ObjectModel;

namespace DTO
{
    public class FixtureDTO
    {
        /// <summary>
        /// Gets or sets the unique identifier for the entity.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the name associated with the fixture.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Gets or sets the manufacturer name associated with the fixture.
        /// </summary>
        public string Reference { get; set; }
        
        /// <summary>
        /// Gets or sets the brand name of the fixture.
        /// </summary>
        public string Manufacturer { get; set; }

        /// <summary>
        /// Gets or sets the starting address for the fixture.
        /// </summary>
        public int StartingAddress { get; set; }

        /// <summary>
        /// Gets or sets the collection of channels associated with the fixture.
        /// </summary>
        public Collection<ChannelDTO> Channels { get; set; } = [];
    }
}
