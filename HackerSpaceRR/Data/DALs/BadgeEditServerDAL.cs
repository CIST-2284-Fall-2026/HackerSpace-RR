using Common.DTOs;
using Common.Interfaces;
using Common.Models;

namespace HackerSpaceRR.Data.DALs;

public sealed class BadgeEditServerDAL(IBadgesDAL badges, IEvaluatorsDAL evaluators) : IBadgeEditDAL
{
    private readonly Dictionary<Guid, BadgeEditDto> badgeCache = new();

    public async Task<BadgeEditDto?> GetBadgeEditDtoAsync(Guid id)
    {
        if (badgeCache.TryGetValue(id, out var cachedDto))
            return cachedDto;

        var badge = id == Guid.Empty ? new Badge() : await badges.GetBadgeByIdAsync(id);
        if (badge is null)
            return null;

        badge.Evaluators = badge.Evaluators.ConvertAll(ToEvaluatorChoice);
        var choices = await evaluators.GetAllAsync();

        var dto = new BadgeEditDto
        {
            Badge = badge,
            Evaluators = choices.ConvertAll(ToEvaluatorChoice)
        };

        // A new badge form should start fresh each time.
        if (id != Guid.Empty)
            badgeCache[id] = dto;

        return dto;
    }

    public Task AddAsync(Badge badge) => badges.AddBadgeAsync(badge);

    public async Task UpdateAsync(Badge badge)
    {
        await badges.UpdateBadgeAsync(badge);
        badgeCache.Remove(badge.Id);
    }

    private static Evaluator ToEvaluatorChoice(Evaluator evaluator) =>
        new() { Id = evaluator.Id, Name = evaluator.Name, Email = evaluator.Email };
}