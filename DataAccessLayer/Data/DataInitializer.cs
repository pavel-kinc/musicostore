using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using static System.Net.WebRequestMethods;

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
            var categories = PrepareCategoriesModels();
            var orderProducts = PrepareOrderProductModels();
            var categoryProduct = PrepareCategoryProductModels();

            modelBuilder.Entity<User>()
                .HasData(users);

            modelBuilder.Entity<Order>()
                .HasData(orders);

            modelBuilder.Entity<Product>()
                .HasData(products);

            modelBuilder.Entity<Manufacturer>()
                .HasData(manufacturers);

            modelBuilder.Entity<Category>()
                .HasData(categories);

            modelBuilder.Entity<OrderProduct>()
                .HasData(orderProducts);

            modelBuilder.Entity("CategoryProduct")
                .HasData(categoryProduct);
        }

        private static List<User> PrepareUserModels()
        {
            return new List<User>()
            {
                new User()
                {
                    Id = 1,
                    Username = "Jozko Mrkva",
                    Password = "1q2w3e4r",
                    Created = new DateTime(2020, 11, 10),
                    Address = "Václavské náměstí 123, Praha 1",
                },

                new User()
                {
                    Id = 2,
                    Username = "Ferko Baklažán",
                    Password = "qux_KFQ!bdh7wma0hxj",
                    Created = new DateTime(2021, 1, 22),
                    Address = "Karlovo náměstí 456, Brno",
                },
                new User()
                {
                    Id = 3,
                    Username = "Ignác Petržlen",
                    Password = "Summer2023",
                    Created = new DateTime(2022, 7, 15),
                    Address = "Panská ulice 101, Plzeň",
                },
                new User()
                {
                    Id = 4,
                    Username = "Gabriel Paradajka",
                    Password = "ironmaiden",
                    Created = new DateTime(2023, 9, 1),
                    Address = "Husova ulice 202, Liberec",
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

        private static List<Category> PrepareCategoriesModels()
        {
            return new List<Category>()
            {

                new Category()
                {
                    Id = 1,
                    Name = "Microphone",
                    Created = new DateTime(2018, 6, 7),
                },
                new Category()
                {
                    Id = 2,
                    Name = "DVD",
                    Created = new DateTime(2020, 2, 8),
                },
                new Category()
                {
                    Id = 3,
                    Name = "Instrument",
                    Created = new DateTime(2014, 8, 4),
                },
                new Category()
                {
                    Id = 4,
                    Name = "Headphones",
                    Created = new DateTime(2016, 2, 5),
                },
                new Category()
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
                    Stock = 5,
                    ManufacturerId = 1,
                    IsPublished = true,
                    Image = "https://images.pexels.com/photos/11417436/pexels-photo-11417436.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=1",
                    Description = "Professional-grade Shure SM7B microphone for crystal-clear audio recording and broadcasting.",
                    PrimaryCategoryId = 1,
                },
                new Product()
                {
                    Id = 2,
                    Name = "Led Zeppelin: The Song Remains the Same (Concert DVD)",
                    Price = 14.99,
                    Stock = 2,
                    ManufacturerId = 2,
                    IsPublished = true,
                    Image = null,
                    Description = "Led Zeppelin: The Song Remains the Same\" concert DVD captures iconic performances.\r\n\r\n\r\n\r\n\r\n",
                    PrimaryCategoryId = 0,
                },
                new Product()
                {
                    Id = 3,
                    Name = "YDP-144 Digital Piano",
                    Price = 799.0,
                    Stock = 3,
                    ManufacturerId = 3,
                    IsPublished = true,
                    Image = "https://images.pexels.com/photos/8198126/pexels-photo-8198126.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=1",
                    Description = "YDP-144: Yamaha's digital piano offers authentic sound and realistic playing.",
                    PrimaryCategoryId = 0,
                },
                new Product()
                {
                    Id = 4,
                    Name = "WH-1000XM4 Wireless Noise-Canceling Headphones",
                    Price = 349.99,
                    Stock = 4,
                    ManufacturerId = 4,
                    IsPublished = true,
                    Image = "https://images.pexels.com/photos/1649771/pexels-photo-1649771.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=1",
                    Description = "Sony WH-1000XM4 headphones excel with top-tier noise-cancellation and superior audio quality.",
                    PrimaryCategoryId = 0,
                },
                new Product()
                {
                    Id = 5,
                    Name = "The Beatles - Abbey Road",
                    Price = 24.99,
                    Stock = 5,
                    ManufacturerId = 5,
                    Image = "https://upload.wikimedia.org/wikipedia/en/4/42/Beatles_-_Abbey_Road.jpg",
                    IsPublished = true,
                    Description = "The Beatles: Abbey Road legendary album showcases timeless musical brilliance.",
                    PrimaryCategoryId = 0,
                },
                new Product()
                {
                    Id = 6,
                    Name = "AC/DC: Live at Donington",
                    Price = 24.99,
                    Stock = 5,
                    ManufacturerId = 2,
                    Image = "https://scontent.fprg1-1.fna.fbcdn.net/v/t1.6435-9/37100761_1730844163690264_4006513349620662272_n.jpg?_nc_cat=105&ccb=1-7&_nc_sid=be3454&_nc_ohc=_NecKqFONuAAX8A8xA6&_nc_ht=scontent.fprg1-1.fna&oh=00_AfDBsj89eKEgZDxL_JL3JPtg1QvDag7wNxkf-auU4tjY-w&oe=65DB330B",
                    IsPublished = false,
                    Description = "AC/DC: Live at Donington captures the iconic Australian rock band's electrifying performance.",
                    PrimaryCategoryId = 0,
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
                    Status = OrderStatusEnum.Opened
                },
                new Order()
                {
                    Id = 2,
                    UserId = 1,
                    Status = OrderStatusEnum.Opened
                },
                new Order()
                {
                    Id = 3,
                    UserId = 2,
                    Status = OrderStatusEnum.Finished
                },
            };
        }

        private static List<OrderProduct> PrepareOrderProductModels()
        {
            return new List<OrderProduct>
                {
                    new OrderProduct { OrderId = 1, ProductId = 1, Amount = 5, ProductPrice = 399.0, },
                    new OrderProduct { OrderId = 1, ProductId = 2, Amount = 2, ProductPrice = 14.99, },
                    new OrderProduct { OrderId = 2, ProductId = 3, Amount = 3, ProductPrice = 799.0 },
                    new OrderProduct { OrderId = 3, ProductId = 4, Amount = 1, ProductPrice = 349.99, },
                    new OrderProduct { OrderId = 3, ProductId = 5, Amount = 2, ProductPrice = 24.99, },
                    new OrderProduct { OrderId = 3, ProductId = 1, Amount = 5, ProductPrice = 399.0, }
                };
        }

        private static List<object> PrepareCategoryProductModels()
        {
            return new List<object>
                {
                    new { CategoriesId = 1, ProductsId = 1 },
                    new { CategoriesId = 2, ProductsId = 1 },
                    new { CategoriesId = 2, ProductsId = 2 },
                    new { CategoriesId = 3, ProductsId = 3 },
                    new { CategoriesId = 4, ProductsId = 4 },
                    new { CategoriesId = 5, ProductsId = 5 },
                    new { CategoriesId = 2, ProductsId = 6 }
                };
        }
    }
}