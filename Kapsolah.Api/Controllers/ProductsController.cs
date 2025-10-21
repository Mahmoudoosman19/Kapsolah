using AutoMapper;
using Kapsolah.Api.Dtos;
using Kapsolah.Api.Dtos.Helpers;
using Kapsolah.Api.Helpers;
using Kapsolah.Core.IRepository;
using Kapsolah.Core.IService;
using Kapsolah.Core.Model.Product;
using Kapsolah.Core.Specifications;
using Kapsolah.Core.Specifications.ProductSpecifications;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kapsolah.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        #region Fildes     
        private readonly IMapper _mapper;
        private readonly IProductService _productService;

        #endregion

        #region Ctor
        public ProductsController(
            IMapper mapper,
            IProductService productService)
        {

            _mapper = mapper;
            _productService = productService;
        }
        #endregion

        #region Methods
        [Cached(600)]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pagination<ProductToReturnDto>>>> GetAllProducts([FromQuery]ProductSpecificationsParams productParams)
        {
            //var spec = new ProductWithBrandAndCategorySpecs(productParams);
            var products = await _productService.GetAllProductAsync(productParams);

            var count = await _productService.GetCountAsync(productParams);

            var data = _mapper.Map<IReadOnlyList<Product>,IReadOnlyList<ProductToReturnDto>>(products);

            return Ok(new Pagination<ProductToReturnDto>(productParams.PageIndex,productParams.PageSize,count,data));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductToReturnDto>> GetProduct(int id)
        {
            var spec = new ProductWithBrandAndCategorySpecs(id);
            var product = await _productService.GetProductAsync(id);
            if (product == null)
                return NotFound();
            var data = _mapper.Map<Product, ProductToReturnDto>(product);
            return Ok(data);
            
        }

        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<ProductBrand>>> GetBrands()
        {
            var brands = await _productService.GetBrandsAsync();
            return Ok(brands);
        }

        [HttpGet("Categories")]
        public async Task<ActionResult<IReadOnlyList<ProductCategory>>> GetCategories()
        {
            var categories = await _productService.GetCategoriesAsync();
            return Ok(categories);
        }

        #endregion

    }
}
