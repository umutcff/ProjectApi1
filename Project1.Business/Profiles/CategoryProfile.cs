using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Project1.Business.Dtos.CategoryDtos;
using Project1.Core.Entities;

namespace Project1.Business.Profiles
{
    internal class CategoryProfile:Profile
    {
        public CategoryProfile()
        {
            CreateMap<Category, CategoryGetDto>().ReverseMap();
            CreateMap<Category, CategoryUpdateDto>().ReverseMap();
            CreateMap<Category,CategoryCreateDto>().ReverseMap();
        }
    }
}
