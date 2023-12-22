using BusinessLayer.Services;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestUtilities.MockedObjects;

namespace BusinessLayer.Tests.Services
{
    public class UserServiceTests
    {
        private DbContextOptions<SeminarDbContext> _dbContextOptions;
        private SeminarDbContext _dbContext;
        private IUserService _userService;

        public UserServiceTests()
        {
            _dbContextOptions = MockedDBContext.GenerateNewInMemoryDBContextOptons();
            _dbContext = MockedDBContext.CreateFromOptions(_dbContextOptions);
            _userService = new UserService(_dbContext);
        }
    }
}
