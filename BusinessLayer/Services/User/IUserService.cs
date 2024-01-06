using BusinessLayer.DTOs;
using BusinessLayer.Helpers;

namespace BusinessLayer.Services;

public interface IUserService : IBaseService
{
    public Task<List<UserResponseDTO>> GetUsersAsync(int[]? userIds = null);

    public Task<List<UserResponseDTO>> GetIdentityUsersAsync(int[]? userIds = null);

    public Task<UserResponseDTO?> GetUserAsync(int userId);

    public Task<UserResponseDTO> GetIdentityUserAsync(int userId);

    public Task<UserResponseDTO?> CreateUserAsync(UserPasswordDTO userDTO);

    public Task<UserResponseDTO?> UpdateUserAsync(int userId, UserPasswordDTO userDTO);

    public Task<ResponseEnum> DeleteUserByIdAsync(int userId);
}