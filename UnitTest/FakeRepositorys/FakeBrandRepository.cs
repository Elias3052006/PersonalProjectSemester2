using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicLayer.Domain;
using LogicLayer.Interfaces;

namespace TestingLayer.FakeRepositorys
{
    public class FakeBrandRepository : IBrandRepository
    {
        private readonly List<Brand> _brands = new List<Brand>();

        public void AddBrand(Brand brand)
        {
            _brands.Add(brand);
        }

        public IReadOnlyList<Brand> GetAll()
        {
            return _brands;
        }

        public Brand GetById(int brandId)
        {
            foreach (Brand brand in _brands)
            {
                if (brand.BrandId == brandId)
                {
                    return brand;
                }
            }

            throw new KeyNotFoundException("Merk met Id " + brandId + " bestaat niet");
        }
    }
}
