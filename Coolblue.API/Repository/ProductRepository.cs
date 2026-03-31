using Coolblue.API.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

namespace Coolblue.API.Repository
{
    public class ProductRepository : IProductRespository
    {
        public List<Product> GetProducts()
        {
            var jsonData = ReadJsonFile("Resources\\Products.json");
            return string.IsNullOrWhiteSpace(jsonData)
                ? new List<Product>()
                : JsonConvert.DeserializeObject<List<Product>>(jsonData) ?? new List<Product>();
        }

        public List<ProductType> GetProductTypes()
        {
            var jsonData = ReadJsonFile("Resources\\ProductTypes.json");
            return string.IsNullOrWhiteSpace(jsonData)
                ? new List<ProductType>()
                : JsonConvert.DeserializeObject<List<ProductType>>(jsonData) ?? new List<ProductType>();
        }

        private static string ReadJsonFile(string filePath)
        {
            var rootPath = AppDomain.CurrentDomain.BaseDirectory;
            var fullPath = Path.Combine(rootPath, filePath);

            if (!File.Exists(fullPath))
            {
                return string.Empty;
            }

            return File.ReadAllText(fullPath);
        }
    }
}
