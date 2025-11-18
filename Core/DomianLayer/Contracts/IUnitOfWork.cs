using DomianLayer.Models.ProductModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomianLayer.Contracts
{
    public  interface IUnitOfWork
    {
        public IGenericRepository<TEntity, TKey> GeteRepository<TEntity, TKey>()where TEntity:BaseEntity<TKey>; 
        public Task<int> SaveChangesAsync();
    }
}
