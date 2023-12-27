using BusinessLayer.DTOs;
using BusinessLayer.Mapper;
using BusinessLayer.Services;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestUtilities.Data;
using TestUtilities.MockedObjects;
using static System.Formats.Asn1.AsnWriter;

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
            var manufacturer = new ManufacturerDTO() { Name = name };
            var result = await _manufacturerService.CreateManufacturerAsync(manufacturer);

            // Assert

            Assert.True(result!=null);
            Assert.True(result.Name.Equals(name));
        }
        [Fact]
        public async Task GetManufacturer_ShouldReturnTrue()
        {
            int manufacturerId = 1;

            var result = await _manufacturerService.GetManufacturerAsync(manufacturerId);

            // Assert

            Assert.True(result != null);
            Assert.True(result.Name.Equals("Fender"));
        }

        [Fact]
        public async Task GetManufacturers_ShouldReturnList()
        {
            var result = await _manufacturerService.GetManufacturersAsync(null);

            // Assert

            Assert.True(result != null);
            Assert.True(result.Count > 4);
        }

        [Fact]
        public async Task DeleteManufacturer_ShouldReturnTrue()
        {
            var man_id = 4;
            var manufacturer = await _dbContext.Manufacturers
                .AsNoTracking()
                .Where(x => x.Id == man_id)
                .FirstOrDefaultAsync();

            Assert.True(manufacturer != null);

            var result = await _manufacturerService.DeleteManufacturerByIdAsync(man_id);
            Assert.True(result == Helpers.ResponseEnum.Ok);

            var manufacturer_deleted = await _dbContext.Manufacturers
                .AsNoTracking()
                .Where(x => x.Id == man_id)
                .FirstOrDefaultAsync();
            Assert.True(manufacturer_deleted == null);
        }

        [Fact]
        public async Task UpdateManufacturer_InvalidId()
        {
            var man_id = 10;
            string name = "UpdatedOne";

            var updated_manufacturer = new ManufacturerDTO() { Id = man_id, Name = name };
            var result = await _manufacturerService.UpdateManufacturerAsync(updated_manufacturer);
            Assert.True(result == null);

        }
    }
}
