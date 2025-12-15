using Microsoft.AspNetCore.Mvc;
using ModelValidationsExample.Models;

namespace ModelValidationsExample.Controllers
{
    public class HomeController : Controller
    {
        [Route("register")]
        public IActionResult Index(Person person)
        {
            if (!ModelState.IsValid)
            {
                var errorsList = new List<string>();
                foreach (var value in ModelState.Values)
                {
                    foreach (var error in value.Errors)
                    {
                        errorsList.Add(error.ErrorMessage);
                    }
                }
                string errors = string.Join("\n", errorsList); //t joins all error messages into one single string.
                return BadRequest(errors);// Then returning this as the BadReqquest message.
            }
            return Content(person?.ToString() ?? string.Empty, "text/plain");
        }

    }
}
