using DataAccessLayer.Models;
using WebAPI.Models;

namespace WebAPI.Helpers
{
    public static class DTOMapper
    {
        public static CategoryDTO MapToCategory(Category a)
        {
            return new CategoryDTO
            {
                Id = a.Id,
                Name = a.Name,
            };
        }
    }
}
