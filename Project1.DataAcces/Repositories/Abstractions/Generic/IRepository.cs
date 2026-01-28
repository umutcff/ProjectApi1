using System;
using System.Collections.Generic;
using System.Text;
using Project1.Core.Entities.Common;

namespace Project1.DataAcces.Repositories.Abstractions.Generic
{
    public interface IRepository<T> where T:BaseEntity
    {
        IQueryable<T> GetAll();
        Task<T?> GetByIdAsync(Guid id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task<int> SaveChangesAsync();

    }
}
