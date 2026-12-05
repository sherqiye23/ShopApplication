using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface ICategoryRepository : IBaseRepository<Category>
    {
        List<Category> SortCategoriesByName();
        List<Product> FilterProductsByCategoryName(string categoryName);
    }
}
