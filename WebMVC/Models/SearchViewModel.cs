using WebMVC.Models.Manufacturer;

namespace WebMVC.Models
{
    public class SearchViewModel
    {
        //public List<ProductDetailViewModel> Products { get; set; }
        //public List<CategoryDetailViewModel> Categories { get; set; }
        public List<ManufacturerSearchViewModel> Manufacturers { get; set; } = new List<ManufacturerSearchViewModel>();
    }
}
