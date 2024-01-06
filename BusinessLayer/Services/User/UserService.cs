using BusinessLayer.DTOs;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using static BusinessLayer.Mapper.DTOMapper;
using static BusinessLayer.Mapper.EntityMapper;
using BusinessLayer.Helpers;

namespace BusinessLayer.Services;

public class UserService : BaseService, IUserService
{
    private readonly SeminarDbContext _dbContext;

    public UserService(SeminarDbContext dBContext) : base(dBContext)
    {
        _dbContext = dBContext;
    }

    public async Task<UserResponseDTO?> GetUserAsync(int userId)
    {
        var user = await _dbContext.UserProfiles
            .AsNoTracking()
            .Where(x => x.Id == userId)
            .FirstOrDefaultAsync();

        if (user == null)
        {
            return null;
        }

        return MapToUserResponseDTO(user);
    }

    public async Task<UserResponseDTO?> GetIdentityUserAsync(int userId)
    {
        var user = await _dbContext.IdentityUsers
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .FirstOrDefaultAsync();

        if (user == null)
        {
            return null;
        }

        return MapToUserResponseDTO(user);
    }

    public async Task<List<UserResponseDTO>> GetUsersAsync(int[]? userIds = null)
    {
        IQueryable<User> query = _dbContext.UserProfiles;
        if (userIds != null)
        {
            query = query.Where(a => userIds.Contains(a.Id));
        }

        var users = await query
            .Select(a => MapToUserResponseDTO(a))
            .ToListAsync();
        return users;
    }

    public async Task<List<UserResponseDTO>> GetIdentityUsersAsync(int[]? userIds = null)
    {
        IQueryable<LocalIdentityUser> query = _dbContext.IdentityUsers;
        if (userIds != null)
        {
            query = query.Where(a => userIds.Contains(a.UserId));
        }

        var users = await query
            .Select(a => MapToUserResponseDTO(a))
            .ToListAsync();
        return users;
    }

    public async Task<UserResponseDTO?> CreateUserAsync(UserPasswordDTO userDTO)
    {
        var user = userDTO.MapToUserEntity();

        if (user == null)
        {
            return null;
        }

        _dbContext.UserProfiles
            .Add(user);

        await _dbContext.SaveChangesAsync();

        return MapToUserResponseDTO(user);
    }

    public async Task<UserResponseDTO?> UpdateUserAsync(int userId, UserPasswordDTO userDTO)
    {
        if (await GetUserAsync(userId) == null)
        {
            return null;
        }

        var user = userDTO.MapToUserEntity(userId);
        if (user == null)
        {
            return null;
        }

        _dbContext.UserProfiles
            .Update(user);

        await _dbContext.SaveChangesAsync();

        return MapToUserResponseDTO(user);
    }

    public async Task<ResponseEnum> DeleteUserByIdAsync(int userId)
    {
        var user = await _dbContext.UserProfiles
            .AsNoTracking()
            .Where(x => x.Id == userId)
            .FirstOrDefaultAsync();

        if (user == null)
        {
            return ResponseEnum.NotFound;
        }

        if (await _dbContext.Orders.AnyAsync(p => p.UserId == user.Id))
        {
            return ResponseEnum.BadRequest;
        }

        _dbContext.UserProfiles
            .Remove(user);

        await _dbContext.SaveChangesAsync();
        return ResponseEnum.Ok;
    }
}