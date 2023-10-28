using Infrastructure.Models;
using Infrastructure.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public interface IUnitOfWork
    {
        IRepository<User> UserRepository { get; }
        IRepository<Manufacturer> ManufacturerRepository { get; }

        void Commit();
        void Rollback();
    }
}