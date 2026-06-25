using Learn.Domain.Entities;
using Learn.Domain.IRepositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learn.Domain.IRepositories
{
    public interface IUnitOfWork : IDisposable
    {

        IRepository<User> User { get; }
        IRepository<Products> Products { get; }
        int Save();
        Task<int> SaveAsync();
    }
}