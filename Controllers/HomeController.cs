using Microsoft.AspNetCore.Mvc;
using ModelValidationsExample.Models;

namespace ModelValidationsExample.Controllers
{
    [Controller]
    public class HomeController : Controller
    {
        [Route("/register")]
        public IActionResult Index(Person person)
        {
            if (ModelState.IsValid == false)
            {
                string errors = string.Join("\n", ModelState.Values.SelectMany(value => value.Errors).Select(err => err.ErrorMessage).ToList());
               
                return BadRequest(errors);
            }
            return Content($"{person}");
        }
    }
}
