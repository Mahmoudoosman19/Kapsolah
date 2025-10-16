using Kapsolah.Core.IRepository;
using Kapsolah.Core.Model;
using Kapsolah.Core.Model.Medication;
using Kapsolah.Core.Model.Order_Aggregate;
using Kapsolah.Repository.Data;
using StackExchange.Redis;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapsolah.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        #region fileds
        private readonly KapsolahContext _dbContext;
        private Hashtable _repository;

        #endregion


        #region Ctor
        public UnitOfWork(KapsolahContext dbContext)
        {
            _dbContext = dbContext;
            _repository = new Hashtable();
        }
        #endregion

        #region Methods
        public IGenericRepository<T> Repository<T>() where T : BaseEntity
        {
            var key = typeof(T).Name;
            if (!_repository.ContainsKey(key))
            {
                var repository = new GenericRepository<T>(_dbContext);
                _repository.Add(key, repository);
            }
            return _repository[key] as IGenericRepository<T>;
        }


        public async Task<int> CompleteAsync() => await _dbContext.SaveChangesAsync();

        public async ValueTask DisposeAsync()=> await _dbContext.DisposeAsync();
        
       
        #endregion
    }
}
