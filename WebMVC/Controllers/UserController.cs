using BusinessLayer.Services;
using DataAccessLayer.Models;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebMVC.Models.User;

namespace WebMVC.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _UserService;
        private readonly UserManager<LocalIdentityUser> _userManager;
        private readonly IMemoryCache _memoryCache;

        public UserController(IUserService UserService, UserManager<LocalIdentityUser> userManager,
            IMemoryCache memoryCache)
        {
            _UserService = UserService;
            _userManager = userManager;
            _memoryCache = memoryCache;
        }

        [HttpGet("/admin/list")]
        // [Authorize(Roles = "Admin")] TODO UNCOMMENT
        public async Task<IActionResult> ListAllUsers()
        {
            return await ListUsers(null);
        }

        [HttpGet("list/{userId}")]
        [Authorize(Roles = "User, Admin")]
        public async Task<IActionResult> ListUserUsers(int userId)
        {
            return await ListUsers(userId);
        }

        private async Task<IActionResult> ListUsers(int? userId)
        {
            var Users = await _UserService.GetUsersAsync();

            if (userId.HasValue)
            {
                Users = Users.Where(a => a.UserId == userId.Value).ToList();
            }

            if (!Users.Any())
            {
                return NotFound();
            }

            var viewModel = new UserListViewModel
            {
                Users = Users.Adapt<List<UserDetailViewModel>>()
            };

            return View("List", viewModel);
        }
    }
}