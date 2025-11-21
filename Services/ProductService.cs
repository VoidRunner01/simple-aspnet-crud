using simple_aspnet_crud.Data.Interfaces;
using simple_aspnet_crud.Models;
using simple_aspnet_crud.Services.Interfaces;

namespace simple_aspnet_crud.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _productRepository.GetAllAsync();
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid product ID");

            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
                throw new KeyNotFoundException($"Product with ID {id} not found");

            return product;
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("Product name is required");

            if (product.Price <= 0)
                throw new ArgumentException("Product price must be greater than 0");

            return await _productRepository.CreateAsync(product);
        }

        public async Task<Product> UpdateProductAsync(int id, Product product)
        {
            if (id != product.Id)
                throw new ArgumentException("ID mismatch");

            if (!await _productRepository.ExistsAsync(id))
                throw new KeyNotFoundException($"Product with ID {id} not found");

            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("Product name is required");

            if (product.Price <= 0)
                throw new ArgumentException("Product price must be greater than 0");

            return await _productRepository.UpdateAsync(product);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid product ID");

            if (!await _productRepository.ExistsAsync(id))
                throw new KeyNotFoundException($"Product with ID {id} not found");

            return await _productRepository.DeleteAsync(id);
        }

        public async Task<bool> ProductExistsAsync(int id)
        {
            return await _productRepository.ExistsAsync(id);
        }
    }
}