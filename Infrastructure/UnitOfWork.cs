using Infrastructure.Models;
using Infrastructure.Repository;

namespace Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private UserRepository? _userRepository;
        private ManufacturerRepository? _manufacturerRepository;

        public UnitOfWork()
        {
        }

        public IRepository<User> UserRepository => _userRepository ??= new UserRepository("");

        public IRepository<Manufacturer> ManufacturerRepository =>
            _manufacturerRepository ??= new ManufacturerRepository("");

        public void Commit()
        {
            _userRepository?.SaveChanges();
            _manufacturerRepository?.SaveChanges();
        }

        public void Rollback()
        {
            throw new NotImplementedException();
            // No rollback operation will be implemented for this example (it requires a bigger overhead)
        }
    }
}