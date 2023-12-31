using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Data
{
    public class SeminarDbContext : IdentityDbContext
    {
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<OrderProduct> OrderProducts { get; set; }
        public virtual DbSet<Manufacturer> Manufacturers { get; set; }
        public virtual DbSet<Category> Categories { get; set; }

        public virtual DbSet<LocalIdentityUser> IdentityUsers { get; set; }

        public SeminarDbContext(DbContextOptions<SeminarDbContext> options) : base(options)
        {
        }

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

            modelBuilder.Entity<OrderProduct>()
                .HasKey(op => new { op.OrderId, op.ProductId });

            modelBuilder.Entity<OrderProduct>()
                .HasOne(op => op.Order)
                .WithMany(o => o.OrderProducts)
                .HasForeignKey(op => op.OrderId);

            modelBuilder.Entity<OrderProduct>()
                .HasOne(op => op.Product)
                .WithMany(p => p.OrderProducts)
                .HasForeignKey(op => op.ProductId);

            modelBuilder.Entity<Order>()
                .HasMany(order => order.Products)
                .WithMany(product => product.Orders)
                .UsingEntity<OrderProduct>();

            modelBuilder.Entity<Product>()
                .HasMany(product => product.Categories)
                .WithMany(productCategory => productCategory.Products)
                .UsingEntity(j => j.ToTable("CategoryProduct")
                .HasData(
                    new { CategoriesId = 1, ProductsId = 1 },
                    new { CategoriesId = 2, ProductsId = 2 },
                    new { CategoriesId = 3, ProductsId = 3 },
                    new { CategoriesId = 4, ProductsId = 4 },
                    new { CategoriesId = 5, ProductsId = 5 },
                    new { CategoriesId = 2, ProductsId = 6 }
                 ));

            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }


            modelBuilder.Seed();

            base.OnModelCreating(modelBuilder);
        }
    }
}