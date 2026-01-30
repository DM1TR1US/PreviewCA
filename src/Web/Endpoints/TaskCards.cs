using TaskMannagerCA.Application.TaskCards.Commands.CreateTaskCard;
using TaskMannagerCA.Application.TaskCards.Commands.DeleteTaskCard;
using TaskMannagerCA.Application.TaskCards.Commands.UpdateTaskCard;
using TaskMannagerCA.Application.TaskCards.Queries.GetTaskCards;

namespace TaskMannagerCA.Web.Endpoints;

public class TaskCards : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        app.MapGroup(this)
            .MapGet(GetTaskCards)
            .MapPost(CreateTaskCard)
            .MapPut(UpdateTaskCard, "{publicId:guid}")
            .MapDelete(DeleteTaskCard, "{publicId:guid}");
    }

    public async Task<IReadOnlyList<TaskCardDto>> GetTaskCards(ISender sender)
    {
        return await sender.Send(new GetTaskCardsQuery());
    }

    public async Task<Guid> CreateTaskCard(ISender sender, CreateTaskCardCommand command)
    {
        return await sender.Send(command);
    }

    public async Task<IResult> UpdateTaskCard(ISender sender, Guid publicId, UpdateTaskCardCommand command)
    {
        if(publicId != command.PublicId)
            return Results.BadRequest();
        
        var res = await sender.Send(command);
        
        return res.Success ? 
            Results.NoContent() : res.ConcurrencyFailure ? 
                Results.Conflict(res) : Results.BadRequest(res);
    }
    
    public async Task<IResult> DeleteTaskCard(ISender sender, Guid publicId)
    {
        await sender.Send(new DeleteTaskCardCommand(publicId));
        return Results.NoContent();
    }
} 
