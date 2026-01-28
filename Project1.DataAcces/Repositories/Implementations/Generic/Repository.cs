using System;
using System.Collections.Generic;
using System.Text;
using Project1.Core.Entities.Common;
using Project1.DataAcces.Contexts;
using Project1.DataAcces.Repositories.Abstractions.Generic;

namespace Project1.DataAcces.Repositories.Implementations.Generic
{
    internal class Repository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly AppDbContext _context;

        public Repository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }

        public IQueryable<T> GetAll(T entity)
        {
            return _context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            var result=await _context.Set<T>().FindAsync(id);
            return result;
        }

        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
        }

        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        
    }
}
