using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebMVC.Models.Manufacturer;

public class ManufacturerUpdateViewModel
{
    public int ManufacturerId { get; set; }

    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; }
}