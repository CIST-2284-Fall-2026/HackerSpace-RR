using Common.Interfaces;
using Common.Models;

namespace HackerSpaceRR.Data.DALs;

public sealed class BadgeViewServerDAL(IBadgesDAL badges) : IBadgeViewDAL
{
    public async Task<Badge?> GetByIdAsync(Guid id)
    {
        var badge = await badges.GetBadgeByIdAsync(id);
        badge?.Evaluators.Clear();
        return badge;
    }
}
