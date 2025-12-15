using Microsoft.AspNetCore.Mvc;
using ModelBindingExample1.Models;
namespace ModelBindingExample1.Controllers
{
    public class HomeController : Controller
    {
        [Route("bookstore/{bookid}/{isloggedin}")]//Route data are nothing just Route parameters that we pass as curly braces.
        public IActionResult Index(int? bookid, [FromRoute]bool? isloggedin, Book book) //So this is Model Binding. Passing things as parameters.Also when I am using Book parmater then Model Binding automatically 
        {
            if (bookid.HasValue == false)
            {
                return BadRequest("No book id is provided");
            }
            //if (string.IsNullOrEmpty(Convert.ToString(Request.Query["bookid"])))
            //{
            //    return BadRequest("Book id is null ");
            //}
            if (bookid <= 0)
            {
                return BadRequest("Book id must be greater than zero");
            }
            if (bookid > 1000)
            {
                return BadRequest("Book id must be less than or equal to 1000");
            }
            if (isloggedin.HasValue == false)
            {
                return Unauthorized("User can not be authorized");
            }

            return Content($"Book id : {bookid} and author is {book.author}", "text/plain");
        // Reponse received is--> Book id : 12 and author is Dripta
        /*This is the route and query-> Bookstore/11/false?bookid=12&islooggedin=true&author=Dripta*/
        }
    }
}
