using System.Web.Mvc;

public class StudentController : Controller
{
    // GET: /Student/Details
    public ActionResult Details()
    {
        ViewBag.Id = 1;
        ViewBag.Name = "Alex";
        ViewBag.Email = "alex@example.com";
        return View();
    }
}
