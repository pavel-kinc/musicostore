using BusinessLayer.DTOs;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using static BusinessLayer.Mapper.DTOMapper;
using static BusinessLayer.Mapper.EntityMapper;
using BusinessLayer.Helpers;

namespace BusinessLayer.Services
{
    public class ManufacturerService : BaseService, IManufacturerService
    {
        private readonly SeminarDbContext _dbContext;
        public ManufacturerService(SeminarDbContext dBContext) : base(dBContext)
        {
            _dbContext = dBContext;
        }

        public async Task<ManufacturerDetailDTO?> GetManufacturerAsync(int manufacturerId, bool hideUnpublished = false)
        {

            var manufacturer = await GetManufacturerEntityAsync(manufacturerId);

            if (manufacturer == null)
            {
                return null;
            }

            return MapToDetailManufacturer(manufacturer);
        }

        public async Task<List<ManufacturerDTO>> GetManufacturersAsync(int[]? manufacturerIds = null)
        {

            IQueryable<Manufacturer> query = _dbContext.Manufacturers;
            var manufacturers = await query
                .Where(a => manufacturerIds == null || manufacturerIds.Contains(a.Id))
                .Select(a => MapToManufacturer(a))
                .ToListAsync();
            return manufacturers;
        }

        public async Task<ManufacturerDTO?> CreateManufacturerAsync(ManufacturerRequestDTO manufacturerDTO)
        {
            var manufacturer = manufacturerDTO.MapToManufacturerEntity(null);

            _dbContext.Manufacturers
                .Add(manufacturer);

            await _dbContext.SaveChangesAsync();

            return MapToManufacturer(manufacturer);
        }

        public async Task<ManufacturerDTO?> UpdateManufacturerAsync(int id, ManufacturerRequestDTO manufacturerDTO)
        {
            var manEntity = await GetManufacturerEntityAsync(id);

            if (manEntity == null)
            {
                return null;
            }

            var manufacturer = manufacturerDTO.MapToManufacturerEntity(manEntity);

            _dbContext.Manufacturers
                .Update(manufacturer);

            await _dbContext.SaveChangesAsync();

            return MapToManufacturer(manufacturer);
        }

        public async Task<ResponseEnum> DeleteManufacturerByIdAsync(int manufacturerId)
        {
            var manufacturer = await _dbContext.Manufacturers
                .AsNoTracking()
                .Where(x => x.Id == manufacturerId)
                .FirstOrDefaultAsync();

            if (manufacturer == null)
            {
                return ResponseEnum.NotFound;
            }

            if (await _dbContext.Products.AnyAsync(p => p.ManufacturerId == manufacturer.Id))
            {

                return ResponseEnum.BadRequest;
            }

            _dbContext.Manufacturers
                .Remove(manufacturer);

            await _dbContext.SaveChangesAsync();
            return ResponseEnum.Ok;
        }

        private async Task<Manufacturer?> GetManufacturerEntityAsync(int manufacturerId, bool hideUnpublished = false)
        {

            var manufacturer = await _dbContext.Manufacturers
                .Include(a => a.Products!.Where(p => !hideUnpublished || p.IsPublished))
                .Where(x => x.Id == manufacturerId)
                .FirstOrDefaultAsync();

            if (manufacturer == null)
            {
                return null;
            }

            return manufacturer;
        }

        public async Task<List<ManufacturerDTO>> GetManufacturersByNameAsync(string manufacturerName, int resultLimit)
        {
            manufacturerName = manufacturerName.ToLower().Trim();

            return await _dbContext.Manufacturers
                .Where(a => a.Name.ToLower().Contains(manufacturerName))
                .Select(a => MapToManufacturer(a))
                .Take(resultLimit)
                .ToListAsync();
        }
    }
}
