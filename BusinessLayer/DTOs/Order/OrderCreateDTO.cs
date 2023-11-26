using DataAccessLayer.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessLayer.DTOs
{
    public class OrderCreateDTO
    {
        public int UserId { get; set; }
    }
}
