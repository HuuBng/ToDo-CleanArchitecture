using ToDo.Domain.Entities;
namespace ToDo.Application.DTOs
{
    /// <summary>
    /// Request model for creating a new todo task
    /// </summary>
    public class AddTaskRequest
    {
        public required string Title { get; set; }
        public ToDoTask.ToDoTaskStatus InitialStatus { get; set; }
        public string? Description { get; set; } 
    }
}
