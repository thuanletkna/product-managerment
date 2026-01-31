using AutoMapper;
using ProductManagement.Core.Domain.Entities;

namespace ProductManagement.Core.Models.Categories
{
    public class CategoryAutoMapperProfile : Profile
    {
        public CategoryAutoMapperProfile()
        {
            CreateMap<Category, CategoryDto>();
            CreateMap<CreateUpdateCategoryDto, Category>();
        }
    }
}
