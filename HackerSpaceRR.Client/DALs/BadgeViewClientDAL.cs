using System.Net;
using System.Net.Http.Json;
using Common.Interfaces;
using Common.Models;

namespace HackerSpaceRR.Client.DALs;

public sealed class BadgeViewClientDAL(HttpClient http) : IBadgeViewDAL
{
    public async Task<Badge?> GetByIdAsync(Guid id)
    {
        using var response = await http.GetAsync($"api/BadgeView/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Badge>();
    }
}
