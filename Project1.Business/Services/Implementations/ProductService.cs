using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Project1.Business.Dtos;
using Project1.Business.Dtos.ProductDtos;
using Project1.Business.Exceptions;
using Project1.Business.Services.Abstracrtions;
using Project1.Core.Entities;
using Project1.DataAcces.Repositories.Abstractions;
using Project1.DataAcces.Repositories.Abstractions.Generic;

namespace Project1.Business.Services.Implementations
{
    internal class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task CreateAsync(ProductCreateDto dto)
        {
            var product = _mapper.Map<Product>(dto);

            await _repository.AddAsync(product);

            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var product =await _repository.GetByIdAsync(id);

            if(product is null)
            {
                throw new NotFoundException();
            }
            
            _repository.Delete(product);
            await _repository.SaveChangesAsync();
        }

        public async Task<List<ProductGetDto>> GetAllAsync()
        {
            var products= await _repository.GetAll().Include(x=>x.Category).ToListAsync();

            var dto=_mapper.Map<List<ProductGetDto>>(products);

            return dto;
        }

        public async Task<ProductGetDto> GetByIdAsync(Guid id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product is null)
            {
                throw new NotFoundException();
            }

            var dto = _mapper.Map<ProductGetDto>(product);
            return dto;
        }

        public async Task UpdateAsync(ProductUpdateDto dto)
        {
            var product=await _repository.GetByIdAsync(dto.Id);

            if(product is null)
            {
                throw new NotFoundException();
            }
            product = _mapper.Map(dto, product);

            _repository.Update(product);
            await _repository.SaveChangesAsync();
        }

    }
}
