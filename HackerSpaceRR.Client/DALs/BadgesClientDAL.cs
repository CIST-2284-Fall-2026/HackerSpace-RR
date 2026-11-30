using System.Net;
using System.Net.Http.Json;
using Common.Interfaces;
using Common.Models;

namespace HackerSpaceRR.Client.DALs;

public sealed class BadgesClientDAL(HttpClient http) : IBadgesDAL
{
    public async Task<List<Badge>> GetBadgesAsync() =>
        await http.GetFromJsonAsync<List<Badge>>("api/Badges") ?? [];

    public async Task<Badge?> GetBadgeByIdAsync(Guid id)
    {
        using var response = await http.GetAsync($"api/Badges/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Badge>();
    }

    public async Task AddBadgeAsync(Badge badge)
    {
        using var response = await http.PostAsJsonAsync("api/Badges", badge);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateBadgeAsync(Badge badge)
    {
        using var response = await http.PutAsJsonAsync("api/Badges", badge);
        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new KeyNotFoundException("The badge is no longer available.");

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteBadgeAsync(Guid id)
    {
        using var response = await http.DeleteAsync($"api/Badges/{id}");
        response.EnsureSuccessStatusCode();
    }
}
