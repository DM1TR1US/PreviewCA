namespace TaskMannagerCA.Application.TaskCards.Commands.UpdateTaskCard;

public class UpdateTaskCardItemCommandValidator : AbstractValidator<UpdateTaskCardCommand>
{
    public UpdateTaskCardItemCommandValidator()
    {
        RuleFor(el => el.Title)
            .NotEmpty()
            .MaximumLength(200);
    }
}
