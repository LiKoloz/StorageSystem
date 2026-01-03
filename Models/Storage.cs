namespace StorageSysten.Models
{
    public class Storage
    {
        public Storage() { }

        public Storage(string name, string address)
        {
            Name = name;
            Address = address;
        }

        public Storage(string name, string address, List<Product> list) : this(name, address) 
        {
            Products = list;
        }

        public long id { get; set; }

        public string Name { get; set; }

        public string Address {  get; set; }

        public virtual List<Product> Products { get; set; } = new List<Product>();

    }
}
