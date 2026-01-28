using System;
using System.Collections.Generic;
using System.Text;
using Project1.Business.Dtos;
using Project1.Business.Dtos.ProductDtos;

namespace Project1.Business.Services.Abstracrtions
{
    public interface IProductService
    {
        Task CreateAsync(ProductCreateDto dto);
        Task UpdateAsync(ProductUpdateDto dto);
        Task DeleteAsync(Guid id);
        Task <ProductGetDto> GetByIdAsync(Guid id);
        Task <List<ProductGetDto>> GetAllAsync();

    }
}
