using Common.Interfaces;
using Common.Models;
using Microsoft.EntityFrameworkCore;

namespace HackerSpaceRR.Data.DALs;

public sealed class BadgesDAL(IDbContextFactory<ApplicationDbContext> factory) : IBadgesDAL
{
    public async Task<List<Badge>> GetBadgesAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Badges.AsNoTracking().OrderBy(b => b.Title).ToListAsync();
    }

    public async Task<Badge?> GetBadgeByIdAsync(Guid id)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Badges.AsNoTracking().Include(b => b.Evaluators).FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task AddBadgeAsync(Badge badge)
    {
        await using var db = await factory.CreateDbContextAsync();
        var ids = badge.Evaluators.Select(e => e.Id).ToList();
        badge.Evaluators = await db.Evaluators.Where(e => ids.Contains(e.Id)).ToListAsync();
        db.Badges.Add(badge);
        await db.SaveChangesAsync();
    }

    public async Task UpdateBadgeAsync(Badge badge)
    {
        await using var db = await factory.CreateDbContextAsync();
        var saved = await db.Badges.Include(b => b.Evaluators).FirstOrDefaultAsync(b => b.Id == badge.Id)
            ?? throw new KeyNotFoundException("The badge is no longer available.");
        db.Entry(saved).CurrentValues.SetValues(badge);
        var ids = badge.Evaluators.Select(e => e.Id).ToList();
        saved.Evaluators = await db.Evaluators.Where(e => ids.Contains(e.Id)).ToListAsync();
        await db.SaveChangesAsync();
    }

    public async Task DeleteBadgeAsync(Guid id)
    {
        await using var db = await factory.CreateDbContextAsync();
        await db.Badges.Where(b => b.Id == id).ExecuteDeleteAsync();
    }
}
