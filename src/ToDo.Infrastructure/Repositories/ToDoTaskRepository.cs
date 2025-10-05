using Microsoft.EntityFrameworkCore;
using ToDo.Application.Interfaces;
using ToDo.Domain.Entities;
using ToDo.Infrastructure.Data;

namespace ToDo.Infrastructure.Repositories
{
    /// <summary>
    /// Entity Framework implementation of <see cref="IToDoTaskRepository"/>
    /// </summary>
    public class ToDoTaskRepository(ToDoDbContext dbContext) : IToDoTaskRepository
    {
        /// <summary>
        /// Creates a new task in the database
        /// </summary>
        public async Task<ToDoTask> CreateAsync(ToDoTask item)
        {
            dbContext.ToDoTasks.Add(item);
            await dbContext.SaveChangesAsync();
            return item;
        }
        
        /// <summary>
        /// Updates an existing task in the database
        /// </summary>
        public async Task<bool> UpdateAsync(ToDoTask item)
        {
            var existingTask = await dbContext.ToDoTasks.FindAsync(item.Id);
            if (existingTask == null)
                return false;
    
            // Update properties
            existingTask.UpdateTitle(item.Title);
            existingTask.UpdateDescription(item.Description);
            existingTask.UpdateStatus(item.TaskStatus);
    
            await dbContext.SaveChangesAsync();
            return true;
        }
        
        /// <summary>
        /// Deletes a task from the database
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var existingTask = await dbContext.ToDoTasks.FindAsync(id);
            if (existingTask == null)
                return false;
    
            dbContext.ToDoTasks.Remove(existingTask);
            await dbContext.SaveChangesAsync();
            return true;
        }
        
        /// <summary>
        /// Retrieves all tasks from the database
        /// </summary>
        public async Task<IEnumerable<ToDoTask>> GetAllAsync()
        {
            return await dbContext.ToDoTasks.AsNoTracking().ToListAsync();
        }
        
        /// <summary>
        /// Retrieves a task by its ID
        /// </summary>
        public async Task<ToDoTask?> GetByIdAsync(int id)
        {
            return await dbContext.ToDoTasks.FirstOrDefaultAsync(t => t.Id == id);
        }
    }
}
