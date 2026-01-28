using System;
using System.Collections.Generic;
using System.Text;

namespace Project1.Business.Dtos.CategoryDtos
{
    public class CategoryUpdateDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

    }
}
