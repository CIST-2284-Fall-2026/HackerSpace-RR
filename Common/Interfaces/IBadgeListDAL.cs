using Common.Models;

namespace Common.Interfaces;

public interface IBadgeListDAL
{
    Task<List<Badge>> GetAllAsync();
    Task DeleteAsync(Guid id);
}
