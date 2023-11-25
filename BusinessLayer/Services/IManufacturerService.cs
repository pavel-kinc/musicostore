using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
