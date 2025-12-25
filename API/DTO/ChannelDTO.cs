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
        public string ChannelType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the current item is classified as technical.
        /// </summary>
        public bool IsTechnical { get; set; }
    }
}
