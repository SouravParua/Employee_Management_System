using Employee_Management_System.Data;
using Employee_Management_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.Controllers
{
    public class EmployeeDashboardController : Controller
    {

        private readonly ApplicationDbContext _db;
        public EmployeeDashboardController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> EmployeeDashboard()
        {
            try
            {
                // Role check
                if (HttpContext.Session.GetString("UserRole") != "Employee" ||
                    HttpContext.Session.GetInt32("EmployeeId") == null)
                {
                    return RedirectToAction("Login", "LoginController2");
                }

                int? employeeId = HttpContext.Session.GetInt32("EmployeeId");
                if (employeeId == null)
                    return RedirectToAction("Login", "LoginController2");

                var employee = await _db.Employees
                    .Include(e => e.Designation)  // <-- load designation
                    .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

                if (employee == null)
                    return RedirectToAction("Login", "LoginController2");

                var data = new EmployeeDashboardViewModel
                {
                    EmployeeId = employee.EmployeeId,
                    FullName = employee.FullName,
                    Email = employee.Email,
                    PhoneNumber = employee.PhoneNumber,
                    DesignationId = employee.DesignationId,
                    DesignationName = employee.Designation?.DesignationName, // now populated
                    Salary = employee.Salary,
                    ImagePath = employee.ImagePath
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
