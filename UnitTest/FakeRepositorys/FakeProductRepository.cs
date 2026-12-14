using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicLayer.Domain;
using LogicLayer.Interfaces;

namespace TestingLayer.FakeRepositorys
{
    public class FakeProductRepository : IProductRepository
    {
        public List<Product> Products { get; } = new List<Product>();
        public List<Product> AddedProducts { get; } = new List<Product>();

        public ProductFilter? LastFilter { get; private set; }
        public string? LastSearchQuery { get; private set; }
        public int SearchCallCount { get; private set; }

        public void Add(Product product)
        {
            AddedProducts.Add(product);
        }

        public IReadOnlyList<Product> GetAll()
        {
            return Products;
        }

        public IReadOnlyList<Product> Search(string query)
        {
            SearchCallCount++;
            LastSearchQuery = query;
            return Products;
        }

        public IReadOnlyList<Product> GetFiltered(ProductFilter productFilter)
        {
            LastFilter = productFilter;
            return Products;
        }
    }
}
