using DataAccessLayer.Models;

namespace TestUtilities.Data
{
    public static class TestDataHelper
    {
        public static List<Manufacturer> GetFakeManufacturers()
        {
            return new List<Manufacturer>()
            {
                new Manufacturer()
                {
                    Id = 1,
                    Name = "Fender",
                    Created = new DateTime(2023, 2, 4),
                },
                new Manufacturer()
                {
                    Id = 2,
                    Name = "Gibson",
                    Created = new DateTime(2023, 3, 21),
                },
                new Manufacturer()
                {
                    Id = 3,
                    Name = "Roland",
                    Created = new DateTime(2023, 7, 14),
                },
                new Manufacturer()
                {
                    Id = 4,
                    Name = "Pearl",
                    Created = new DateTime(2023, 3, 27),
                },
                new Manufacturer()
                {
                    Id = 5,
                    Name = "Casio",
                    Created = new DateTime(2023, 8, 15),
                },
            };
        }
        
        public static List<Category> GetFakeCategories()
        {
            return new List<Category>()
            {
                new Category()
                {
                    Id = 1,
                    Name = "Instruments",
                    Created = new DateTime(2023, 2, 4),
                },
                new Category()
                {
                    Id = 2,
                    Name = "Accessories",
                    Created = new DateTime(2023, 3, 21),
                },
                new Category()
                {
                    Id = 3,
                    Name = "Audio Equipment",
                    Created = new DateTime(2023, 7, 14),
                },
                new Category()
                {
                    Id = 4,
                    Name = "Music & Books",
                    Created = new DateTime(2023, 3, 27),
                },
                new Category()
                {
                    Id = 5,
                    Name = "DJ equipment",
                    Created = new DateTime(2023, 8, 15),
                },
            };
        }
    }
}