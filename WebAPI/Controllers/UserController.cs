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
            return Ok(users.Select(a => new
            {
                UserId = a.Id,
                UserUsername = a.Username,
                Password = a.Password,
                UserDateOfCreation = a.Created,
            }));
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var users = await _dBContext.Users
                .Where(u => u.Id == id)
                .ToListAsync();
            return Ok(users.Select(a => new
            {
                UserId = a.Id,
                UserUsername = a.Username,
                Password = a.Password,
                UserDateOfCreation = a.Created,
            }));
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> Create(UserDTO model)
        {
            var user = MapToUser(model);

            _dBContext.Users.Add(user);
            await _dBContext.SaveChangesAsync();

            return base.Ok(MapToUserDTO(user));
        }

        [HttpPatch]
        [Route("{id}/update")]
        public async Task<IActionResult> Update([BindRequired] int userId, UserDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _dBContext.Users
                .Where(a => a.Id == userId)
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
        public async Task<IActionResult> Delete([BindRequired] int userId)
        {
            var user = await _dBContext.Users
                .Where(a => a.Id == userId)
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

        private static User MapToUser(UserDTO model)
        {
            return new User
            {
                Username = model.Username,
                Password = model.Password,
            };
        }

        private static UserDTO MapToUserDTO(User user)
        {
            return new UserDTO
            {
                Username = user.Username,
                Password = user.Password,
            };
        }
    }
}