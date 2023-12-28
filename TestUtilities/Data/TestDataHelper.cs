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

        public static List<Category> GetFakeCategories()
        {
            return new List<Category>()
            {

                new ()
                {
                    Id = 1,
                    Name = "Microphone",
                    Created = new DateTime(2018, 6, 7),
                },
                new ()
                {
                    Id = 2,
                    Name = "DVD",
                    Created = new DateTime(2020, 2, 8),
                },
                new ()
                {
                    Id = 3,
                    Name = "Instrument",
                    Created = new DateTime(2014, 8, 4),
                },
                new ()
                {
                    Id = 4,
                    Name = "Headphones",
                    Created = new DateTime(2016, 2, 5),
                },
                new ()
                {
                    Id = 5,
                    Name = "Vinyl records",
                    Created = new DateTime(2021, 8, 7),
                },
            };
        }

        public static List<Product> GetFakeProducts()
        {
            return new List<Product>()
            {
                new()
                {
                    Id = 1,
                    Name = "Fender Stratocaster Electric Guitar",
                    Price = 1200.0,
                    Stock = 5,
                    ManufacturerId = 1, // Fender
                    IsPublished = true,
                    Description = "A classic electric guitar known for its rich tone and versatility in various music genres.",
                },
                new()
                {
                    Id = 2,
                    Name = "Gibson Les Paul Classic",
                    Price = 2499.99,
                    Stock = 2,
                    ManufacturerId = 2, // Gibson
                    IsPublished = true,
                    Description = "Iconic guitar with a timeless design and exceptional sound quality.",
                },
                new()
                {
                    Id = 3,
                    Name = "Roland RD-88 Stage Piano",
                    Price = 1150.0,
                    Stock = 3,
                    ManufacturerId = 3, // Roland
                    IsPublished = true,
                    Description = "Portable stage piano with exceptional performance and professional sound.",
                },
                new()
                {
                    Id = 4,
                    Name = "Pearl Roadshow 5-Piece Drum Set",
                    Price = 799.99,
                    Stock = 4,
                    ManufacturerId = 4, // Pearl
                    IsPublished = true,
                    Description = "Complete 5-piece drum set for aspiring drummers and professionals alike, offering robust sound and durability.",
                },
                new()
                {
                    Id = 5,
                    Name = "Gibson SG Standard Electric Guitar",
                    Price = 1499.99,
                    Stock = 5,
                    ManufacturerId = 2, // Gibson
                    IsPublished = false,
                    Description = "A legendary guitar known for its distinctive sound and sleek, angular body shape.",
                },
                new()
                {
                    Id = 6,
                    Name = "Casio Privia PX-S3000 Digital Piano",
                    Price = 899.99,
                    Stock = 5,
                    ManufacturerId = 5, // Casio
                    IsPublished = true,
                    Description = "Slimline design with advanced technology for an authentic piano experience in a digital format.",
                },
            };
        }
    }
}