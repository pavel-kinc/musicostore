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

        public static List<OrderProduct> GetFakeOrderProducts()
        {
            return new List<OrderProduct>()
            {
                new OrderProduct()
                {
                    OrderId = 1,
                    ProductId = 1,
                    Amount = 1,
                    ProductPrice = 1200,
                },
                new OrderProduct()
                {
                    OrderId = 1,
                    ProductId = 2,
                    Amount = 1,
                    ProductPrice = 2499.99,
                },
                new OrderProduct()
                {
                    OrderId = 2,
                    ProductId = 3,
                    Amount = 3,
                    ProductPrice = 1150.0,
                },
                new OrderProduct()
                {
                    OrderId = 3,
                    ProductId = 4,
                    Amount = 1,
                    ProductPrice = 799.99,
                },
                new OrderProduct()
                {
                    OrderId = 3,
                    ProductId = 5,
                    Amount = 4,
                    ProductPrice = 1499.99,
                },
            };
        }

        public static List<Product> GetFakeProducts()
        {
            return new List<Product>()
            {
                new Product()
                {
                    Id = 2,
                    Name = "Fender Stratocaster Electric Guitar",
                    Price = 1200.0,
                    Stock = 5,
                    ManufacturerId = 1, // Fender
                    IsPublished = true,
                    Description =
                        "A classic electric guitar known for its rich tone and versatility in various music genres.",
                },
                new Product()
                {
                    Id = 3,
                    Name = "Gibson Les Paul Classic",
                    Price = 2499.99,
                    Stock = 2,
                    ManufacturerId = 2, // Gibson
                    IsPublished = true,
                    Description = "Iconic guitar with a timeless design and exceptional sound quality.",
                },
                new Product()
                {
                    Id = 4,
                    Name = "Roland RD-88 Stage Piano",
                    Price = 1150.0,
                    Stock = 3,
                    ManufacturerId = 3, // Roland
                    IsPublished = true,
                    Description = "Portable stage piano with exceptional performance and professional sound.",
                },
                new Product()
                {
                    Id = 5,
                    Name = "Cassio Roadshow 5-Piece Drum Set",
                    Price = 799.99,
                    Stock = 4,
                    ManufacturerId = 5, // Cassio
                    IsPublished = true,
                    Description =
                        "Complete 5-piece drum set for aspiring drummers and professionals alike, offering robust sound and durability.",
                },
                new Product()
                {
                    Id = 6,
                    Name = "Gibson SG Standard Electric Guitar",
                    Price = 1499.99,
                    Stock = 5,
                    ManufacturerId = 2, // Gibson
                    IsPublished = false,
                    Description = "A legendary guitar known for its distinctive sound and sleek, angular body shape.",
                },
                new Product()
                {
                    Id = 7,
                    Name = "Casio Privia PX-S3000 Digital Piano",
                    Price = 899.99,
                    Stock = 5,
                    ManufacturerId = 5, // Casio
                    IsPublished = true,
                    Description =
                        "Slimline design with advanced technology for an authentic piano experience in a digital format.",
                },
            };
        }
    }
}