using Employee_Management_System.Data;
using Employee_Management_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.Controllers
{
    public class EmployeeDetails : Controller
    {
        private readonly ApplicationDbContext _db;

        public EmployeeDetails(ApplicationDbContext db)
        {
            _db = db;
        }

        // ================= EMPLOYEE LIST =================
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> EmployeeList()
        {
            if (HttpContext.Session.GetString("AdminId") == null)
                return RedirectToAction("Login", "LoginController2");

            try
            {
                TempData.Remove("Success");

                var employees = await _db.Employees
                    .Include(e => e.Designation)
                    .Select(e => new EmployeeListViewModel
                    {
                        EmployeeId = e.EmployeeId,
                        FullName = e.FullName,
                        Email = e.Email,
                        PhoneNumber = e.PhoneNumber,
                        Salary = e.Salary,
                        Designation = e.Designation != null ? e.Designation.DesignationName : "",
                        ImagePath = e.ImagePath
                    })
                    .ToListAsync();

                return View("EmployeeDetails", employees);
            }
            catch (Exception)
            {
                ViewBag.Error = "Something went wrong while loading the dashboard.";
                return RedirectToAction("Login", "LoginController2");
            }
        }

        // ================= DELETE EMPLOYEE =================
        [HttpPost("EmployeeDetails/Delete/{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null ||
                HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Login", "LoginController2");
            }

            try
            {
                var employee = await _db.Employees.FindAsync(id);

                if (employee == null)
                    return NotFound();

                _db.Employees.Remove(employee);
                await _db.SaveChangesAsync();

                TempData["Success"] = "Employee removed successfully!";
                return RedirectToAction("EmployeeList");
            }
            catch
            {
                TempData["Error"] = "Error deleting employee.";
                return RedirectToAction("EmployeeList");
            }
        }

        // ================= SEARCH EMPLOYEE =================
        [HttpGet]
        public async Task<IActionResult> Search(string query)
        {
            if (HttpContext.Session.GetString("AdminId") == null)
                return RedirectToAction("Login", "LoginController2");

            try
            {
                var employeesQuery = _db.Employees
                    .Include(e => e.Designation)
                    .AsNoTracking();

                if (!string.IsNullOrWhiteSpace(query))
                {
                    query = query.Trim().ToLower();

                    employeesQuery = employeesQuery.Where(e =>
                        e.EmployeeId.ToString().Contains(query) ||
                        e.FullName.ToLower().Contains(query) ||
                        e.Email.ToLower().Contains(query) ||
                        e.PhoneNumber.ToLower().Contains(query) ||
                        e.Salary.ToString().Contains(query) ||
                        (e.Designation != null &&
                         e.Designation.DesignationName.ToLower().Contains(query))
                    );
                }

                var results = await employeesQuery
                    .Select(e => new EmployeeListViewModel
                    {
                        EmployeeId = e.EmployeeId,
                        FullName = e.FullName,
                        Email = e.Email,
                        PhoneNumber = e.PhoneNumber,
                        Salary = e.Salary,
                        Designation = e.Designation != null ? e.Designation.DesignationName : "",
                        ImagePath = e.ImagePath
                    })
                    .ToListAsync();

                return PartialView("_EmployeeTableRows", results);
            }
            catch
            {
                return StatusCode(500, "Internal server error");
            }
        }
    }
}