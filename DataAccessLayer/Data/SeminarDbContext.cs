using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Data
{
    public class SeminarDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<Category> Categories { get; set; }

        public SeminarDbContext(DbContextOptions<SeminarDbContext> options) : base(options)
        {
        }

        // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        // {
        //     var folder = Environment.SpecialFolder.LocalApplicationData;
        //     var dbPath = Path.Join(Environment.GetFolderPath(folder), "musico_store.db");
        //
        //     optionsBuilder
        //         .UseSqlite($"Data Source={dbPath}")
        //         .LogTo(s => System.Diagnostics.Debug.WriteLine(s))
        //         .UseLazyLoadingProxies()
        //         ;
        // }

        // https://docs.microsoft.com/en-us/ef/core/modeling/
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Setup the delete method for all of the entities using reflexion
            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.SetNull;
            }

            /* one-to-many relationship */

            modelBuilder.Entity<Order>()
                .HasOne(order => order.User)
                .WithMany(user => user.Orders)
                .HasForeignKey(order => order.UserId);

            modelBuilder.Entity<Product>()
                .HasOne(order => order.Manufacturer)
                .WithMany(manufacturer => manufacturer.Products)
                .HasForeignKey(product => product.ManufacturerId);

            /* many-to-many relationship
             * https://learn.microsoft.com/en-us/ef/core/modeling/relationships/many-to-many
             */

            modelBuilder.Entity<Order>()
                .HasMany(order => order.Products)
                .WithMany(product => product.Orders)
                .UsingEntity<OrderProduct>()
                /*.HasData(
                    new { OrderId = 1, ProductId = 1, Amount = 5 },
                    new { OrderId = 1, ProductId = 2, Amount = 2 },
                    new { OrderId = 2, ProductId = 3, Amount = 3 },
                    new { OrderId = 3, ProductId = 4, Amount = 1 },
                    new { OrderId = 3, ProductId = 5, Amount = 2 },
                    new { OrderId = 3, ProductId = 1, Amount = 5 }
                 )*/;

            modelBuilder.Entity<Product>()
                .HasMany(product => product.ProductCategories)
                .WithMany(productCategory => productCategory.Products)
                .UsingEntity(j => j.ToTable("CategoryProduct")
                /*.HasData(
                    new { ProductId = 1, CategoryId = 1 },
                    new { ProductId = 1, CategoryId = 2 },
                    new { ProductId = 1, CategoryId = 3 },
                    new { ProductId = 2, CategoryId = 2 },
                    new { ProductId = 3, CategoryId = 3 },
                    new { ProductId = 4, CategoryId = 4 },
                    new { ProductId = 5, CategoryId = 4 }

                 )*/);

            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }


            modelBuilder.Seed();

            base.OnModelCreating(modelBuilder);
        }
    }
}