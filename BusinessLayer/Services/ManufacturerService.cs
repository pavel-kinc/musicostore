using BusinessLayer.DTOs;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services
{
    public class ManufacturerService : BaseService, IManufacturerService
    {
        private readonly SeminarDbContext _dBContext;
        public ManufacturerService(SeminarDbContext dBContext) : base(dBContext)
        {
            _dBContext = dBContext;
        }

        public Task<bool> DoesManufacturerExistAsync(int manufacturerId)
        {
            throw new NotImplementedException();
        }

        public Task<ManufacturerDTO> GetManufacturerAsync(int? manufacturerId = null)
        {
            throw new NotImplementedException();
        }

        public Task<List<ManufacturerDTO>> GetManufacturersAsync(int[]? manufacturerIds = null)
        {
            throw new NotImplementedException();
        }

        public Task<ManufacturerDTO?> CreateManufacturerAsync(ManufacturerDTO manufacturerDTO, bool save = true)
        {
            throw new NotImplementedException();
        }

        public Task<ManufacturerDTO?> UpdateManufacturerAsync(ManufacturerDTO manufacturerDTO, bool save = true)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteManufacturerByIdAsync(int manufacturerId, bool save = true)
        {
            throw new NotImplementedException();
        }
    }
}
