using LogicLayer.Domain;
using LogicLayer.Request;
using LogicLayer.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestingLayer.FakeRepositorys;
using Xunit;


namespace TestingLayer.UnitTest
{
    public class ProductServiceTest
    {
        private readonly FakeProductRepository _productRepository = new FakeProductRepository();
        private readonly FakeBrandRepository _brandRepository = new FakeBrandRepository();
        private readonly FakeCategoryRepository _categoryRepository = new FakeCategoryRepository();
        private readonly ProductService _service;

        public ProductServiceTest()
        {
            _service = new ProductService(_productRepository, _brandRepository, _categoryRepository);
        }



        [Fact]
        public void SearchProducts_QueryWithSpaces_TrimsQuery()
        {
            _service.SearchProducts("  remschijf  ");

            Assert.Equal("remschijf", _productRepository.LastSearchQuery);
        }

        [Fact]
        public void SearchProducts_QueryWithoutSpaces_PassesQueryUnchanged()
        {
            _service.SearchProducts("remschijf");

            Assert.Equal("remschijf", _productRepository.LastSearchQuery);
        }

        private static Product CreateProduct(int id, string title)
        {
            Category category = new Category("Remmen", "Alles voor remmen", 1);
            Brand brand = new Brand("Bosch", "Duitse fabrikant", 1);
            Photo[] photos = { new Photo(1, "https://voorbeeld.nl/foto.jpg", 1) };

            return new Product(id, title, "Een omschrijving", 10, "OEM123", 59.95m, true, category, brand, photos);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void SearchProducts_EmptyQuery_ReturnsEmptyListAndDoesNotCallRepository(string? query)
        {

            _productRepository.Products.Add(CreateProduct(1, "Remschijf"));

            IReadOnlyList<Product> result = _service.SearchProducts(query!);

            Assert.Equal(0, result.Count);
            Assert.Equal(0, _productRepository.SearchCallCount);
        }

        [Fact]
        public void SearchProducts_ValidQuery_ReturnsTheProductsFromRepository()
        {
            _productRepository.Products.Add(CreateProduct(1, "Remschijf"));
            _productRepository.Products.Add(CreateProduct(2, "Remblokken"));

            IReadOnlyList<Product> result = _service.SearchProducts("rem");

            Assert.Equal(2, result.Count);
            Assert.Equal("Remschijf", result[0].Title);
            Assert.Equal("Remblokken", result[1].Title);
        }

        private static CreateProductRequest CreateRequest(decimal price, int brandId, int categoryId)
        {
            return new CreateProductRequest("Remschijf", "Een remschijf", 10, "OEM123", price,
                                            brandId, categoryId, "https://voorbeeld.nl/foto.jpg");
        }

        [Fact]
        public void CreateProduct_ValidRequest_AddsProductWithCorrectData()
        {
            _brandRepository.AddBrand(new Brand("Bosch", "Duitse fabrikant", 1));
            _categoryRepository.AddCategory(new Category("Remmen", "Alles voor remmen", 1));
            CreateProductRequest request = CreateRequest(59.95m, 1, 1);

            _service.CreateProduct(request);

            Assert.Equal(1, _productRepository.AddedProducts.Count);

            Product added = _productRepository.AddedProducts[0];
            Assert.Equal("Remschijf", added.Title);
            Assert.Equal("Een remschijf", added.Description);
            Assert.Equal(10, added.Stock);
            Assert.Equal("OEM123", added.OEM);
            Assert.Equal(59.95m, added.Price);
            Assert.Equal("Bosch", added.Brand.Name);
            Assert.Equal("Remmen", added.Category.Name);
            Assert.True(added.IsActive);
            Assert.Equal(1, added.Photos.Count);
            Assert.Equal("https://voorbeeld.nl/foto.jpg", added.Photos[0].URL);
        }

        [Fact]
        public void CreateProduct_UnknownBrand_ThrowsAndAddsNothing()
        {
            _categoryRepository.AddCategory(new Category("Remmen", "Alles voor remmen", 1));
            CreateProductRequest request = CreateRequest(59.95m, 99, 1);
            bool errorThrown = false;

            try
            {
                _service.CreateProduct(request);
            }
            catch (KeyNotFoundException)
            {
                errorThrown = true;
            }

            Assert.True(errorThrown);
            Assert.Equal(0, _productRepository.AddedProducts.Count);
        }

        [Fact]
        public void CreateProduct_UnknownCategory_ThrowsAndAddsNothing()
        {
            _brandRepository.AddBrand(new Brand("Bosch", "Duitse fabrikant", 1));
            CreateProductRequest request = CreateRequest(59.95m, 1, 99);
            bool errorThrown = false;

            try
            {
                _service.CreateProduct(request);
            }
            catch (KeyNotFoundException)
            {
                errorThrown = true;
            }

            Assert.True(errorThrown);
            Assert.Equal(0, _productRepository.AddedProducts.Count);
        }

        [Fact]
        public void CreateProduct_PriceZero_ThrowsAndAddsNothing()
        {
            _brandRepository.AddBrand(new Brand("Bosch", "Duitse fabrikant", 1));
            _categoryRepository.AddCategory(new Category("Remmen", "Alles voor remmen", 1));
            CreateProductRequest request = CreateRequest(0m, 1, 1);
            bool errorThrown = false;

            try
            {
                _service.CreateProduct(request);
            }
            catch (ArgumentException)
            {
                errorThrown = true;
            }

            Assert.True(errorThrown);
            Assert.Equal(0, _productRepository.AddedProducts.Count);
        }
    }
}