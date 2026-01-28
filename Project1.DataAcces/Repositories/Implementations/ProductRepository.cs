using System;
using System.Collections.Generic;
using System.Text;
using Project1.Core.Entities;
using Project1.DataAcces.Contexts;
using Project1.DataAcces.Repositories.Abstractions;
using Project1.DataAcces.Repositories.Implementations.Generic;

namespace Project1.DataAcces.Repositories.Implementations
{
    internal class ProductRepository(AppDbContext _context):Repository<Product>(_context), IProductRepository
    {
    }
}
