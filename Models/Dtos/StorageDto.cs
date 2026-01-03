namespace StorageSysten.Models.Dtos
{
    public record class StorageDto(string name, string address, List<Product> products);
}
