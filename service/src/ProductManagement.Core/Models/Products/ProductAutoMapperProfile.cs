using AutoMapper;
using ProductManagement.Core.Domain.Entities;
using ProductManagement.Core.Models.Categories;

namespace ProductManagement.Core.Models.Products
{
    public class ProductAutoMapperProfile : Profile
    {
        public ProductAutoMapperProfile()
        {
            CreateMap<Product, ProductDto>();
            CreateMap<CreateUpdateProductDto, Product>();

            CreateMap<CreateUpdateProductVariantDto, ProductVariant>();
            CreateMap<CreateUpdateProductVariantOptionDto, ProductVariantOption>();
            CreateMap<CreateUpdateInventoryDto, Inventory>();
            CreateMap<CreateUpdateProductAttributeDto, ProductAttribute>();
            
            // entity -> dto
            CreateMap<ProductVariant, ProductVariantDto>();
            CreateMap<ProductVariantOption, ProductVariantOptionDto>();
            CreateMap<ProductAttribute, ProductAttributeDto>();
            CreateMap<Inventory, InventoryDto>();
            CreateMap<Product, ProductDto>();
            CreateMap<Category, CategoryDto>();
        }
    }
}
