using DataAccessLayer.Models;
using WebAPI.Models;

namespace WebAPI.Helpers
{
    public static class DTOMapper
    {
        public static UserResponseDTO MapToUserResponseDTO(User user)
        {
            return new UserResponseDTO
            {
                Id = user.Id,
                Username = user.Username,
            };
        }
    }
}
