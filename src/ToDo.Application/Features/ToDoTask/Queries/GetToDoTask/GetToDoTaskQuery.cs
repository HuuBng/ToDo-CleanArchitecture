using MediatR;
using ToDo.Application.DTOs;
namespace ToDo.Application.Features.ToDoTask.Queries.GetToDoTask
{
    public record GetToDoTaskQuery(int Id) : IRequest<DisplayToDo?>;
}
