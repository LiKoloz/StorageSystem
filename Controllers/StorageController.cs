
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using StorageSysten.Models;
using StorageSysten.Models.Dtos;
using StorageSysten.Repository;

namespace StorageSysten.Controllers
{
    [Route("/storage")]
    public class StorageController(IRepository repository) : Controller
    {
        #region Product
        [Route("/add/product")]
        [HttpPost]
        public IActionResult AddProcudt(ProductDto product)
        {
            repository.AddProduct(new Product { Name = product.name, StorageId = product.storageId , Count = product.count});
              return Ok();  
        }

        [Route("remove/product")]
        [HttpDelete]
        public IActionResult RemoveProduct(ProductDto product)
        {
            repository.RemoveProduct(new Product(product.name, product.count, product.storageId));
            return Ok();
        }

        [Route("get/product/{id:long}")]
        [HttpGet]
        public IActionResult GetProductFromId(long id)
        {
            var product = repository.GetProductById(id);

            return Ok(product);
        }
        #endregion

        #region Storage

        [Route("add/storage")]
        [HttpGet]
        public IActionResult AddStorage(StorageDto storage)
        {
            repository.AddStorage(new Storage(
                storage.name,
                storage.address,
                storage.products == null ? new List<Product>() : storage.products));

            return Ok();
        }

        [Route("remove/storage")]
        [HttpDelete]
        public IActionResult RemoveStorage(StorageDto storage)
        {
           repository.RemoveStorage(new Storage(
               storage.name,
               storage.address
              ));

            return Ok();
        }

        [Route("get/storage/{id:long}")]
        [HttpGet]
        public IActionResult GetStorageById(long id) 
        {
            var a = repository.GetStorageById(id);

            var result = new StorageDto(a.Name, a.Address, a.Products);

            return Json(result);

        }
        #endregion
    }
}
