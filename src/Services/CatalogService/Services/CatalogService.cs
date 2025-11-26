using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerceApp.Services.CatalogService.Models;

namespace ECommerceApp.Services.CatalogService.Services
{
    public interface ICatalogService
    {
        Task<Brand> CreateBrandAsync(CreateBrandRequest request);
        Task<Brand> GetBrandAsync(Guid brandId);
        Task<IEnumerable<Brand>> GetAllBrandsAsync();
        Task<Product> CreateProductAsync(CreateProductRequest request);
        Task<Product> GetProductAsync(Guid productId);
        Task<Product> UpdateProductAsync(Guid productId, UpdateProductRequest request);
        Task<IEnumerable<Product>> GetProductsByBrandAsync(Guid brandId);
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task DeleteProductAsync(Guid productId);
    }

    public class CatalogService : ICatalogService
    {
        private readonly Dictionary<Guid, Brand> _brands = new();
        private readonly Dictionary<Guid, Product> _products = new();

        public Task<Brand> CreateBrandAsync(CreateBrandRequest request)
        {
            var brandId = Guid.NewGuid();
            var brand = new Brand
            {
                BrandId = brandId,
                Name = request.Name,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow
            };

            _brands[brandId] = brand;
            return Task.FromResult(brand);
        }

        public Task<Brand> GetBrandAsync(Guid brandId)
        {
            return _brands.TryGetValue(brandId, out var brand)
                ? Task.FromResult(brand)
                : Task.FromException<Brand>(new KeyNotFoundException($"Brand {brandId} not found"));
        }

        public Task<IEnumerable<Brand>> GetAllBrandsAsync()
        {
            return Task.FromResult(_brands.Values.AsEnumerable());
        }

        public Task<Product> CreateProductAsync(CreateProductRequest request)
        {
            if (!_brands.ContainsKey(request.BrandId))
                return Task.FromException<Product>(new KeyNotFoundException("Brand not found"));

            var productId = Guid.NewGuid();
            var product = new Product
            {
                ProductId = productId,
                Name = request.Name,
                Description = request.Description,
                BrandId = request.BrandId,
                Brand = _brands[request.BrandId],
                BasePrice = request.BasePrice,
                SKU = request.SKU,
                CreatedAt = DateTime.UtcNow
            };

            _products[productId] = product;
            return Task.FromResult(product);
        }

        public Task<Product> GetProductAsync(Guid productId)
        {
            return _products.TryGetValue(productId, out var product)
                ? Task.FromResult(product)
                : Task.FromException<Product>(new KeyNotFoundException($"Product {productId} not found"));
        }

        public Task<Product> UpdateProductAsync(Guid productId, UpdateProductRequest request)
        {
            if (!_products.TryGetValue(productId, out var product))
                return Task.FromException<Product>(new KeyNotFoundException());

            product.Name = request.Name;
            product.Description = request.Description;
            product.BasePrice = request.BasePrice;
            product.UpdatedAt = DateTime.UtcNow;

            return Task.FromResult(product);
        }

        public Task<IEnumerable<Product>> GetProductsByBrandAsync(Guid brandId)
        {
            return Task.FromResult(
                _products.Values.Where(p => p.BrandId == brandId).AsEnumerable()
            );
        }

        public Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return Task.FromResult(_products.Values.AsEnumerable());
        }

        public Task DeleteProductAsync(Guid productId)
        {
            if (_products.TryGetValue(productId, out var product))
            {
                product.IsActive = false;
            }
            return Task.CompletedTask;
        }
    }
}
