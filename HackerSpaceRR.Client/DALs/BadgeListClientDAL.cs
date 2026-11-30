using System.Net.Http.Json;
using Common.Interfaces;
using Common.Models;

namespace HackerSpaceRR.Client.DALs;

public sealed class BadgeListClientDAL(HttpClient http) : IBadgeListDAL
{
    public async Task<List<Badge>> GetAllAsync() =>
        await http.GetFromJsonAsync<List<Badge>>("api/BadgeList") ?? [];

    public async Task DeleteAsync(Guid id)
    {
        using var response = await http.DeleteAsync($"api/BadgeList/{id}");
        response.EnsureSuccessStatusCode();
    }
}
