using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Services; // Since the CitiesService class is in Services folder/namespace and this folder/project is outside the DIExample, so forst we need to add the reference of the Service project in DIExample by doing Add Project Reference. After that only we can use the using Services, by importing the Services namespace(i.e., using Services).
using ServiceContracts;
namespace DIExample.Controllers
{
    //Flow is that first  the compiler compiler goes tot the Program.cs and then it goes through all the imports and when it reaches to app.MapControllers(), then it reaches to the HomeController, then it goes to the HomeController constructor and then when it creates the object and then it goes to the Index() method and when it reaches return View(), then it reaches to the View folder then it goes to the index.cshtml and then all the City names are displayed as list and appropraite css is applied.
    public class HomeController : Controller
    {
        //A field of type CitiesService. It can store a reference to a CitiesService object. readonly means: It can be assigned only once Usually inside the constructor
        //At this moment: NO object is created yet
        //_citiesService is just empty
        private readonly ICitiesService _citiesService1; // Always make the reference variable as readonly field. Our objective is to create a object of the CitiesService.
        private readonly ICitiesService _citiesService2;
        private readonly ICitiesService _citiesService3;
        // Constructor
        //This  is the concept of Encapsulation. Creating private readonly field and initializing it inside the constructor as object.
        public HomeController(ICitiesService citiesService1, ICitiesService citiesService2, ICitiesService citiesService3)
        {
            //_citiesService = new CitiesService(); // Manually creating the object of the CitiesService class.
            _citiesService1 = citiesService1;
            _citiesService2 = citiesService2;
            _citiesService3 = citiesService3;
        }

        [Route("/")]
        public IActionResult Index()
        {
            List<string> cities = _citiesService1.GetCities(); // Using the object of CitiesService class to call the GetCities() method to get the list of cities.

            ViewBag.InstanceId_CitiesService1 = _citiesService1.ServiceInstanceId;
            ViewBag.InstanceId_CitiesService2 = _citiesService2.ServiceInstanceId;  
            ViewBag.InstanceId_CitiesService3 = _citiesService3.ServiceInstanceId;
            return View(cities);
        }
    }
}
