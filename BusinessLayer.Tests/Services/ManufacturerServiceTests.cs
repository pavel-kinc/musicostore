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
    }
}
