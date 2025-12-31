namespace DTO
{
    public class SceneDto : ContainerDto
    {
        /// <summary>
        /// Gets or sets the time value, in seconds.
        /// </summary>
        public int Time { get; set; }

        /// <summary>
        /// Gets or sets the duration, in milliseconds, for a fade-in effect.
        /// </summary>
        public int FadeIn { get; set; }

        /// <summary>
        /// Gets or sets the duration, in milliseconds, for the fade-out effect.
        /// </summary>
        public int FadeOut { get; set; }

        /// <summary>
        /// Gets or sets the intensity level of the operation.
        /// </summary>
        public int Intensity { get; set; }

        /// <summary>
        /// Gets or sets the date associated with this instance.
        /// </summary>
        public DateTime Date { get; set; }
    }
}
