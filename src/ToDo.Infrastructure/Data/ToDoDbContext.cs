using Microsoft.EntityFrameworkCore;
using ToDo.Domain.Entities;

namespace ToDo.Infrastructure.Data
{
    /// <summary>
    /// Database context for the Todo application
    /// </summary>
    public class ToDoDbContext(DbContextOptions<ToDoDbContext> options) : DbContext(options)
    {
        /// <summary>
        /// Gets or sets the collection of todo tasks
        /// </summary>
        public DbSet<ToDoTask> ToDoTasks { get; set; }
    }
}
