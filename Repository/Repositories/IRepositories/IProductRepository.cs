using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface IProductRepository : IBaseRepository<Product>
    {
        List<Product> SortProductsByPrice();
    }
}
