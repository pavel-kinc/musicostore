using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Data
{
    public static class DataInitializer
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            var users = PrepareUserModels();
            var orders = PrepareOrderModels();
            var products = PrepareProductModels();
            var manufacturers = PrepareManufacturerModels();
            var productCategories = PrepareProductCategoriesModels();

            modelBuilder.Entity<User>()
                .HasData(users);

            modelBuilder.Entity<Order>()
                .HasData(orders);

            modelBuilder.Entity<Product>()
                .HasData(products);

            modelBuilder.Entity<Manufacturer>()
                .HasData(manufacturers);

            modelBuilder.Entity<ProductCategory>()
                .HasData(productCategories);
        }

        private static List<User> PrepareUserModels()
        {
            return new List<User>()
            {
                new User()
                {
                    Id = 1,
                    Username = "Jozko Mrkva",
                    Password = "1234",
                    Created = new DateTime(2020, 11, 10),
                },

                new User()
                {
                    Id = 2,
                    Username = "Ferko Baklažán",
                    Password = "1234",
                    Created = new DateTime(2021, 1, 22),
                },
                new User()
                {
                    Id = 3,
                    Username = "Ignác Petržlen",
                    Password = "1234",
                    Created = new DateTime(2022, 7, 15),
                },
                new User()
                {
                    Id = 4,
                    Username = "Gabriel Paradajka",
                    Password = "1234",
                    Created = new DateTime(2023, 9, 1),
                },
            };
        }

        private static List<Manufacturer> PrepareManufacturerModels()
        {
            return new List<Manufacturer>()
            {
                new Manufacturer()
                {
                    Id = 1,
                    Name = "Shure",
                    Created = new DateTime(2019, 2, 4),
                },
                new Manufacturer()
                {
                    Id = 2,
                    Name = "DVD Master",
                    Created = new DateTime(2011, 3, 21),
                },
                new Manufacturer()
                {
                    Id = 3,
                    Name = "Yamaha",
                    Created = new DateTime(2014, 7, 14),
                },
                new Manufacturer()
                {
                    Id = 4,
                    Name = "Sony",
                    Created = new DateTime(2019, 3, 27),
                },
                new Manufacturer()
                {
                    Id = 5,
                    Name = "Vinyl LP",
                    Created = new DateTime(2022, 8, 15),
                },
            };
        }

        private static List<ProductCategory> PrepareProductCategoriesModels()
        {
            return new List<ProductCategory>()
            {
            };
        }

        private static List<Product> PrepareProductModels()
        {
            return new List<Product>()
            {
            };
        }

        private static List<Order> PrepareOrderModels()
        {
            return new List<Order>()
            {
            };
        }
    }
}