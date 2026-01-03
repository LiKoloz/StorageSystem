using StorageSysten.Contexts;
using StorageSysten.Models;

namespace StorageSysten.Repository
{
    public class PosgresRepository : IRepository
    {
        PostgresContext context = new();

        public void Add(User user)
        {
            context.users.Add(user);
            context.SaveChanges();
        }

        public void Remove(User user)
        {
            context.users.Remove(user);
            context.SaveChanges();
        }

        public User? GetById(int id) => context.users.FirstOrDefault(x => x.Id == id);
    }
}
