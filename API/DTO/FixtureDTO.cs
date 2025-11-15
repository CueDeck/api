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

        /// <summary>
        /// Default constructor 
        /// </summary>
        public FixtureDTO() { }

        /// <summary>
        /// Constructor with parameters
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="manufacturer"></param>
        /// <param name="reference"></param>
        /// <param name="startingAddress"></param>
        public FixtureDTO(int id, string? name, string manufacturer, string reference, int startingAddress)
        {
            Id = id;
            Name = name;
            Manufacturer = manufacturer;
            Reference = reference;
            StartingAddress = startingAddress;
        }

        public FixtureDTO(int id, string? name, string manufacturer, string reference, int startingAddress, Collection<ChannelDTO> channels) : this(id, name, manufacturer, reference, startingAddress)
        {
            Channels = channels;
        }
    }
}
