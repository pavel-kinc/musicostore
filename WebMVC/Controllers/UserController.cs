using BusinessLayer.Services;
using DataAccessLayer.Models;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MusicoStore.MVC;
using WebMVC.Models.User;

namespace WebMVC.Controllers
{
    [Authorize]
    [Route("users")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly UserManager<LocalIdentityUser> _userManager;
        private readonly IMemoryCache _memoryCache;

        public UserController(IUserService userService, UserManager<LocalIdentityUser> userManager, IMemoryCache memoryCache)
        {
            _userService = userService;
            _userManager = userManager;
            _memoryCache = memoryCache;
        }

        [HttpGet("list")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> List()
        {
            return await ListUsers(null);
        }

        [HttpGet("detail/{id:int}")]
        [Authorize(Roles = "Admin, User")]
        public async Task<IActionResult> Detail(int id)
        {
            string cacheKey = $"{Constants.UserCacheKey}{id}";
            if (!_memoryCache.TryGetValue(cacheKey, out UserDetailViewModel? cachedUser))
            {
                var user = await _userService.GetIdentityUserAsync(id);
                if (user == null)
                {
                    return NotFound();
                }

                cachedUser = user.Adapt<UserDetailViewModel>();

                // Set cache options
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(Constants.CacheTime));

                // Save data in cache.
                _memoryCache.Set(cacheKey, cachedUser, cacheEntryOptions);
            }

            return View(cachedUser);
        }

        [HttpGet("reset/{id:int}")]
        [Authorize(Roles = "Admin, User")]
        public async Task<IActionResult> Reset(int id)
        {
            var user = await _userService.GetIdentityUserAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            ViewBag.Username = user.Username;

            return View();
        }

        [HttpPost("reset/{id:int}")]
        [Authorize(Roles = "Admin, User")]
        public async Task<IActionResult> Reset(int id, UserResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (User.IsInRole("User"))
            {
                if (!await IsUserTheSame(id))
                {
                    return BadRequest();
                }
            }
            
            var userDTO = await _userService.GetIdentityUserAsync(id);
            var user = await _userManager.FindByEmailAsync(userDTO.Username);
            ViewBag.Username = userDTO.Username;
            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);

            var result = await _userManager.ResetPasswordAsync(user, resetToken, model.Password);
            
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(HomeController.Index), "Home", new {showPopup = true});
            }
            
            ModelState.AddModelError(string.Empty, "Action failed!");
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            
            return View();
        }

        private async Task<IActionResult> ListUsers(int? userId)
        {
            var Users = await _userService.GetIdentityUsersAsync();

            if (userId.HasValue)
            {
                Users = Users.Where(a => a.Id == userId.Value).ToList();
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

        private async Task<bool> IsUserTheSame(int userId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return false;
            }
            return user.UserId == userId;
        }

    }
}