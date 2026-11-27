using Common.Interfaces;
using Common.Models;
using Microsoft.EntityFrameworkCore;

namespace HackerSpaceRR.Data.DALs;

public sealed class EvaluatorsDAL(IDbContextFactory<ApplicationDbContext> factory) : IEvaluatorsDAL
{
    public async Task<List<Evaluator>> GetAllAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Evaluators.AsNoTracking().Include(e => e.Badges).OrderBy(e => e.Name).ToListAsync();
    }

    public async Task SaveAsync(Evaluator evaluator)
    {
        await using var db = await factory.CreateDbContextAsync();
        var saved = evaluator.Id == Guid.Empty
            ? db.Evaluators.Add(new Evaluator()).Entity
            : await db.Evaluators.Include(e => e.Badges).FirstAsync(e => e.Id == evaluator.Id);
        saved.Name = evaluator.Name;
        saved.Email = evaluator.Email;
        saved.Background = evaluator.Background;
        var ids = evaluator.Badges.Select(b => b.Id).Distinct().ToList();
        saved.Badges = await db.Badges.Where(b => ids.Contains(b.Id)).ToListAsync();
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        await using var db = await factory.CreateDbContextAsync();
        await db.Evaluators.Where(e => e.Id == id).ExecuteDeleteAsync();
    }
}
