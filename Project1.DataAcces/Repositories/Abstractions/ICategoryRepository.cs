using System;
using System.Collections.Generic;
using System.Text;
using Project1.Core.Entities;
using Project1.DataAcces.Repositories.Abstractions.Generic;

namespace Project1.DataAcces.Repositories.Abstractions
{
    public interface ICategoryRepository:IRepository<Category>
    {
    }
}
