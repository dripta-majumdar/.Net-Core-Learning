using Microsoft.AspNetCore.Mvc;

namespace IActionResultExample.Controllers
{
    public class HomeController : Controller
    {
        [Route("Bookstore")]
        // The path to access this action would be /Bookstore?bookid=any no.&isloggedin=true/false
        public IActionResult Index()
        {
            if (!Request.Query.ContainsKey("bookid"))
            {
                //Response.StatusCode = 400; // Bad Request
                return BadRequest("No book id specified");
            }
            if (string.IsNullOrEmpty(Request.Query["bookid"]))
            {   
                //Response.StatusCode = 400; // Bad Request
                return BadRequest("book is can not be null or empty");
            }
            int bookId = Convert.ToInt32(Request.Query["bookid"]);
            if (bookId <= 0)
            {
                //Response.StatusCode = 400; // Bad Request
                return NotFound("Book Id not found");
            }
            if (bookId > 1000)
            {
                //Response.StatusCode = 400; // Bad Request
                return NotFound("Book Id not found");
            }

            if (Convert.ToBoolean(Request.Query["isloggedin"]) == false)
            {
                //Response.StatusCode = 401;
                return Unauthorized("Users must be Authenticated");

            }

            //return File("/Sample.pdf", "application/pdf");
            //RedirectTOActionResult expects 3 things - action name(Here Book), controller name(Just Controller name i.e., not StoreController, but just Store), route values(here there is no route values i.e., parameters so keeping empty new {}).
            //return new RedirectToActionResult("Book", "Store", new { }); //Gives 302-Found
            //return new RedirectToActionResult("Book", "Store", new {id=bookId }, permanent: true);//Gives 301-Permanently moved
            //Can also use below line instead of above line
            //return RedirectToActionPermanent("Book", "Store", new { id = bookId });
            return LocalRedirectPermanent("store/books/{bookId}");
        }
    }
}
