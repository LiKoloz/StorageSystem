using StorageSysten.Contexts;
using StorageSysten.Models;

namespace StorageSysten.Repository
{
    public class PosgresRepository : IRepository
    {
        PostgresContext context = new();

        public void AddUser(User user)
        {
            context.users.Add(user);
            context.SaveChanges();
        }

        public void RemoveUser(User user)
        {
            context.users.Remove(user);
            context.SaveChanges();
        }

        public User? GetUserById(int id) => context.users.FirstOrDefault(x => x.Id == id);

        public void AddProduct(Product product) 
        { 
            context.products.Add(product);
            context.SaveChanges();
        }

        public void RemoveProduct(Product product)
        {
            context.products.Remove(product);
            context.SaveChanges();
        }

        public Product? GetProductById(long id) => context.products.FirstOrDefault(x => x.id == id);

        public void AddStorage(Storage storage)
        {
            context.storages.Add(storage);
            context.SaveChanges();
        }

        public void RemoveStorage(Storage storage)
        {
            context.storages.Remove(storage);
            context.SaveChanges();
        }

        public Storage? GetStorageById(long id) => context.storages.FirstOrDefault(x => x.id == id);
    }
}
