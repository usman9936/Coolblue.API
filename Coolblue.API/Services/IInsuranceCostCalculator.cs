using Coolblue.API.Models;

namespace Coolblue.API.Services
{
    public interface IInsuranceCostCalculator
    {
        int Calculate(Product product, ProductType productType);
    }
}
