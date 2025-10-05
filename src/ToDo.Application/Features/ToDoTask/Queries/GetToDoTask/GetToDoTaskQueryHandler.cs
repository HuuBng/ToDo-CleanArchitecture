using MediatR;
using ToDo.Application.DTOs;
using ToDo.Application.Interfaces;
namespace ToDo.Application.Features.ToDoTask.Queries.GetToDoTask
{
    public class GetToDoTaskQueryHandler(IToDoTaskRepository repo) : IRequestHandler<GetToDoTaskQuery, DisplayToDo?>
    {
        public async Task<DisplayToDo?> Handle(GetToDoTaskQuery request, CancellationToken cancellationToken)
        {
            return DisplayToDo.ToDisplayToDo(await repo.GetByIdAsync(request.Id));
        }
    }
}
