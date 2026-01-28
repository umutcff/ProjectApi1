using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Project1.Business.Dtos;
using Project1.Business.Dtos.ProductDtos;
using Project1.Core.Entities;

namespace Project1.Business.Profiles
{
    internal class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductGetDto>()
                .ForMember(x => x.CategoryName, x => x.MapFrom(x => x.Category.Name))
                .ReverseMap();

            CreateMap<Product, ProductCreateDto>().ReverseMap();
            CreateMap<Product, ProductUpdateDto>().ReverseMap();
        }
    }
}
