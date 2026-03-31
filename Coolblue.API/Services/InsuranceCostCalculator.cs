using Coolblue.API.Models;
using System;
using System.Collections.Generic;

namespace Coolblue.API.Services
{
    public class InsuranceCostCalculator : IInsuranceCostCalculator
    {
        private static readonly HashSet<string> AdditionalCostProductTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "smartphones",
            "laptops"
        };

        public int Calculate(Product product, ProductType productType)
        {
            if (product == null || productType == null || !productType.CanBeInsured)
            {
                return 0;
            }

            var baseInsuranceCost = CalculateBaseInsurance(product.SalesPrice);

            if (AdditionalCostProductTypes.Contains(productType.Name ?? string.Empty))
            {
                baseInsuranceCost += 500;
            }

            return baseInsuranceCost;
        }

        private static int CalculateBaseInsurance(double salesPrice)
        {
            if (salesPrice < 500)
            {
                return 0;
            }

            if (salesPrice < 2000)
            {
                return 1000;
            }

            return 2000;
        }
    }
}
