using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using BusinessLayer.Services;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using TestUtilities.MockedObjects;

namespace BusinessLayer.Tests.Services
{
    public class ManufacturerServiceTests
    {
        private DbContextOptions<SeminarDbContext> _dbContextOptions;
        private SeminarDbContext _dbContext;
        private IManufacturerService _manufacturerService;            

            public ManufacturerServiceTests()
        {
            _dbContextOptions = MockedDBContext.GenerateNewInMemoryDBContextOptons();
            _dbContext = MockedDBContext.CreateFromOptions(_dbContextOptions);
            _manufacturerService = new ManufacturerService(_dbContext);
        }

        [Fact]
        public async Task CreateManufacturer_ShouldReturnManufacturer()
        {
            string name = "NewOne";
            var manufacturer = new ManufacturerRequestDTO() { Name = name };
            var result = await _manufacturerService.CreateManufacturerAsync(manufacturer);
            
            Assert.NotNull(result);
            Assert.True(result.Name.Equals(name));
        }
        [Fact]
        public async Task GetManufacturer_ShouldReturnManufacturer()
        {
            int manufacturerId = 1;

            var result = await _manufacturerService.GetManufacturerAsync(manufacturerId);
            
            Assert.NotNull(result);
            Assert.True(result.Name.Equals("Fender"));
        }

        [Fact]
        public async Task GetManufacturers_ShouldReturnManufacturerList()
        {
            var result = await _manufacturerService.GetManufacturersAsync(null);
            
            Assert.True(result != null);
            Assert.True(result.Count > 4);
        }

        [Fact]
        public async Task DeleteManufacturer_ShouldDeleteManufacturer()
        {
            var manId = 4;
            var manufacturer = await _dbContext.Manufacturers
                .AsNoTracking()
                .Where(x => x.Id == manId)
                .FirstOrDefaultAsync();

            Assert.NotNull(manufacturer);

            var result = await _manufacturerService.DeleteManufacturerByIdAsync(manId);
            Assert.True(result == ResponseEnum.Ok);

            var manufacturerDeleted = await _dbContext.Manufacturers
                .AsNoTracking()
                .Where(x => x.Id == manId)
                .FirstOrDefaultAsync();
            Assert.Null(manufacturerDeleted);
        }

        [Fact]
        public async Task UpdateManufacturer_ValidId_ShouldReturnUpdatedManufacturer()
        {
            var manId = 4;
            string name = "UpdatedOne";

            Assert.False(await _dbContext.Manufacturers.AnyAsync(a => a.Name.Equals(name)));

            var updatedManufacturer = new ManufacturerRequestDTO() { Name = name };
            var result = await _manufacturerService.UpdateManufacturerAsync(manId,updatedManufacturer);
            
            Assert.NotNull(result);
            Assert.True(result.Name == name);
        }

        [Fact]
        public async Task UpdateManufacturer_InvalidIdShouldReturnNull()
        {
            var manId = 10;
            string name = "UpdatedOne";

            var updatedManufacturer = new ManufacturerRequestDTO() { Name = name };
            var result = await _manufacturerService.UpdateManufacturerAsync(manId,updatedManufacturer);
            Assert.Null(result);
        }
    }
}
