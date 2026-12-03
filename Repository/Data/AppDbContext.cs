using Domain.Models;

namespace Repository.Data
{
    public class AppDbContext<T> where T : BaseEntity
    {
        public List<T> _list;

        public AppDbContext()
        {
            _list = new List<T>();
        }
    }
}
