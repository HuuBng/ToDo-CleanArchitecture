namespace ToDo.Application.DTOs
{
    public class DisplayToDo
    {
        public required string Title { get; set; }
        public string? Description { get; set; }
        public required string TaskStatus { get; set; }
        
        /// <summary>
        /// Map <c>ToDoTask</c> to <c>DisplayToDo</c>
        /// </summary>
        public static DisplayToDo? ToDisplayToDo(Domain.Entities.ToDoTask? task)
        {
            if(task == null) return null;
            
            return new DisplayToDo
            {
                Title = task.Title,
                TaskStatus = task.TaskStatus switch
                {
                    Domain.Entities.ToDoTask.ToDoTaskStatus.Completed => "Completed",
                    Domain.Entities.ToDoTask.ToDoTaskStatus.InProgress => "In Progress",
                    _ => "Not Started"
                },
                Description = task.Description,
            };
        }
    }
}
