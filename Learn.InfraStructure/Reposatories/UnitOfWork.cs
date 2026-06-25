using Learn.Domain.Entities;
using Learn.Domain.IRepositories;
using Learn.Domain.IRepositories.Base;
using Learn.InfraStructure.Presistance;
using Learn.InfraStructure.Reposatories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learn.InfraStructure.Reposatories
{
    public class UnitOfWork : IUnitOfWork
    {
        private DBContext context;
        public IRepository<User> User { get; private set; }
        public IRepository<Products> Products { get; private set; }

        public UnitOfWork(DBContext context)
        {
            this.context = context;
            User = new Repository<User>(this.context);
            Products = new Repository<Products>(this.context);
        }


        public void Dispose()
        {
            context.Dispose();
        }
        public int Save()
        {
            try
            {
                return context.SaveChanges();
            }
            catch (Exception ex) { return -1; }
        }
        public async Task<int> SaveAsync()
        {
            return await context.SaveChangesAsync();
        }


    }
}
