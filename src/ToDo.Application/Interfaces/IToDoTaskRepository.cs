using ToDo.Domain.Entities;

namespace ToDo.Application.Interfaces
{
    /// <summary>
    /// Repository for managing todo tasks with persistence
    /// </summary>
    public interface IToDoTaskRepository
    {
        /// <summary>
        /// Creates a new task and persists it to the database
        /// </summary>
        /// <param name="item">The task to create. The ID will be auto-generated.</param>
        /// <returns>The created task with its generated ID</returns>
        /// <exception cref="ArgumentNullException">When item is null</exception>
        /// <exception cref="ArgumentException">When the task has invalid data</exception>
        Task<ToDoTask> CreateAsync(ToDoTask item);
        
        /// <summary>
        /// Updates an existing task
        /// </summary>
        /// <param name="item">The task with updated values. Must have a valid ID.</param>
        /// <returns>
        /// <c>true</c> if the task was updated successfully; 
        /// <c>false</c> if the task with the given ID was not found
        /// </returns>
        /// <exception cref="ArgumentNullException">When <c>item</c> is null</exception>
        Task<bool> UpdateAsync(ToDoTask item);
        
        /// <summary>
        /// Deletes a task from the database
        /// </summary>
        /// <param name="id">The task to delete</param>
        /// <returns>
        /// <c>true</c> if the task was deleted successfully; 
        /// <c>false</c> if the task was not found
        /// </returns>
        /// <exception cref="ArgumentNullException">When<c>id</c> is null</exception>
        Task<bool> DeleteAsync(int id);
        
        /// <summary>
        /// Retrieves all tasks from the database
        /// </summary>
        /// <returns>A collection of all tasks, or an empty collection if none exist</returns>
        /// <remarks>
        /// This method loads all tasks into memory. 
        /// Consider filtering or pagination for large datasets.
        /// </remarks>
        Task<IEnumerable<ToDoTask>> GetAllAsync();
        
        /// <summary>
        /// Retrieves a task by its unique identifier
        /// </summary>
        /// <param name="id">The ID of the task to retrieve</param>
        /// <returns>The task if found; <c>null</c> if no task exists with the given ID</returns>
        Task<ToDoTask?> GetByIdAsync(int id);
    }
}