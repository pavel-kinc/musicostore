using BusinessLayer.DTOs;
using BusinessLayer.Helpers;

namespace BusinessLayer.Services
{
    public interface IManufacturerService : IBaseService
    {
        public Task<List<ManufacturerDTO>> GetManufacturersAsync(int[]? manufacturerIds = null);

        public Task<ManufacturerDTO?> GetManufacturerAsync(int manufacturerId);

        public Task<ManufacturerDTO?> CreateManufacturerAsync(ManufacturerDTO manufacturerDTO);

        public Task<ManufacturerDTO?> UpdateManufacturerAsync(ManufacturerDTO manufacturerDTO);

        public Task<ResponseEnum> DeleteManufacturerByIdAsync(int manufacturerId);
    }
}
