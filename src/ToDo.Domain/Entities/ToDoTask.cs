namespace ToDo.Domain.Entities
{
    /// <summary>
    /// Represents a todo task with title, description, and status tracking
    /// </summary>
    public class ToDoTask
    {
        /// <summary>
        /// Represents the current status of a todo task
        /// </summary>
        public enum ToDoTaskStatus
        {
            /// <summary>Task has not been started yet</summary>
            NotStarted,
            /// <summary>Task is currently being worked on</summary>
            InProgress,
            /// <summary>Task has been completed</summary>
            Completed
        }
        
        public int Id { get; private set; }
        public string Title { get; private set; }
        public string? Description { get; private set; }
        public ToDoTaskStatus TaskStatus { get; private set; }
        
        /// <summary>
        /// Initializes a new instance of the ToDoTask class
        /// </summary>
        /// <param name="id">The unique identifier for the task</param>
        /// <param name="title">The task title</param>
        /// <param name="taskStatus">The initial status of the task</param>
        /// <param name="description">Optional description of the task</param>
        /// <exception cref="ArgumentException">Thrown when title is null or empty</exception>
        public ToDoTask(int id, string title, ToDoTaskStatus taskStatus, string? description)
        {
            if (string.IsNullOrEmpty(title)) 
                throw new ArgumentException("Title cannot be null or empty", nameof(title));

            Id = id;
            Title = title;
            Description = description;
            TaskStatus = taskStatus;
        }

        /// <summary>
        /// Updates the task status
        /// </summary>
        /// <param name="status">The new status</param>
        public void UpdateStatus(ToDoTaskStatus status) => TaskStatus = status;
        
        /// <summary>
        /// Updates the task title
        /// </summary>
        /// <param name="title">The new title</param>
        /// <exception cref="ArgumentException">Thrown when title is null or empty</exception>
        public void UpdateTitle(string title)
        {
            if (string.IsNullOrEmpty(title))
                throw new ArgumentException("Title cannot be null or empty", nameof(title));
            Title = title;
        }
        
        /// <summary>
        /// Updates the task description
        /// </summary>
        /// <param name="description">The new description (can be null)</param>
        public void UpdateDescription(string? description) => Description = description;
    }
}