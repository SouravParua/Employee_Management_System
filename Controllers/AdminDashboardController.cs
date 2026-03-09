using Employee_Management_System.Data;
using Employee_Management_System.Models;
using Employee_Management_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Employee_Management_System.Controllers
{
    public class AdminDashboardController : Controller
    {

        private readonly ApplicationDbContext _db;

        public AdminDashboardController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> AdminDashboard()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin"
                     || HttpContext.Session.GetInt32("AdminId") == null
                )
            {
                return RedirectToAction("Login", "LoginController2");
            }
                try
            {
                
                int? adminId = HttpContext.Session.GetInt32("AdminId");
                if (adminId == null)
                    return RedirectToAction("Login", "LoginController2");
                var admin = await _db.Admins
                    .Include(a => a.Designation)
                    
                   . FirstOrDefaultAsync(
                    a => a.AdminId == adminId);
                if (admin == null)
                    return RedirectToAction("Login", "LoginController2");
                var data = new AdminDashboardViewModel
                {
                    AdminId = admin.AdminId,
                    FullName = admin.FullName,
                    Email = admin.Email,
                    PhoneNumber = admin.PhoneNumber,
                    DesignationId = admin.DesignationId,
                    DesignationName = admin.Designation?.DesignationName ?? "",
                    ImagePath = admin.ImagePath,

                };
                return View(data);
            }
            catch (Exception)
            {
                ViewBag.Error = "Something went wrong while loading the dashboard.";
                return RedirectToAction("Login", "LoginController2");
            }
        }
    }
}
