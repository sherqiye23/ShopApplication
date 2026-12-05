using Domain.Models;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        public List<Product> SortProductsByPrice()
        {
            return _context._list.OrderBy(p => p.Price).ToList();
        }

        public override void Update(Product entity)
        {
            var data = _context._list.FirstOrDefault(x => x.Id == entity.Id);
            if (data == null)
            {
                throw new NullReferenceException();
            }
            data.Name = entity.Name;
            data.Count = entity.Count;
            data.Price = entity.Price;
            data.Category = entity.Category;
        }
    }
}
