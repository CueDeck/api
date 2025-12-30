using System.Diagnostics.CodeAnalysis;

namespace DTO
{
    public class TaskDto : ElementDto
    {
        /// <summary>
        /// Gets or sets the name of the task.
        /// </summary>
        [ExcludeFromCodeCoverage]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the task is completed.
        /// </summary>
        public bool IsCompleted { get; set; }
    }
}
