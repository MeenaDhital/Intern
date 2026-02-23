using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

using System.Web.Mvc;

public class UserController : Controller
{
    // GET: Display the form
    public ActionResult Index()
    {
        return View();
    }
    
    // POST: Handle form submission
    [HttpPost]
    public ActionResult Submit(Person person)
    {
        if (ModelState.IsValid)
        {
            // Data is received here
            ViewBag.Message = "Success! Name: " + person.Name + 
                              ", Email: " + person.Email + 
                              ", Age: " + person.Age;
            return View("Result", person);
        }
        return View("Index");
    }
    
    // Display result
    public ActionResult Result(Person person)
    {
        return View(person);
    }
}
}