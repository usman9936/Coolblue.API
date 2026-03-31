using Coolblue.API.Models;
using Coolblue.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Coolblue.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        /// <summary>
        /// Returns product info for given product id.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Product> GetProduct(int id)
        {
            var product = _productService.GetProductById(id);
            return product == null ? NotFound() : Ok(product);
        }

        /// <summary>
        /// Returns the cost of insurance for given product id.
        /// </summary>
        [HttpGet("{id:int}/CalculcateInsurance")]
        [HttpGet("{id:int}/CalculateInsurance")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<int> GetInsuranceDetail([FromRoute] int id)
        {
            var product = _productService.GetProductById(id);
            if (product == null)
            {
                return NotFound();
            }

            var insuranceCost = _productService.CalculcateInsurance(id);
            return Ok(insuranceCost);
        }
    }
}
