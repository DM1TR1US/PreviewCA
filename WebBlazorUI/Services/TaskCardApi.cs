using System.Net;
using System.Net.Http.Json;
using WebBlazorUI.Models;

namespace WebBlazorUI.Services;

public sealed class TaskCardApi(HttpClient httpClient)
{
    public async Task<IReadOnlyList<TaskCardDto>> GetAllTaskCardsAsync(CancellationToken cancellationToken = default)
    {
        var res = await httpClient
            .GetFromJsonAsync<IReadOnlyList<TaskCardDto>>("/api/TaskCards", cancellationToken);
        
        return res ?? Array.Empty<TaskCardDto>();
    }

    public async Task DeleteTaskCardAsync(Guid publicId, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.DeleteAsync($"/api/TaskCards/{publicId}", cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task<UpdateTaskCardResultDto> UpdateTaskCardAsync(TaskCardEditModel model,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            publicId = model.PublicId,
            title = model.Title,
            description = model.Description,
            dueDate = model.DueDate,
            status = model.Status,
            rowVersion = Convert.FromBase64String(model.RowVersion)
        };

        var resp = await httpClient
            .PutAsJsonAsync($"/api/TaskCards/{model.PublicId}", body, cancellationToken);

        if (resp.StatusCode == HttpStatusCode.Conflict)
        {
            var conflict = await resp.Content.ReadFromJsonAsync<UpdateTaskCardResultDto>(cancellationToken);
            return conflict ?? new(false, true, "Concurrency conflict");
        }

        if (!resp.IsSuccessStatusCode)
        {
            var error = await resp.Content.ReadAsStringAsync(cancellationToken);
            return new (false, false, error);
        }
        
        return new (true, false, string.Empty);
    }

    public async Task<Guid> CreateTaskAsync(TaskCardEditModel model, CancellationToken cancellationToken = default)
    {
        var body = new { title = model.Title, description = model.Description, dueDate = model.DueDate };
        
        var resp = await httpClient.PostAsJsonAsync("/api/TaskCards", body, cancellationToken);
        
        resp.EnsureSuccessStatusCode();
        
        return resp.Content.ReadFromJsonAsync<Guid>(cancellationToken).Result;
    }
}
