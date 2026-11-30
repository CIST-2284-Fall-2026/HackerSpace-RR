using Common.DTOs;
using Common.Models;

namespace Common.Interfaces;

public interface IBadgeEditDAL
{
    Task<BadgeEditDto?> GetBadgeEditDtoAsync(Guid id);
    Task AddAsync(Badge badge);
    Task UpdateAsync(Badge badge);
}
