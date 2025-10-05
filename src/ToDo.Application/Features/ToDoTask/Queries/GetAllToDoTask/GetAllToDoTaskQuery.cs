using MediatR;
using ToDo.Application.DTOs;
namespace ToDo.Application.Features.ToDoTask.Queries.GetAllToDoTask
{
    public record GetAllToDoTaskQuery 
        : IRequest<IEnumerable<DisplayToDo>>;
}
