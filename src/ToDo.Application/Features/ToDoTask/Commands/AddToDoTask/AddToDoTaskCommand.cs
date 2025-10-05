using MediatR;

namespace ToDo.Application.Features.ToDoTask.Commands.AddToDoTask
{
    /// <summary>
    /// Command to create a new todo task
    /// </summary>
    /// <returns>The ID of the newly created task</returns>
    public record AddToDoTaskCommand(
        string Title,
        Domain.Entities.ToDoTask.ToDoTaskStatus TaskStatus,
        string? Description
    ) : IRequest<int>;
}
