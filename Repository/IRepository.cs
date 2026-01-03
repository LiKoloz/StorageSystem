using StorageSysten.Models;

namespace StorageSysten.Repository
{
    public interface IRepository
    {
        void Add(User user);
        void Remove(User user);

        User? GetById(int id);
    }
}
