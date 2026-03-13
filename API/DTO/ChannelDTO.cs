using System.Diagnostics.CodeAnalysis;

namespace DTO
{
    public class ChannelDto : ElementDto
    {
        /// <summary>
        /// Gets or sets the integer value associated with this instance.
        /// </summary>
        public int Value { get; set; }

        /// <summary>
        /// Gets or sets the type of the communication channel.
        /// </summary>
        [ExcludeFromCodeCoverage]
        public string ChannelType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the current item is classified as technical.
        /// </summary>
        public bool IsTechnical { get; set; }

        /// <summary>
        /// Gets or sets the number of the channel.
        /// </summary>
        public int NumChannel { get; set; }

    }
}
