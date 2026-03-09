using Microsoft.AspNetCore.Mvc;

namespace Employee_Management_System.Controllers
{
    public class ReportsController : Controller
    {

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult ViewReportsButton()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin"
          || HttpContext.Session.GetInt32("AdminId") == null
              )
            {
                return RedirectToAction("Login", "LoginController2");
            }
            return View();
        }
    }
}
