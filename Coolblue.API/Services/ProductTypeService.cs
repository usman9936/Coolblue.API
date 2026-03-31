using Coolblue.API.Models;
using Coolblue.API.Repository;
using System.Linq;

namespace Coolblue.API.Services
{
    public class ProductTypeService : IProductTypeService
    {
        private readonly IProductRespository _productRespository;

        public ProductTypeService(IProductRespository productRespository)
        {
            _productRespository = productRespository;
        }

        public ProductType GetProductTypeById(int id)
        {
            return _productRespository.GetProductTypes().FirstOrDefault(x => x.Id == id);
        }
    }
}
