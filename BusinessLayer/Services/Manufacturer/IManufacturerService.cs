using BusinessLayer.DTOs;
using BusinessLayer.Helpers;

namespace BusinessLayer.Services
{
    public interface IManufacturerService : IBaseService
    {
        public Task<List<ManufacturerDTO>> GetManufacturersAsync(int[]? manufacturerIds = null);

        public Task<List<ManufacturerDTO>> GetManufacturersByNameAsync(string manufacturerName, int resultLimit);

        public Task<ManufacturerDTO?> GetManufacturerAsync(int manufacturerId);

        public Task<ManufacturerDTO?> CreateManufacturerAsync(ManufacturerRequestDTO manufacturerDTO);

        public Task<ManufacturerDTO?> UpdateManufacturerAsync(int id, ManufacturerRequestDTO manufacturerDTO);

        public Task<ResponseEnum> DeleteManufacturerByIdAsync(int manufacturerId);
    }
}
