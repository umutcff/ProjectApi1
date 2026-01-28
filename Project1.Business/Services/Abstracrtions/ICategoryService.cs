using System;
using System.Collections.Generic;
using System.Text;
using Project1.Business.Dtos;
using Project1.Business.Dtos.CategoryDtos;
using Project1.Business.Dtos.ProductDtos;

namespace Project1.Business.Services.Abstracrtions
{
    internal interface ICategoryService
    {
        Task CreateAsync(CategoryCreateDto dto);
        Task UpdateAsync(CategoryUpdateDto dto);
        Task DeleteAsync(Guid id);
        Task<CategoryGetDto> GetByIdAsync(Guid id);
        Task<List<CategoryGetDto>> GetAllAsync();
    }
}
