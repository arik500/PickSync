using Microsoft.AspNetCore.Mvc;

namespace BeanCode.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        [Route("/login")]
        public IActionResult Login() => View(); 

        [HttpGet]
        [Route("/register")]
        public IActionResult Register() => View();
    }
}
