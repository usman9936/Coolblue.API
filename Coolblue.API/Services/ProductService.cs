using Coolblue.API.Models;
using Coolblue.API.Repository;
using System.Linq;

namespace Coolblue.API.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRespository _productRespository;
        private readonly IInsuranceCostCalculator _insuranceCostCalculator;

        public ProductService(IProductRespository productRespository, IInsuranceCostCalculator insuranceCostCalculator)
        {
            _productRespository = productRespository;
            _insuranceCostCalculator = insuranceCostCalculator;
        }

        public Product GetProductById(int id)
        {
            var product = _productRespository.GetProducts().FirstOrDefault(x => x.Id == id);
            if (product == null)
            {
                return null;
            }

            product.ProductType = _productRespository.GetProductTypes().FirstOrDefault(x => x.Id == product.ProductTypeId);
            return product;
        }

        public int CalculcateInsurance(int id)
        {
            var product = _productRespository.GetProducts().FirstOrDefault(x => x.Id == id);
            if (product == null)
            {
                return 0;
            }

            var productType = _productRespository.GetProductTypes().FirstOrDefault(x => x.Id == product.ProductTypeId);
            return _insuranceCostCalculator.Calculate(product, productType);
        }
    }
}
