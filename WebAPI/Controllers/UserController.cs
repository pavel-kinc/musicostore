using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : Controller
    {
        private readonly SeminarDbContext _dBContext;

        public UserController(SeminarDbContext dBContext)
        {
            _dBContext = dBContext;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> Read()
        {
            var users = await _dBContext.Users.ToListAsync();

            if (users == null)
            {
                return NotFound();
            }

            List<UserResponseDTO> userResponseDtos = users.Select(user => MapToUserResponseDTO(user)).ToList();

            return Ok(userResponseDtos);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _dBContext.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            UserResponseDTO userResponseDto = MapToUserResponseDTO(user);
            return Ok(userResponseDto);
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> Create(UserPasswordDTO model)
        {
            var user = MapToUser(model);

            _dBContext.Users.Add(user);
            await _dBContext.SaveChangesAsync();

            return base.Ok(MapToUserResponseDTO(user));
        }

        [HttpPatch]
        [Route("{id}/update")]
        public async Task<IActionResult> Update([BindRequired] int id, UserPasswordDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _dBContext.Users
                .Where(a => a.Id == id)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return BadRequest();
            }

            user.Username = model.Username;
            user.Password = model.Password;

            _dBContext.Users
                .Update(user);

            await _dBContext.SaveChangesAsync();

            return Ok(user);
        }

        [HttpDelete]
        [Route("{id}/delete")]
        public async Task<IActionResult> Delete([BindRequired] int id)
        {
            var user = await _dBContext.Users
                .Where(a => a.Id == id)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return BadRequest();
            }

            // you can also delete some related data here.
            _dBContext.Users.Remove(user);
            await _dBContext.SaveChangesAsync();
            return Ok();
        }

        private static User MapToUser(UserPasswordDTO model)
        {
            return new User
            {
                Username = model.Username,
                Password = model.Password,
            };
        }

        private static UserResponseDTO MapToUserResponseDTO(User user)
        {
            return new UserResponseDTO
            {
                Id = user.Id,
                Username = user.Username,
            };
        }
    }
}