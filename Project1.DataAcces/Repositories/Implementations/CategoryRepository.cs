using System;
using System.Collections.Generic;
using System.Text;
using Project1.Core.Entities;
using Project1.DataAcces.Contexts;
using Project1.DataAcces.Repositories.Abstractions;
using Project1.DataAcces.Repositories.Implementations.Generic;

namespace Project1.DataAcces.Repositories.Implementations
{
    internal class CategoryRepository(AppDbContext _context) : Repository<Category>(_context), ICategoryRepository
    {
    }
}
