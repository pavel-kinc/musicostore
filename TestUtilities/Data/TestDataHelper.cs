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
                    Products = new List<Product>()
                    {
                        new Product()
                        {
                            Id = 1,
                            Name = "Shure SM7B Cardioid Dynamic Microphone",
                            Price = 399.0,
                            Stock = 5,
                            ManufacturerId = 1,
                            IsPublished = true,
                            Description =
                                "Professional-grade Shure SM7B microphone for crystal-clear audio recording and broadcasting.",
                        },
                    }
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

        public static List<Order> GetFakeOrders()
        {
            return new List<Order>()
            {
                new Order()
                {
                    Id = 1,
                    UserId = 1,
                },
                new Order()
                {
                    Id = 2,
                    UserId = 1,
                },
                new Order()
                {
                    Id = 3,
                    UserId = 2,
                },
                new Order()
                {
                    Id = 4,
                    UserId = 3,
                },
                new Order()
                {
                    Id = 5,
                    UserId = 3,
                },
                new Order()
                {
                    Id = 6,
                    UserId = 3,
                    OrderProducts = new List<OrderProduct>()
                    {
                        new OrderProduct()
                        {
                            OrderId = 6,
                            ProductId = 3,
                            Amount = 3,
                            ProductPrice = 5.01
                        },
                    }
                },
            };
        }

        public static List<User> GetFakeUsers()
        {
            return new List<User>()
            {
                new()
                {
                    Id = 1,
                    Username = "Thomas Smith",
                    Password = "z1im9zhvAtoRHxsJpwHi",
                    Created = new DateTime(2023, 1, 17),
                },
                new()
                {
                    Id = 2,
                    Username = "EmilyJohnson",
                    Password = "EmJ2023!#45",
                    Created = new DateTime(2023, 5, 23),
                },

                new()
                {
                    Id = 3,
                    Username = "MichaelBrown",
                    Password = "MiBr!67$2023",
                    Created = new DateTime(2023, 12, 24),
                },

                new()
                {
                    Id = 4,
                    Username = "SarahDavis",
                    Password = "SaDa2023&$53",
                    Created = new DateTime(2023, 11, 11),
                },

                new()
                {
                    Id = 5,
                    Username = "KevinMiller",
                    Password = "KeMi#2023!90",
                    Created = new DateTime(2022, 7, 27),
                },
            };
        }
    }
}