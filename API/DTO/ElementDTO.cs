using System.Text.Json.Serialization;

namespace DTO
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(ContainerDto), "container")]
    [JsonDerivedType(typeof(ModeDto), "mode")]
    [JsonDerivedType(typeof(ChannelDto), "channel")]
    [JsonDerivedType(typeof(FixtureDto), "fixture")]
    [JsonDerivedType(typeof(SceneDto), "scene")]
    [JsonDerivedType(typeof(SequenceDto), "Sequence")]
    [JsonDerivedType(typeof(SpectacleDto), "Spectacle")]
    public class ElementDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the entity.
        /// </summary>
        public long Id { get; set; }
    }
}
