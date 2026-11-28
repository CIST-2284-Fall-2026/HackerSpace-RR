using Common.DTOs;

namespace Common.Interfaces;

public interface IUsersDAL
{
    Task<List<UserDto>> GetAllUsersAsync();
    Task<UserDto?> GetUserByIdAsync(string userId);
    Task<UserDto> CreateNewUserAsync();
    Task AddUserAsync(UserDto userDto);
    Task UpdateUserAsync(UserDto userDto);
    Task DeleteUserAsync(string userId);
}
