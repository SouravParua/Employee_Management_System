using Employee_Management_System.Data;
using Employee_Management_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.Controllers
{
    public class EditProfileByEmployeeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public EditProfileByEmployeeController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ================= GET =================
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [HttpGet]
        public async Task<IActionResult> ShowEmpEditDetails()
        {
            TempData.Clear();

            if (HttpContext.Session.GetString("UserRole") != "Employee" ||
                HttpContext.Session.GetInt32("EmployeeId") == null)
            {
                return RedirectToAction("Login", "LoginController2");
            }

            try
            {
                int employeeId = HttpContext.Session.GetInt32("EmployeeId")!.Value;

                // <-- Include Designation here
                var employee = await _db.Employees
                    .Include(e => e.Designation)
                    .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

                if (employee == null)
                {
                    TempData["Error"] = "Employee not found.";
                    return RedirectToAction("Login", "LoginController2");
                }

                var data = new EditProfileByEmployeeViewModel
                {
                    EmployeeId = employee.EmployeeId,
                    FullName = employee.FullName,
                    PhoneNumber = employee.PhoneNumber,
                    ExistingImage = employee.ImagePath,
                    Email = employee.Email,
                    DesignationId = employee.DesignationId,
                    DesignationName = employee.Designation?.DesignationName, 
                    Salary = employee.Salary
                };

                return View("ShowEmpEditDetails", data);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Something went wrong while loading the profile.";
                return BadRequest(ex.Message);
            }
        }

        // ================= POST =================
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [HttpPost]
        public async Task<IActionResult> EmpEditDetails(EditProfileByEmployeeViewModel empEditModel)
        {
            TempData.Clear();

            if (HttpContext.Session.GetString("UserRole") != "Employee" ||
                HttpContext.Session.GetInt32("EmployeeId") == null)
            {
                return RedirectToAction("Login", "LoginController2");
            }

            try
            {
                if (!ModelState.IsValid)
                {
                    return View("ShowEmpEditDetails", empEditModel);
                }

                // Use Include for consistency if you need Designation later
                var employee = await _db.Employees
                    .Include(e => e.Designation)
                    .FirstOrDefaultAsync(e => e.EmployeeId == empEditModel.EmployeeId);

                if (employee == null)
                {
                    TempData["Error"] = "Employee not found.";
                    return RedirectToAction("Login", "LoginController2");
                }

                // Update basic info
                employee.FullName = empEditModel.FullName;
                employee.PhoneNumber = empEditModel.PhoneNumber;

                // Handle image upload
                if (empEditModel.NewImage != null)
                {
                    string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                    Directory.CreateDirectory(folderPath);

                    string extension = Path.GetExtension(empEditModel.NewImage.FileName);
                    string fileName = Guid.NewGuid() + extension;
                    string filePath = Path.Combine(folderPath, fileName);

                    // Delete old image if exists
                    if (!string.IsNullOrEmpty(employee.ImagePath))
                    {
                        string oldImagePath = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot",
                            employee.ImagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await empEditModel.NewImage.CopyToAsync(stream);
                    }

                    employee.ImagePath = "/images/" + fileName;
                }

                _db.Update(employee);
                await _db.SaveChangesAsync();

                TempData["Success"] = "Profile Updated Successfully!";
                return RedirectToAction("EmployeeDashboard", "EmployeeDashboard");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Something went wrong. Please try again.";
                return BadRequest(ex.Message);
            }
        }
    }
}