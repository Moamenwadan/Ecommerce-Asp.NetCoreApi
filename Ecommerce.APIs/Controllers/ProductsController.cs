using Ecommerce.APIs.Attributes;
using Ecommerce.APIs.Response;
using Ecommerce.Core.DTOS.ProductsDTOS;
using Ecommerce.Core.DTOS.ProductTypesDTOS;
using Ecommerce.Core.Entities;
using Ecommerce.Core.Services.Contruct;
using Ecommerce.Service.Services.Products;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService) {
            _productService= productService;
        }
        [ProducesResponseType(typeof(IEnumerable<ProductDto>), StatusCodes.Status200OK)]
        [HttpGet]
        [Cache(50)]

        public async Task<IActionResult> GetAll() {
     var products = await  _productService.GetAllProductAsync();
            if (products == null || !products.Any())
                return NotFound("No products found.");//404 NotFound
            return Ok(products);// 200 OK
        }

        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0 || id == null)
                return BadRequest(new ApiErrorResponse(StatusCodes.Status400BadRequest, "Invalid product ."));

            var product = await _productService.GetProductById(id);

            if (product == null)
                return NotFound(new ApiErrorResponse(StatusCodes.Status404NotFound, "this Product doesn't exist"));

            return Ok(product);// 200 OK
        }
        // -------------------------Spec----------------------------

        [HttpGet("All")]
        [ProducesResponseType(typeof(IEnumerable<ProductDto>),StatusCodes.Status200OK)]
        [Cache(50)]
        public async Task<IActionResult> GetAllProductSpec(
            string? sort,[FromQuery] int? brandId, [FromQuery] int? typeId, [FromQuery] string? search, [FromQuery] int PageIndex = 1,
            [FromQuery] int PageSize = 5
            )
        {
            var products = await _productService.GetAllProductSpec(sort,brandId,typeId, PageIndex , PageSize,search);
            if (products.Data == null || !products.Data.Any())
                return NotFound("No products found.");//404 NotFound
            return Ok(products);// 200 OK
        }
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]

        [HttpGet("Spec/{id}")]
        public async Task<IActionResult> GetByIdSpec(int id)
        {
            if (id <= 0 || id == null)
                return BadRequest(new ApiErrorResponse(StatusCodes.Status400BadRequest, "Invalid product .") );

            var product = await _productService.GetByIdSpec(id);

            if (product == null)
                return NotFound(new ApiErrorResponse(StatusCodes.Status404NotFound, "this Product doesn't exist") );

            return Ok(product);// 200 OK
        }


    }
}
