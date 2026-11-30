using System.Net.Http.Json;
using Common.Interfaces;
using Common.Models;

namespace HackerSpaceRR.Client.DALs;

public sealed class EvaluatorsClientDAL(HttpClient http) : IEvaluatorsDAL
{
    public async Task<List<Evaluator>> GetAllAsync() =>
        await http.GetFromJsonAsync<List<Evaluator>>("api/Evaluators") ?? [];

    public async Task SaveAsync(Evaluator evaluator)
    {
        using var response = evaluator.Id == Guid.Empty
            ? await http.PostAsJsonAsync("api/Evaluators", evaluator)
            : await http.PutAsJsonAsync("api/Evaluators", evaluator);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid id)
    {
        using var response = await http.DeleteAsync($"api/Evaluators/{id}");
        response.EnsureSuccessStatusCode();
    }
}
