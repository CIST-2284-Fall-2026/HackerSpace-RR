using Common.Models;

namespace Common.Interfaces;

public interface IBadgeViewDAL
{
    Task<Badge?> GetByIdAsync(Guid id);
}
