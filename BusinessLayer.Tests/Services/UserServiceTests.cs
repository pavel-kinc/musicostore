using BusinessLayer.DTOs;
using BusinessLayer.Services;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestUtilities.MockedObjects;

namespace BusinessLayer.Tests.Services
{
    public class UserServiceTests
    {
        private DbContextOptions<SeminarDbContext> _dbContextOptions;
        private SeminarDbContext _dbContext;
        private IUserService _userService;

        public UserServiceTests()
        {
            _dbContextOptions = MockedDBContext.GenerateNewInMemoryDBContextOptons();
            _dbContext = MockedDBContext.CreateFromOptions(_dbContextOptions);
            _userService = new UserService(_dbContext);
        }

        [Fact]
        public async Task GetUserAsync_ShouldReturnUserDTO()
        {
            int userId = 3;

            var result = await _userService.GetUserAsync(userId);

            Assert.True(result != null);
        }

        [Fact]
        public async Task GetUsersAsync_ShouldReturnList()
        {
            var result = await _userService.GetUsersAsync();

            Assert.True(result != null);
            Assert.Equal(5, result.Count);
        }

        [Fact]
        public async Task GetUsersAsync_WithUserIds_ShouldReturnFilteredList()
        {
            int[] userIds = {1, 3, 4, 5};

            var result = await _userService.GetUsersAsync(userIds);

            Assert.True(result != null);
            Assert.Equal(userIds.Length, result.Count);
            Assert.All(result, user => Assert.Contains(user.Id, userIds));
        }

        [Fact]
        public async Task CreateUserAsync_ShouldReturnUserDTO()
        {
            var username = "Johnny Smith";
            var password = "vt0V1csrZuM5p3Xejjm6";

            var userPasswordDTO = new UserPasswordDTO 
            { 
                Username = username,
                Password = password, 
            };

            var result = await _userService.CreateUserAsync(userPasswordDTO);

            Assert.True(result != null);
            Assert.Equal(username, result.Username);
        }

        [Fact]
        public async Task UpdateUserAsync_WithInvalidId_ShouldReturnNull()
        {
            var userId = 6;

            var userDTO = new UserPasswordDTO
            {
                Username = "Thomas Shelby",
                Password = "z1im9zhvAtoRHxsJpwHi",
            };

            var result = await _userService.UpdateUserAsync(userId, userDTO);

            Assert.True(result == null);
        }

        [Fact]
        public async Task DeleteUserByIdAsync_ShouldReturnOK()
        {
            var userId = 1;

            var user = await _dbContext.Users
                .AsNoTracking()
                .Where(x => x.Id == userId)
                .FirstOrDefaultAsync();

            Assert.NotNull(user);

            var response = await _userService.DeleteUserByIdAsync(userId);
            Assert.Equal(Helpers.ResponseEnum.Ok, response);

            var deleted_user = await _dbContext.Users
                .AsNoTracking()
                .Where(x => x.Id == userId)
                .FirstOrDefaultAsync();

            Assert.Null(deleted_user);
        }
    }
}
