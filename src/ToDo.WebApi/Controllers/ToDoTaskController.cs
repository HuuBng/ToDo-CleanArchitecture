using MediatR;
using Microsoft.AspNetCore.Mvc;
using ToDo.Application.DTOs;
using ToDo.Application.Features.ToDoTask.Commands.AddToDoTask;
using ToDo.Application.Features.ToDoTask.Queries.GetAllToDoTask;
using ToDo.Application.Features.ToDoTask.Queries.GetToDoTask;
using ToDo.WebApi.Middleware;

namespace ToDo.WebApi.Controllers
{
    /// <summary>
    /// API endpoints for managing todo tasks
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ToDoController(ISender sender) : ControllerBase
    {
        /// <summary>
        /// Creates a new todo task
        /// </summary>
        /// <param name="command">Task details including title, status, and description</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The ID of the created task</returns>
        /// <response code="201">Task created successfully</response>
        /// <response code="400">Invalid task data or validation failure</response>
        [HttpPost]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateTask(
            [FromBody] AddToDoTaskCommand command, 
            CancellationToken cancellationToken)
        {
            var taskId = await sender.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetTaskById), new { id = taskId }, taskId);
        }

        /// <summary>
        /// Retrieves all todo tasks
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>A collection of all tasks</returns>
        /// <response code="200">Returns the list of tasks</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<DisplayToDo>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllTasks(CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetAllToDoTaskQuery(), cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a specific task by ID
        /// </summary>
        /// <param name="id">The task ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The task details</returns>
        /// <response code="200">Returns the task</response>
        /// <response code="404">Task not found</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(DisplayToDo), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTaskById(
            [FromRoute] int id, 
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetToDoTaskQuery(id), cancellationToken);
            return Ok(result);
        }
    }
}