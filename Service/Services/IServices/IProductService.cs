using Domain.Models;

namespace Service.Services.IServices
{
    public interface IProductService
    {
        void Create(Product product);
        void Update(int? productId, Product product);
        void Delete(int? productId);
        Product GetById(int? productId);
        List<Product> GetAll();
        List<Product> SearchByName(string name);
        List<Product> SortProductsByPrice();
    }
}
