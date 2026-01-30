using TaskMannagerCA.Application.Common.Exceptions;
using TaskMannagerCA.Application.TaskCards.Commands.CreateTaskCard;
using static TaskMannagerCA.Application.FunctionalTests.Testing;

namespace TaskMannagerCA.Application.FunctionalTests.TaskItem.Commands;

public class CreateTaskCardTest : BaseTestFixture
{
    [Test]
    public async Task ShouldRequireMinimumFields()
    {
        var command = new CreateTaskCardCommand();

        await FluentActions.Invoking(() =>
            SendAsync(command)).Should().ThrowAsync<ValidationException>();
    }
}
