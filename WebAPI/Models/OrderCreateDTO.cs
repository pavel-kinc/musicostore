using DataAccessLayer.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models
{
    public class OrderCreateDTO
    {
        public int UserId { get; set; }
    }
}
