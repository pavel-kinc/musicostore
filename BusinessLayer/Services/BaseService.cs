using DataAccessLayer.Data;

namespace BusinessLayer.Services
{
    public class BaseService : IBaseService
    {
        private readonly SeminarDbContext _dBContext;

        public BaseService(SeminarDbContext dBContext)
        {
            _dBContext = dBContext;
        }

        public async Task SaveAsync(bool save)
        {
            if (save)
            {
                await _dBContext.SaveChangesAsync();
            }
        }
    }
}
