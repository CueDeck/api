using System.Collections.ObjectModel;

namespace DTO
{
    public class CheckListDTO
    {
        /// <summary>
        /// 
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public Collection<TaskDTO> Tasks { get; set; } = [];

        /// <summary>
        /// 
        /// </summary>
        public CheckListDTO() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        public CheckListDTO(int id, string name)
        {
            Id = id;
            Name = name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="task"></param>
        public void AddTask(TaskDTO task)
        {
            if (Tasks.Contains(task))
                return;
            Tasks.Add(task);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="task"></param>
        public void RemoveTask(TaskDTO task)
        {
            if (!Tasks.Contains(task))
                return;
            Tasks.Remove(task);
        }
    }
}
