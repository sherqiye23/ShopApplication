using Domain.Models;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Helpers.Exceptions;
using Service.Services.IServices;

namespace Service.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryService()
        {
            _categoryRepository = new CategoryRepository();
        }
        public void Create(Category category)
        {
            EnsureUniqueName(category.Name);
            _categoryRepository.Create(category);
        }

        public void Delete(int? categoryId)
        {
            if (categoryId == null)
            {
                throw new ArgumentNullException(nameof(categoryId), "No Category Id.");
            }
            var data = _categoryRepository.GetById(categoryId.Value);
            if (data == null)
            {
                throw new NotFoundException($"CategoryId:{categoryId} is not found");
            }
            if (data.Products.Count > 0)
            {
                throw new InvalidOperationException("Category has products and cannot be deleted.");
            }

            _categoryRepository.Delete(data);
        }

        public List<Product> FilterProductsByCategoryName(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                throw new ArgumentException("categoryName not must be null.");

            return _categoryRepository.FilterProductsByCategoryName(categoryName);
        }

        public List<Category> GetAll()
        {
            return _categoryRepository.GetAll();
        }

        public Category GetById(int? categoryId)
        {
            if (categoryId == null)
            {
                throw new ArgumentNullException(nameof(categoryId), "No Category Id.");
            }
            var data = _categoryRepository.GetById(categoryId.Value);
            if (data == null)
            {
                throw new NotFoundException($"CategoryId:{categoryId} is not found");
            }
            return data;
        }

        public List<Category> SearchByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return GetAll();

            return _categoryRepository.SearchByName(name);
        }

        public List<Category> SortCategoriesByName()
        {
            return _categoryRepository.SortCategoriesByName();
        }

        public void Update(int? categoryId, Category category)
        {
            if (categoryId == null)
            {
                throw new ArgumentNullException(nameof(categoryId), "No Category Id.");
            }
            var data = _categoryRepository.GetById(categoryId.Value);
            if (data == null)
            {
                throw new NotFoundException($"CategoryId:{categoryId} is not found");
            }
            EnsureUniqueName(category.Name, data.Id);
            data.Name = category.Name;
            _categoryRepository.Update(data);
        }

        //
        private void EnsureUniqueName(string name, int? excludedId = null)
        {
            var trimmedName = name?.Trim();
            if (_categoryRepository.GetAll().Any(category => category.Id != excludedId &&
                string.Equals(category.Name?.Trim(), trimmedName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException("Category name already exists.");
            }
        }
    }
}
