using WebMVC.Models.Category;
using WebMVC.Models.Manufacturer;

namespace WebMVC.Models
{
    public class SearchViewModel
    {
        // public List<ProductSearchViewModel> Products { get; set; } = new List<ProductSearchViewModel>();
        public List<CategorySearchViewModel> Categories { get; set; } = new List<CategorySearchViewModel>();
        public List<ManufacturerSearchViewModel> Manufacturers { get; set; } = new List<ManufacturerSearchViewModel>();
    }
}