using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface IBaseRepository<T> where T : BaseEntity
    {
        void Create(T entity);
        void Update(T entity);
        void Delete(int Id);
        T GetById(int Id);
        List<T> GetAll();
        List<T> SearchByName(string name);
    }
}
