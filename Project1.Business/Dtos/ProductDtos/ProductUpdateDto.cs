using System;
using System.Collections.Generic;
using System.Text;

namespace Project1.Business.Dtos.ProductDtos
{
    public class ProductUpdateDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImagePath { get; set; }=string.Empty;
        public decimal Price { get; set; }
        public Guid CategoryId { get; set; }
    }
}
