using Employee_Management_System.Data;
using Employee_Management_System.Models;
using Employee_Management_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.Controllers
{
    public class TaskController : Controller
    {
        private readonly ApplicationDbContext _db;
        public TaskController(ApplicationDbContext db)
        {
            _db = db;
        }
        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> AssignLoad(int id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin"
                  || HttpContext.Session.GetInt32("AdminId") == null)

            {
                return RedirectToAction("Login", "LoginController2");
            }
            try
            {
                var emp = await _db.Employees.FirstOrDefaultAsync(e => e.EmployeeId == id);
                if (emp == null)
                {
                    return NotFound();
                }
                var data = new AdminTaskAssignViewModel
                {
                    AdminId = Convert.ToInt32(HttpContext.Session.GetInt32("AdminId")),
                   
                    EmployeeId = emp.EmployeeId,
                    EmployeeName = emp.FullName,
                    EmployeeEmail = emp.Email,
                    EmployeeImage = emp.ImagePath,
                    AssignDateTime = DateTime.UtcNow,
                    TaskStatus = "Pending"


                };
                return View(data);
            }
            catch (Exception)
            {
                ViewBag.Error = "Something went wrong while loading the dashboard.";
                return View();
            }

        }

        [HttpPost]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> AssignTask(AdminTaskAssignViewModel taskAssignViewModel)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin"
                  || HttpContext.Session.GetInt32("AdminId") == null)

            {
                return RedirectToAction("Login", "LoginController2");
            }
            try
            {
                if (ModelState.IsValid)
                {
                    var task = new AdminTaskAssign
                    {
                        AdminId = taskAssignViewModel.AdminId,
                        EmployeeId = taskAssignViewModel.EmployeeId,
                        EmployeeName = taskAssignViewModel.EmployeeName,
                        EmployeeEmail = taskAssignViewModel.EmployeeEmail,
                        EmployeeImage = taskAssignViewModel.EmployeeImage,
                        TaskQuery = taskAssignViewModel.TaskDescription??"",
                        TaskAssignDateTime = DateTime.UtcNow,
                        TaskDueDateTime = taskAssignViewModel.DueDateTime,
                        TaskStatus = "Pending" , 
                        Admin = null!,
                        Employee = null!,
                        SubmitTasks = new List<SubmitTask>()
                    };
                    _db.AssignTasks.Add(task);
                    await _db.SaveChangesAsync();
                    TempData["Success"] = "Task assigned successfully!";
                    return RedirectToAction("EmployeeList", "EmployeeDetails");
                }

                return View("AssignLoad", taskAssignViewModel);
            }


            catch (Exception)
            {
                ViewBag.Error = "Something went wrong.";
                return RedirectToAction("EmployeeList", "EmployeeDetails");
            }
        }
    }
}

