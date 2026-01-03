using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace StorageSysten.Controllers
{
    [Route("/")]
    public class AuthController : Controller
    {
        [Route("i")]
        public IActionResult Index()
        {
            return Json("dsfk");
        }

        [Route("hello")]
        public IActionResult Hello()
        {
            return Ok("hello");
        }    
    }
}
