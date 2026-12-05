using Domain.Models;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Services.IServices;

namespace Service.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductService()
        {
            _productRepository = new ProductRepository();
            _categoryRepository = new CategoryRepository();
        }
        public void Create(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("Product name boş ola bilməz.");

            if (product.Count < 0 || product.Price < 0)
                throw new ArgumentException("Count və Price mənfi ola bilməz.");

            if (product.Category == null)
                throw new ArgumentException("Category seçilməlidir.");

            var category = _categoryRepository.GetById(product.Category.Id);

            if (category == null)
                throw new Exception("Category tapılmadı.");

            product.Category = category;

            _productRepository.Create(product);
        }

        public void Update(int? productId, Product product)
        {
            if (productId == null)
                throw new ArgumentNullException(nameof(productId));

            var data = _productRepository.GetById(productId.Value);

            if (data == null)
                throw new Exception("Product tapılmadı.");

            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("Product name boş ola bilməz.");

            if (product.Count < 0 || product.Price < 0)
                throw new ArgumentException("Count və Price mənfi ola bilməz.");

            if (product.Category == null)
                throw new ArgumentException("Category seçilməlidir.");

            var category = _categoryRepository.GetById(product.Category.Id);

            if (category == null)
                throw new Exception("Category tapılmadı.");

            data.Name = product.Name;
            data.Count = product.Count;
            data.Price = product.Price;
            data.Category = category;

            _productRepository.Update(data);
        }

        public void Delete(int? productId)
        {
            if (productId == null)
                throw new ArgumentNullException(nameof(productId));

            var data = _productRepository.GetById(productId.Value);

            if (data == null)
                throw new Exception("Product tapılmadı.");

            _productRepository.Delete(data);
        }

        public Product GetById(int? productId)
        {
            if (productId == null)
                throw new ArgumentNullException(nameof(productId));

            var data = _productRepository.GetById(productId.Value);

            if (data == null)
                throw new Exception("Product tapılmadı.");

            return data;
        }

        public List<Product> GetAll()
        {
            return _productRepository.GetAll();
        }

        public List<Product> SearchByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name boş ola bilməz.");

            return _productRepository.SearchByName(name);
        }

        public List<Product> SortProductsByPrice()
        {
            return _productRepository.SortProductsByPrice();
        }
    }
}