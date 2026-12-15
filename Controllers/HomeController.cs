using Microsoft.AspNetCore.Mvc;
using ModelValidationsExample.CustomModelBinders;
using ModelValidationsExample.Models;

namespace ModelValidationsExample.Controllers
{
    [Controller]
    public class HomeController : Controller
    {
        [Route("/register")]
        //[ModelBinder(BinderType = typeof(PersonModelBinder))]
        public IActionResult Index(Person person, [FromHeader(Name = "User-Agent")] string UserAgent)
         {
            if (ModelState.IsValid == false)
            {
                string errors = string.Join("\n", ModelState.Values.SelectMany(value => value.Errors).Select(err => err.ErrorMessage).ToList());
                
                return BadRequest(errors);
            }
            return Content($"{person}, {UserAgent}");
        }
    }
}
