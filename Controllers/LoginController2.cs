using Employee_Management_System.Data;
using Employee_Management_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.Controllers
{
    public class LoginController2 : Controller
    {
        private readonly ApplicationDbContext _db;

        public LoginController2(ApplicationDbContext db)
        {
            _db = db;
        }

       
        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UserRole") == "Admin")
            {
                return RedirectToAction("AdminDashboard", "AdminDashboard");
            }

            if (HttpContext.Session.GetString("UserRole") == "Employee")
            {
                return RedirectToAction("EmployeeDashboard", "EmployeeDashboard");
            }

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> LogOut()
        {
            await Task.Run(() =>
            {
                HttpContext.Session.Clear();

            });
            
       
            TempData["Success"] = "Logged Out Successfully !";
            return RedirectToAction("Login", "LoginController2");
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginViewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(loginViewModel);
                if (loginViewModel == null)
                {
                    ViewBag.Error = "Invalid Login Fields";
                    return View(loginViewModel);
                }
                if (string.IsNullOrEmpty(loginViewModel.Role))
                {
                    ViewBag.Error = "Please select a role";
                    return View(loginViewModel);
                }
                if (loginViewModel.Role == "Admin")
                {
                    var admin = await _db.Admins.FirstOrDefaultAsync(a =>
                               a.Email == loginViewModel.Email &&
                               a.Password == loginViewModel.Password);
                    if (admin == null)
                    {
                        ViewBag.Error = "Invalid Admin Credentials";
                            return View(loginViewModel);
                    }
                    HttpContext.Session.SetString("UserRole", "Admin");
                    HttpContext.Session.SetInt32("AdminId", admin.AdminId);
                    TempData["Success"] = "Login successfully!";
                    return RedirectToAction("AdminDashboard", "AdminDashboard");
                }
                if (loginViewModel.Role == "Employee")
                {
                    var employee = await _db.Employees.FirstOrDefaultAsync(e =>
                    e.Email == loginViewModel.Email &&
                    e.Password == loginViewModel.Password);
                    if (employee == null)
                    {
                        ViewBag.Error = "Invalid Employee credentials";
                        return View(loginViewModel);
                    }

                    HttpContext.Session.SetString("UserRole", "Employee");
                    HttpContext.Session.SetInt32("EmployeeId", employee.EmployeeId);
                    TempData["Success"] = "Login successfully!";
                    return RedirectToAction("EmployeeDashboard", "EmployeeDashboard");
                }
                ViewBag.Error = "Please select a role";
                return View(loginViewModel);

            }
            catch (Exception) {
                ViewBag.Error = "Something went wrong. Try again.";
                return View(loginViewModel);

            }
        }
    }
}
