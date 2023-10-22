using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
                    Created = new DateTime(2020, 11, 10),
                },

                new User()
                {
                    Id = 2,
                    Username = "Ferko Baklažán",
                    Created = new DateTime(2021, 1, 22),
                },
                new User()
                {
                    Id = 3,
                    Username = "Ignác Petržlen",
                    Created = new DateTime(2022, 7, 15),
                },
                new User()
                {
                    Id = 4,
                    Username = "Gabriel Paradajka",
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
                new ProductCategory()
                {
                    Id = 1,
                    Name = "Microphone",
                    Created = new DateTime(2018, 6, 7),
                },
                new ProductCategory()
                {
                    Id = 2,
                    Name = "DVD",
                    Created = new DateTime(2020, 2, 8),
                },
                new ProductCategory()
                {
                    Id = 3,
                    Name = "Instrument",
                    Created = new DateTime(2014, 8, 4),
                },
                new ProductCategory()
                {
                    Id = 4,
                    Name = "Headphones",
                    Created = new DateTime(2016, 2, 5),
                },
                new ProductCategory()
                {
                    Id = 5,
                    Name = "Vinyl records",
                    Created = new DateTime(2021, 8, 7),
                },
            };
        }

        private static List<Product> PrepareProductModels()
        {
            return new List<Product>()
            {
                new Product()
                {
                    Id = 1,
                    Name = "Shure SM7B Cardioid Dynamic Microphone",
                    Price = 399.0,
                    ProductCategoryId = 1,
                    ManufacturerId = 1,
                },
                new Product()
                {
                    Id = 2,
                    Name = "Led Zeppelin: The Song Remains the Same (Concert DVD)",
                    Price = 14.99,
                    ProductCategoryId = 2,
                    ManufacturerId = 2,
                },
                new Product()
                {
                    Id = 3,
                    Name = "YDP-144 Digital Piano",
                    Price = 799.0,
                    ProductCategoryId = 3,
                    ManufacturerId = 3,
                },
                new Product()
                {
                    Id = 4,
                    Name = "WH-1000XM4 Wireless Noise-Canceling Headphones",
                    Price = 349.99,
                    ProductCategoryId = 4,
                    ManufacturerId = 4,
                },
                new Product()
                {
                    Id = 5,
                    Name = "The Beatles - Abbey Road",
                    Price = 24.99,
                    ProductCategoryId = 5,
                    ManufacturerId = 5,
                },
            };
        }

        private static List<Order> PrepareOrderModels()
        {
            return new List<Order>()
            {
                new Order()
                {
                    Id = 1,
                    UserId = 1,
                    Total = 2,
                },
                new Order()
                {
                    Id = 2,
                    UserId = 1,
                    Total = 199,
                },
                new Order()
                {
                    Id = 3,
                    UserId = 2,
                    Total = 123,
                },
                new Order()
                {
                    Id = 4,
                    UserId = 3,
                    Total = 2549,
                },
                new Order()
                {
                    Id = 5,
                    UserId = 4,
                    Total = 1000789,
                },
            };
        }
    }
}