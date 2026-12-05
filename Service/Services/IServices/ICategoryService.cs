using Domain.Models;

namespace Service.Services.IServices
{
    public interface ICategoryService
    {
        void Create(Category category);
        void Update(int? categoryId, Category category);
        void Delete(int? categoryId);
        Category GetById(int? categoryId);
        List<Category> GetAll();
        List<Category> SearchByName(string name);
        List<Category> SortCategoriesByName();
        List<Product> FilterProductsByCategoryName(string categoryName);
    }
}
