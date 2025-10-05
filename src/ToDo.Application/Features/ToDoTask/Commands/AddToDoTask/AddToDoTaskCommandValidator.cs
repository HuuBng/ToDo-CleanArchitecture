using FluentValidation;
namespace ToDo.Application.Features.ToDoTask.Commands.AddToDoTask
{
    
    /// <summary>
    /// Validator for <see cref="AddToDoTaskCommand"/>
    /// </summary>
    public class AddToDoTaskCommandValidator : AbstractValidator<AddToDoTaskCommand>
    {
        public AddToDoTaskCommandValidator()
        {
            RuleFor(t => t.Title).NotEmpty().WithMessage("Title cannot be empty");
            RuleFor(t => t.TaskStatus).IsInEnum().WithMessage("Invalid status value");
        }
    }
}
