using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using Common.Models;

namespace HackerSpaceRR.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Evaluator> Evaluators => Set<Evaluator>();
    public DbSet<Badge> Badges => Set<Badge>();
}
