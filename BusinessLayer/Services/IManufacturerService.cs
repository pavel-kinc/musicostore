using BusinessLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services
{
    public interface IManufacturerService : IBaseService
    {
        public Task<bool> DoesManufacturerExistAsync(int manufacturerId);

        public Task<List<ManufacturerDTO>> GetManufacturersAsync(int[]? manufacturerIds = null);

        public Task<ManufacturerDTO> GetManufacturerAsync(int? manufacturerId = null);

        public Task<ManufacturerDTO?> CreateManufacturerAsync(ManufacturerDTO manufacturerDTO, bool save = true);

        public Task<ManufacturerDTO?> UpdateManufacturerAsync(ManufacturerDTO manufacturerDTO, bool save = true);

        public Task<bool> DeleteManufacturerByIdAsync(int manufacturerId, bool save = true);
    }
}
