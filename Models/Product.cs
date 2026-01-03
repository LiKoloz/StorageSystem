namespace StorageSysten.Models
{
    public class Product
    {
        public Product() { }

        public Product(string  name, int count, long storageId) 
        {
            Name = name;
            Count = count;
            StorageId = storageId;
        }
        public long id { get; set; }

        public string Name { get; set; }

        public int Count { get; set; }

        public long StorageId { get; set; }

        public virtual Storage Storage { get; set; }
    }
}
