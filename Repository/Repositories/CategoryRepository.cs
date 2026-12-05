using Domain.Models;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        public List<Product> FilterProductsByCategoryName(string categoryName)
        {
            var category = _context._list.FirstOrDefault(x => x.Name.ToLower().Trim() == categoryName.Trim().ToLower());
            return category == null ? new List<Product>() : category.Products;
        }

        List<Category> ICategoryRepository.SortCategoriesByName()
        {
            return _context._list.OrderBy(p => p.Name).ToList();
        }
    }
}
