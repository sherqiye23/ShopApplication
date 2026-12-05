using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        private protected readonly AppDbContext<T> _context;
        public int count = 1;

        public BaseRepository()
        {
            _context = new AppDbContext<T>();
        }

        public void Create(T entity)
        {
            if (entity is null) throw new NullReferenceException();
            entity.Id = count;
            _context._list.Add(entity);
            count++;
        }

        public void Delete(T entity)
        {
            var data = _context._list.FirstOrDefault(x => x.Id == entity.Id);
            if (data == null)
            {
                throw new NullReferenceException();
            }
            _context._list.Remove(data);
        }

        public List<T> GetAll()
        {
            return _context._list.ToList();
        }

        public T GetById(int Id)
        {
            var data = _context._list.FirstOrDefault(x => x.Id == Id);
            if (data == null)
            {
                throw new NullReferenceException();
            }
            return data;
        }

        public List<T> SearchByName(string name)
        {
            return _context._list.Where(x => x.Name.ToLower().Trim().Contains(name.ToLower().Trim())).ToList();
        }

        public virtual void Update(T entity)
        {
            var data = _context._list.FirstOrDefault(x => x.Id == entity.Id);
            if (data.Name == null)
            {
                throw new NullReferenceException();
            }
            data.Name = entity.Name;
        }
    }
}
