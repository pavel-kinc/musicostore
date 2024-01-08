using System.ComponentModel.DataAnnotations;

namespace WebMVC.Models.Manufacturer;

public class ManufacturerCreateViewModel
{
    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; }
}