using Kapsolah.Core.IRepository;
using Kapsolah.Core.Model;
using Kapsolah.Core.Specifications;
using Kapsolah.Repository.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapsolah.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly KapsolahContext _dbContext;

        public GenericRepository(KapsolahContext context)
        {
            _dbContext = context;
        }
        

        public Task<IReadOnlyList<T>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecifications<T> spec)
        {
            return await ApplySpecs(spec).ToListAsync() ;
        }

        public async Task<T?> GetAsync(int id)
        {
            return await _dbContext.Set<T>().FindAsync(id);
        }

        public async Task<int> GetCount(ISpecifications<T> spec)
        {
            return await ApplySpecs(spec).CountAsync();
        }

        public async Task<T?> GetWithSpecsAsync(ISpecifications<T> spec)
        {
            return await ApplySpecs(spec).FirstOrDefaultAsync();
        }

        public void UpdateAsync(T entity) => _dbContext.Update(entity);
        public async Task AddAsync(T entity) => await _dbContext.AddAsync(entity);

        public void DeleteAsync(T entity) =>
            _dbContext.Remove(entity);

        private IQueryable<T> ApplySpecs(ISpecifications<T> spec)
        {
            return SpecificationEvaluator<T>.GetQuery(_dbContext.Set<T>(), spec);
        }
    }
}
