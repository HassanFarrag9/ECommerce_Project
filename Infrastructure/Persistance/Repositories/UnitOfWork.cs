using DomianLayer.Contracts;
using DomianLayer.Models.ProductModule;
using Persistance.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistance.Repositories
{
    public class UnitOfWork(StoreDbContext _dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> _Repositories = [];
        public IGenericRepository<TEntity, TKey> GeteRepository<TEntity,TKey>() where TEntity : BaseEntity<TKey>
        {
            var TypeName= typeof(TEntity).Name;
            if (_Repositories.ContainsKey(TypeName))
            {
                return (IGenericRepository<TEntity, TKey>)_Repositories[TypeName];
            }
            else
            {
                var Repo=new GenericRepository<TEntity,TKey>(_dbContext);
                _Repositories.Add(TypeName,Repo);
                return Repo;
            }      
        }
        public async Task<int> SaveChangesAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }
    }
}
