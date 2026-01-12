using System.Text.Json.Serialization;

namespace DTO
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(ContainerDto), "container")]
    [JsonDerivedType(typeof(ModeDto), "mode")]
    [JsonDerivedType(typeof(ChannelDto), "channel")]
    [JsonDerivedType(typeof(FixtureDto), "fixture")]
    public class ElementDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the entity.
        /// </summary>
        public long Id { get; set; }
    }
}
