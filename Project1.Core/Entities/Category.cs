using System;
using System.Collections.Generic;
using System.Text;
using Project1.Core.Entities.Common;

namespace Project1.Core.Entities
{
    public class Category:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<Product>? Products { get; set; }
    }
}
