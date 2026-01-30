namespace TaskMannagerCA.Application.TaskCards.Commands.CreateTaskCard;

public class CreateTaskCardItemCommandValidator : AbstractValidator<CreateTaskCardCommand>
{
    public CreateTaskCardItemCommandValidator()
    {
        RuleFor(v => v.Title)
            .NotEmpty()
            .NotNull()
            .MaximumLength(200);
    }
}
