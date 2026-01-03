using StorageSysten.Models;

namespace StorageSysten.Repository
{
    public interface IRepository
    {
        void AddUser(User user);
        void RemoveUser(User user);

        User? GetUserById(int id);

        void AddProduct(Product product);

        void RemoveProduct(Product product);

        Product? GetProductById(long id);

        void AddStorage(Storage storage);

        void RemoveStorage(Storage storage);

        Storage? GetStorageById(long id);
    }
}
