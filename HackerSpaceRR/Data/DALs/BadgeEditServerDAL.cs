using Common.DTOs;
using Common.Interfaces;
using Common.Models;

namespace HackerSpaceRR.Data.DALs;

public sealed class BadgeEditServerDAL(IBadgesDAL badges, IEvaluatorsDAL evaluators) : IBadgeEditDAL
{
    public async Task<BadgeEditDto?> GetBadgeEditDtoAsync(Guid id)
    {
        var badge = id == Guid.Empty ? new Badge() : await badges.GetBadgeByIdAsync(id);
        if (badge is null)
            return null;

        badge.Evaluators = badge.Evaluators.ConvertAll(ToEvaluatorChoice);
        var choices = await evaluators.GetAllAsync();

        return new BadgeEditDto
        {
            Badge = badge,
            Evaluators = choices.ConvertAll(ToEvaluatorChoice)
        };
    }

    public Task AddAsync(Badge badge) => badges.AddBadgeAsync(badge);
    public Task UpdateAsync(Badge badge) => badges.UpdateBadgeAsync(badge);

    private static Evaluator ToEvaluatorChoice(Evaluator evaluator) =>
        new() { Id = evaluator.Id, Name = evaluator.Name, Email = evaluator.Email };
}
