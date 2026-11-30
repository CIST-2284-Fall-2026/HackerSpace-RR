using Common.Interfaces;
using Common.Models;

namespace HackerSpaceRR.Data.DALs;

public sealed class BadgeListServerDAL(IBadgesDAL badges) : IBadgeListDAL
{
    public Task<List<Badge>> GetAllAsync() => badges.GetBadgesAsync();
    public Task DeleteAsync(Guid id) => badges.DeleteBadgeAsync(id);
}
