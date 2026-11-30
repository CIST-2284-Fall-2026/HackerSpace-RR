using Common.Interfaces;
using Common.Models;

namespace HackerSpaceRR.Data.DALs;

public sealed class BadgeListServerDAL(IBadgesDAL badges) : IBadgeListDAL
{
    private List<Badge>? cachedBadges;

    public async Task<List<Badge>> GetAllAsync()
    {
        return cachedBadges ??= await badges.GetBadgesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        await badges.DeleteBadgeAsync(id);
        cachedBadges = null;
    }
}