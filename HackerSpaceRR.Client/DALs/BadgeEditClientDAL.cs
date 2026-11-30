using System.Net;
using System.Net.Http.Json;
using Common.DTOs;
using Common.Interfaces;
using Common.Models;

namespace HackerSpaceRR.Client.DALs;

public sealed class BadgeEditClientDAL(HttpClient http) : IBadgeEditDAL
{
    public async Task<BadgeEditDto?> GetBadgeEditDtoAsync(Guid id)
    {
        using var response = await http.GetAsync($"api/BadgeEdit/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BadgeEditDto>();
    }

    public async Task AddAsync(Badge badge)
    {
        using var response = await http.PostAsJsonAsync("api/BadgeEdit", badge);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateAsync(Badge badge)
    {
        using var response = await http.PutAsJsonAsync("api/BadgeEdit", badge);
        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new KeyNotFoundException("The badge is no longer available.");

        response.EnsureSuccessStatusCode();
    }
}
