using Employee_Management_System.Data;
using Employee_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.Controllers
{
    public class TaskListController : Controller
    {
        private readonly ApplicationDbContext _db;
        public TaskListController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> TaskListAcc(string searchTerm)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            var empIdSession = HttpContext.Session.GetInt32("EmployeeId");

            if (userRole != "Employee" || empIdSession == null)
            {
              
                return RedirectToAction("Login", "LoginController2");
            }

            try
            {
                int empId = empIdSession.Value;

              
                var tasksQuery = _db.AssignTasks
                    .AsNoTracking()
                    .Include(t => t.Admin)
                    .Where(t => t.EmployeeId == empId);

             
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    searchTerm = searchTerm.Trim().ToLower();
                    tasksQuery = tasksQuery.Where(t =>
                        t.TaskId.ToString().Contains(searchTerm) ||
                        t.TaskQuery.ToLower().Contains(searchTerm) ||
                        t.TaskStatus.ToLower().Contains(searchTerm) ||
                        t.TaskAssignDateTime.ToString("dd MMM yyyy").ToLower().Contains(searchTerm) ||
                        t.TaskDueDateTime.ToString("dd MMM yyyy").ToLower().Contains(searchTerm)
                    );
                }

                var tasks = await tasksQuery
                    .OrderBy(t => t.TaskStatus == "Pending" ? 1
                              : t.TaskStatus == "Processing" ? 2
                              : t.TaskStatus == "Submitted" ? 3
                              :4
                    )
                    .ThenByDescending(t => t.TaskAssignDateTime)
                    .ToListAsync();

                ViewBag.SearchTerm = searchTerm;
                return View(tasks);
            }
            catch (Exception ex)
            {
               
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }
    }
}
