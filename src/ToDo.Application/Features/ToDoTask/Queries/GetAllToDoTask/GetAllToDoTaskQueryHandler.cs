using MediatR;
using ToDo.Application.DTOs;
using ToDo.Application.Interfaces;
namespace ToDo.Application.Features.ToDoTask.Queries.GetAllToDoTask
{

    public class GetAllToDoTaskQueryHandler(IToDoTaskRepository repo) : IRequestHandler<GetAllToDoTaskQuery, IEnumerable<DisplayToDo>>
    {

        /// <summary>
        /// Retrieves all the tasks from the repository
        /// </summary>
        /// <param name="request">The query request</param>
        /// <param name="cancellationToken">Cancellation token for the async operation</param>
        /// <returns>A collection of all the tasks</returns>
        public async Task<IEnumerable<DisplayToDo>> Handle(GetAllToDoTaskQuery request, CancellationToken cancellationToken)
        {
            var list = await repo.GetAllAsync();
            return list.Select(DisplayToDo.ToDisplayToDo)!;
        }

        
    }
}
