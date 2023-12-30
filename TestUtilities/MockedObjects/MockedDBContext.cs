using DataAccessLayer.Data;
using DataAccessLayer.Models;
using EntityFrameworkCore.Testing.NSubstitute.Helpers;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TestUtilities.Data;

namespace TestUtilities.MockedObjects
{
    public static class MockedDBContext
    {
        public static string RandomDBName => Guid.NewGuid().ToString();

        public static DbContextOptions<SeminarDbContext> GenerateNewInMemoryDBContextOptons()
        {
            var dbContextOptions = new DbContextOptionsBuilder<SeminarDbContext>()
                .UseInMemoryDatabase(RandomDBName)
                .EnableSensitiveDataLogging()
                .Options;

            return dbContextOptions;
        }

        public static SeminarDbContext CreateFromOptions(DbContextOptions<SeminarDbContext> options)
        {
            var dbContextToMock = new SeminarDbContext(options);

            var dbContext = new MockedDbContextBuilder<SeminarDbContext>()
                .UseDbContext(dbContextToMock)
                .UseConstructorWithParameters(options)
                .MockedDbContext;

            PrepareData(dbContext);

            return dbContext;
        }

        public static void PrepareData(SeminarDbContext dbContext)
        {
            dbContext.Manufacturers.AddRange(TestDataHelper.GetFakeManufacturers());
            dbContext.Categories.AddRange(TestDataHelper.GetFakeCategories());
            dbContext.Orders.AddRange(TestDataHelper.GetFakeOrders());
            dbContext.UserProfiles.AddRange(TestDataHelper.GetFakeUsers());
            dbContext.Products.AddRange(TestDataHelper.GetFakeProducts());
            dbContext.OrderProducts.AddRange(TestDataHelper.GetFakeOrderProducts());
            
            dbContext.SaveChanges();
        }
    }
}
