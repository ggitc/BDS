using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ECommerceApp.Services.CatalogService.Models;
using ECommerceApp.Services.CatalogService.Services;
using ECommerceApp.Shared.Infrastructure.Models;
using ECommerceApp.Shared.Infrastructure.EventBus;
using ECommerceApp.Shared.Events;

namespace ECommerceApp.Services.CatalogService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BrandsController : ControllerBase
    {
        private readonly ICatalogService _catalogService;
        private readonly IEventPublisher _eventPublisher;

        public BrandsController(ICatalogService catalogService, IEventPublisher eventPublisher)
        {
            _catalogService = catalogService;
            _eventPublisher = eventPublisher;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<Brand>>> CreateBrand([FromBody] CreateBrandRequest request)
        {
            try
            {
                var brand = await _catalogService.CreateBrandAsync(request);

                var brandCreatedEvent = new BrandCreatedEvent
                {
                    BrandId = brand.BrandId,
                    Name = brand.Name,
                    Description = brand.Description
                };

                await _eventPublisher.PublishAsync(brandCreatedEvent);

                return CreatedAtAction(nameof(GetBrand), new { brandId = brand.BrandId },
                    ApiResponse<Brand>.Ok(brand));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<Brand>.Error(ex.Message));
            }
        }

        [HttpGet("{brandId}")]
        public async Task<ActionResult<ApiResponse<Brand>>> GetBrand(Guid brandId)
        {
            try
            {
                var brand = await _catalogService.GetBrandAsync(brandId);
                return Ok(ApiResponse<Brand>.Ok(brand));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Brand>.Error("Brand not found"));
            }
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<Brand>>>> GetAllBrands()
        {
            var brands = await _catalogService.GetAllBrandsAsync();
            return Ok(ApiResponse<IEnumerable<Brand>>.Ok(brands));
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ICatalogService _catalogService;
        private readonly IEventPublisher _eventPublisher;

        public ProductsController(ICatalogService catalogService, IEventPublisher eventPublisher)
        {
            _catalogService = catalogService;
            _eventPublisher = eventPublisher;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<Product>>> CreateProduct([FromBody] CreateProductRequest request)
        {
            try
            {
                var product = await _catalogService.CreateProductAsync(request);

                var productCreatedEvent = new ProductCreatedEvent
                {
                    ProductId = product.ProductId,
                    Name = product.Name,
                    Description = product.Description,
                    BrandId = product.BrandId,
                    BrandName = product.Brand.Name,
                    BasePrice = product.BasePrice
                };

                await _eventPublisher.PublishAsync(productCreatedEvent);

                return CreatedAtAction(nameof(GetProduct), new { productId = product.ProductId },
                    ApiResponse<Product>.Ok(product));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<Product>.Error(ex.Message));
            }
        }

        [HttpGet("{productId}")]
        public async Task<ActionResult<ApiResponse<Product>>> GetProduct(Guid productId)
        {
            try
            {
                var product = await _catalogService.GetProductAsync(productId);
                return Ok(ApiResponse<Product>.Ok(product));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Product>.Error("Product not found"));
            }
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<Product>>>> GetAllProducts()
        {
            var products = await _catalogService.GetAllProductsAsync();
            return Ok(ApiResponse<IEnumerable<Product>>.Ok(products));
        }

        [HttpPut("{productId}")]
        public async Task<ActionResult<ApiResponse<Product>>> UpdateProduct(
            Guid productId, [FromBody] UpdateProductRequest request)
        {
            try
            {
                var product = await _catalogService.UpdateProductAsync(productId, request);

                var productUpdatedEvent = new ProductUpdatedEvent
                {
                    ProductId = product.ProductId,
                    Name = product.Name,
                    Description = product.Description,
                    BasePrice = product.BasePrice
                };

                await _eventPublisher.PublishAsync(productUpdatedEvent);

                return Ok(ApiResponse<Product>.Ok(product));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Product>.Error("Product not found"));
            }
        }

        [HttpDelete("{productId}")]
        public async Task<ActionResult<ApiResponse>> DeleteProduct(Guid productId)
        {
            try
            {
                await _catalogService.DeleteProductAsync(productId);
                return Ok(ApiResponse.Ok("Product deleted successfully"));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse.Error("Product not found"));
            }
        }
    }
}
