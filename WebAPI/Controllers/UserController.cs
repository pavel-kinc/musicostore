using BusinessLayer.Services;
using Microsoft.AspNetCore.Mvc;
using BusinessLayer.DTOs;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetUserList(bool? convertToXml = false)
        {
            var users = await _userService.GetUsersAsync(null);
            return Ok(users);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetUser(int id, bool? convertToXml = false)
        {
            var user = await _userService.GetUserAsync(id);
            if (user == null)
            {
                return NotFound("User not found");
            }
            return Ok(user);
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreateUser(UserPasswordDTO model, bool? convertToXml = false)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userService.CreateUserAsync(model);

            return Ok(user);
        }
    
        [HttpPut]
        [Route("update")]
        public async Task<IActionResult> UpdateUser(int userId, UserPasswordDTO model, bool? convertToXml = false)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userService.UpdateUserAsync(userId, model);

            if (user == null)
            {
                return NotFound("No user was found.");
            }

            return Ok(user);
        }

        [HttpDelete]
        [Route("{id}/delete")]
        public async Task<IActionResult> Delete([BindRequired] int id, bool? convertToXml = false)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            switch (await _userService.DeleteUserByIdAsync(id))
            {
                case BusinessLayer.Helpers.ResponseEnum.Ok:
                    return Ok();
                case BusinessLayer.Helpers.ResponseEnum.BadRequest:
                    return BadRequest("User cannot be deleted, reference in orders exists.");
                case BusinessLayer.Helpers.ResponseEnum.NotFound:
                    return NotFound("No user was found.");
                default:
                    return StatusCode(500);
            }
        }
    }
}