using UESAN.Ecommerce.CORE.Core.DTOs;
using UESAN.Ecommerce.CORE.Core.Entities;
using UESAN.Ecommerce.CORE.Core.Interfaces;

namespace UESAN.Ecommerce.CORE.Core.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<ProductListDTO>> GetProducts()
        {
            var products = await _productRepository.GetProducts();
            var productDTOs = new List<ProductListDTO>();

            foreach (var product in products)
            {
                var dto = new ProductListDTO
                {
                    Id = product.Id,
                    Description = product.Description,
                    ImageUrl = product.ImageUrl,
                    Price = product.Price,
                    Stock = product.Stock,
                    Discount = product.Discount,
                    Category = product.Category == null ? null : new CategoryListDTO {
                        Id = product.Category.Id,
                        Description = product.Category.Description
                    }
                };
                productDTOs.Add(dto);
            }

            return productDTOs;
        }

        public async Task<ProductListDTO> GetProductById(int id)
        {
            var product = await _productRepository.GetProductById(id);
            if (product == null)
                return null;

            var dto = new ProductListDTO
            {
                Id = product.Id,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                Price = product.Price,
                Stock = product.Stock,
                Discount = product.Discount,
                Category = product.Category == null ? null : new CategoryListDTO {
                    Id = product.Category.Id,
                    Description = product.Category.Description
                }
            };
            return dto;
        }

        public async Task<int> InsertProduct(ProductCreateDTO productCreateDTO)
        {
            var product = new Product
            {
                Description = productCreateDTO.Description,
                ImageUrl = productCreateDTO.ImageUrl,
                Stock = productCreateDTO.Stock,
                Price = productCreateDTO.Price,
                Discount = productCreateDTO.Discount,
                CategoryId = productCreateDTO.CategoryId,
                IsActive = true
            };

            var newId = await _productRepository.InsertProduct(product);
            return newId;
        }

        public async Task UpdateProduct(ProductListDTO productListDTO)
        {
            var product = new Product
            {
                Id = productListDTO.Id,
                Description = productListDTO.Description,
                ImageUrl = productListDTO.ImageUrl,
                Price = productListDTO.Price,
                Stock = productListDTO.Stock,
                Discount = productListDTO.Discount,
                CategoryId = productListDTO.Category?.Id
            };

            await _productRepository.UpdateProduct(product);
        }

        public async Task DeleteProduct(int id)
        {
            await _productRepository.DeleteProduct(id);
        }
    }
}
