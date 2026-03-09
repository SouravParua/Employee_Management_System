using Employee_Management_System.Data;
using Employee_Management_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.Controllers
{
    public class EmployeeDetailsEditController : Controller
    {
        private readonly ApplicationDbContext _db;

        public EmployeeDetailsEditController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ================================
        // GET : LOAD EDIT PAGE
        // ================================
        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> Edit(int id)
        {
            if (HttpContext.Session.GetString("AdminId") == null)
                return RedirectToAction("Login", "LoginController2");

            var emp = await _db.Employees.FindAsync(id);

            if (emp == null)
                return NotFound();

            var model = new EmployeeListViewModel
            {
                EmployeeId = emp.EmployeeId,
                FullName = emp.FullName,
                Email = emp.Email,
                PhoneNumber = emp.PhoneNumber,
                Salary = emp.Salary,
                DesignationId = emp.DesignationId,
                ImagePath = emp.ImagePath,

                // Load dropdown list
                DesignationList = await _db.Designations
                    .Select(d => new SelectListItem
                    {
                        Value = d.DesignationId.ToString(),
                        Text = d.DesignationName
                    }).ToListAsync()
            };

            return View(model);
        }

        // ================================
        // POST : SAVE EDIT
        // ================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> Edit(EmployeeListViewModel editmodel)
        {
            if (HttpContext.Session.GetString("AdminId") == null)
                return RedirectToAction("Login", "LoginController2");

            if (!ModelState.IsValid)
                return View(editmodel);

            try
            {
                var emp = await _db.Employees
                    .FirstOrDefaultAsync(e => e.EmployeeId == editmodel.EmployeeId);

                if (emp == null)
                    return NotFound();

                emp.Email = editmodel.Email;
                emp.Salary = editmodel.Salary;
                emp.DesignationId = editmodel.DesignationId;

                await _db.SaveChangesAsync();

                TempData["Success"] = "Employee updated successfully!";

                return RedirectToAction("EmployeeList", "EmployeeDetails");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.InnerException?.Message ?? ex.Message;
                return View(editmodel);
            }
        }
    }
}