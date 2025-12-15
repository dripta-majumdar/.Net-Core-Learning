using Microsoft.AspNetCore.Mvc;
using ControllerExample.Models;
namespace ControllerExample.Controllers
{
    [Controller]
    //Also must instantiate the controller class as public otherwise it will throw error
    //When ever we have Controller as th suffix then it is considerd as controller by default by asp.net core framework 
    public class HomeController :Controller
    {
        [Route("Home")]
        [Route("/")]
        public ContentResult Index()
        {
            //return new ContentResult()
            //{
            //    Content = "Hello from method1 ",
            //    ContentType = "text/plain"
            //};
            return Content("Hello from method1 ", "text/plain");

            
        }

        [Route("About")]
        public string About()
        {
            return "This is About section";
        }

        [Route("contactUs/{mobile:regex(^\\d{{10}}$)}")]
        public string Contact()
        {
            return "This is Contact page";
        }

        [Route("Person")]
        public JsonResult Person() //This is the way how we can return a Json type result. Here we are creating a JsonResult type class.
        {
            Person person = new Person()
            {
                id = Guid.NewGuid(),
                FirstName = "Dripta",
                LastName = "Majumdar",
                age = 22
            };
            return new JsonResult(person);

        }

        [Route("file-download")]
        public VirtualFileResult FileDownload()
        {
            //return new VirtualFileResult("/sample.pdf", "application/pdf");
            //or in shortcut can also write File in place of VirtualFileResult as we have inherited the Controller class from the 
            return File("/sample.pdf", "application/pdf");

        }

        [Route("file-download2")]
        public PhysicalFileResult FileDownload2()
        {
            return new PhysicalFileResult(@"C:\Users\DRIPTA MAJUMDAR\OneDrive - EFKON INDIA Pvt. Ltd\Desktop\.net Learning\Udemy\ControllerExample\Sample.pdf",
                "application/pdf");
        }
        [Route("file-download3")]
        public FileContentResult FileDownload3()
        {

            byte[] bytes= System.IO.File.ReadAllBytes(@"C:\\Users\\DRIPTA MAJUMDAR\\OneDrive - EFKON INDIA Pvt. Ltd\\Desktop\\.net Learning\\Udemy\\ControllerExample\\Sample.pdf");
            return new FileContentResult(bytes, "application/pdf");
        }

        [Route("file-download4")]
        public IActionResult FileDownload4()
        {
            return File("/sample.pdf", "application/pdf");
        }
    }
}
