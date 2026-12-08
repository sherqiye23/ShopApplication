using Domain.Models;

namespace Repository.Data
{
    public class AppDbContext<T> where T : BaseEntity
    {
        public static List<T> _list;

        public AppDbContext()
        {
            _list = new List<T>();
        }
    }
}
