using Kapsolah.Core.IRepository;
using Kapsolah.Core.IService;
using Kapsolah.Core.Model.Product;
using Kapsolah.Core.Specifications.ProductSpecifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapsolah.Services
{
    public class ProductService : IProductService
    {
        #region Fildes
        private readonly IUnitOfWork _unitOfWork;

        #endregion

        #region Ctor
        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        #endregion

        #region Methods
        public async Task<IReadOnlyList<Product>> GetAllProductAsync(ProductSpecificationsParams specParams)
        {
            var spec = new ProductWithBrandAndCategorySpecs(specParams);
           var products = await _unitOfWork.Repository<Product>().GetAllWithSpecAsync(spec);
            return products;
        } 
        public async Task<Product?> GetProductAsync(int productId)
        {
            var spec = new ProductWithBrandAndCategorySpecs(productId);
            var product = await _unitOfWork.Repository<Product>().GetWithSpecsAsync(spec);
            return product;
        }

        public async Task<IReadOnlyList<ProductBrand>> GetBrandsAsync()
        {
            var brands =await _unitOfWork.Repository<ProductBrand>().GetAllAsync();
            return brands;
        }
        public async Task<IReadOnlyList<ProductCategory>> GetCategoriesAsync()
        {
            var categories = await _unitOfWork.Repository<ProductCategory>().GetAllAsync();
            return categories;
        }

        public async Task<int> GetCountAsync(ProductSpecificationsParams specParams)
        {
            var countSpec= new ProductWithFiltersForCountSpecs(specParams);
            var count = await _unitOfWork.Repository<Product>().GetCount(countSpec);
            return count;
        }


        #endregion
    }
}
