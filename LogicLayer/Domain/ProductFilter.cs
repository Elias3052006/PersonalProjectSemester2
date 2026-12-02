using System;

namespace LogicLayer.Domain
{
    public class ProductFilter
    {
        public int? CategoryId { get; }
        public int? BrandId { get; }
        public decimal? MinPrice { get; }
        public decimal? MaxPrice { get; }

        public ProductFilter(int? categoryId, int? brandId, decimal? minPrice, decimal? maxPrice)
        {
            if (minPrice < 0)
                throw new ArgumentException("De minimumprijs mag niet negatief zijn");
            if (maxPrice < 0)
                throw new ArgumentException("De maximumprijs mag niet negatief zijn");
            if (minPrice > maxPrice)
                throw new ArgumentException("De minimumprijs mag niet hoger zijn dan de maximumprijs");

            CategoryId = categoryId;
            BrandId = brandId;
            MinPrice = minPrice;
            MaxPrice = maxPrice;
        }
    }
}

