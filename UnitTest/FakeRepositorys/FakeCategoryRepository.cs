using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicLayer.Domain;
using LogicLayer.Interfaces;

namespace TestingLayer.FakeRepositorys
{
    public class FakeCategoryRepository : ICategoryRepository
    {
        private readonly List<Category> _categories = new List<Category>();

        public void AddCategory(Category category)
        {
            _categories.Add(category);
        }

        public IReadOnlyList<Category> GetAll()
        {
            return _categories;
        }

        public Category GetById(int categoryid)
        {
            foreach (Category category in _categories)
            {
                if (category.CategoryId == categoryid)
                {
                    return category;
                }
            }

            throw new KeyNotFoundException("Categorie met Id " + categoryid + " bestaat niet");
        }
    }
}
