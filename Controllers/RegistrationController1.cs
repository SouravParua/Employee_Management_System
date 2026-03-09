using Employee_Management_System.Data;
using Employee_Management_System.Models;
using Employee_Management_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management_System.Controllers
{
    public class RegistrationController1 : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public RegistrationController1(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // GET: Register Page
        
        [HttpGet]
        public IActionResult Index()
        {
            return View(new RegisterViewModel());
        }

        public IActionResult TestToast()
        {
            TempData["Success"] = "Toast system is working!";
            return RedirectToAction("Index");
        }

        // POST: Register User
      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View("Index", model);

            // Check duplicate email
            bool emailExists =
                _db.Admins.Any(a => a.Email == model.Email) ||
                _db.Employees.Any(e => e.Email == model.Email);

            if (emailExists)
            {
                TempData["Error"] = "Email already exists!";
                return RedirectToAction("Index");
            }

           
            // Save Image
           
            string imagePath = "";

            if (model.ImagePath != null)
            {
                string folder = Path.Combine(_env.WebRootPath, "images");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(model.ImagePath.FileName);
                string fullPath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await model.ImagePath.CopyToAsync(stream);
                }

                imagePath = "/images/" + fileName;
            }

            try
            {
       
                // ADMIN REGISTRATION
          
                if (model.Role == "Admin")
                {
                    var admin = new Admin
                    {
                        FullName = model.FullName,
                        Email = model.Email,
                        Password = model.Password,
                        ConformPassword = model.ConformPassword,
                        PhoneNumber = model.PhoneNumber,
                        DepartmentId = model.DepartmentId,
                        DesignationId = model.DesignationId,
                        ImagePath = imagePath
                    };

                    _db.Admins.Add(admin);
                }

             
                // EMPLOYEE REGISTRATION
                
                else
                {
                    var employee = new Employee
                    {
                        FullName = model.FullName,
                        Email = model.Email,
                        Password = model.Password,
                        ConformPassword = model.ConformPassword,
                        PhoneNumber = model.PhoneNumber,
                        DepartmentId = model.DepartmentId,
                        DesignationId = model.DesignationId,
                        Salary = model.Salary ?? 0,
                        ImagePath = imagePath
                    };

                    _db.Employees.Add(employee);
                }

                await _db.SaveChangesAsync();

                TempData["Success"] = "Registration completed successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.InnerException?.Message ?? ex.Message;
                return View("Index");
            }
        
        }
    
    
    }

}