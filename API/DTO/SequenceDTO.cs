namespace DTO
{
    public class SequenceDto : ContainerDto
    {
        /// <summary>
        /// Gets or sets the date and time when the object was created.
        /// </summary>
        public DateTime CreationDate { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the entity was last modified.
        /// </summary>
        public DateTime LastModifiedDate { get; set; }
    }
}
