using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Project1.Business.Dtos.CategoryDtos;
using Project1.Business.Dtos.ProductDtos;
using Project1.Business.Exceptions;
using Project1.Business.Services.Abstracrtions;
using Project1.Core.Entities;
using Project1.DataAcces.Repositories.Abstractions;
using Project1.DataAcces.Repositories.Abstractions.Generic;

namespace Project1.Business.Services.Implementations
{
    internal class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task CreateAsync(CategoryCreateDto dto)
        {
            var product = _mapper.Map<Category>(dto);

            await _repository.AddAsync(product);

            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product is null)
            {
                throw new NotFoundException();
            }

            _repository.Delete(product);
            await _repository.SaveChangesAsync();
        }

        public async Task<List<CategoryGetDto>> GetAllAsync()
        {
            var products = await _repository.GetAll().ToListAsync();

            var dto = _mapper.Map<List<CategoryGetDto>>(products);

            return dto;
        }

        public async Task<CategoryGetDto> GetByIdAsync(Guid id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product is null)
            {
                throw new NotFoundException();
            }

            var dto = _mapper.Map<CategoryGetDto>(product);

            return dto;
        }

        public async Task UpdateAsync(CategoryUpdateDto dto)
        {
            var product = await _repository.GetByIdAsync(dto.Id);
            if (product == null)
            {
                throw new NotFoundException();
            }

            product=_mapper.Map(dto, product);

            _repository.Update(product);
            await _repository.SaveChangesAsync();
        }
    }
}
