using Employee_Management_System.Data;
using Employee_Management_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Employee_Management_System.Controllers
{
    public class EmployeeViewSubmittedTaskController : Controller
    {
        private readonly ApplicationDbContext _db;
        public EmployeeViewSubmittedTaskController(ApplicationDbContext db)
        {
            _db = db;
        }
        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> viewSubmitedTask()
        {

            if (HttpContext.Session.GetString("UserRole") != "Employee" )
               
            {
                return RedirectToAction("Login", "LoginController2");
            }
            try
            {

                var empId = HttpContext.Session.GetInt32("EmployeeId");
                if (empId is null) {
                    return RedirectToAction("Login", "LoginController2");
                }
                var result = await _db.SubmitTasks
                    .Include(s => s.AdminTaskAssign)
                   
                    .Where(s => s.EmployeeId == empId)
                    .Select(s => new EmpViewSubmittedTask
                    {
                        TaskId = s.TaskId,

                        AdminName = s.AdminTaskAssign!.Admin.FullName,
                        AdminEmail = s.AdminTaskAssign!.Admin.Email,

                        TaskQuery = s.AdminTaskAssign!.TaskQuery,
                        TaskAssignDate = s.AdminTaskAssign!.TaskAssignDateTime,
                        TaskDueDate = s.AdminTaskAssign!.TaskDueDateTime,
                        TaskStatus = s.AdminTaskAssign!.TaskStatus,

                        SubmissionNote = s.SubmissionNote,
                        SubmissionFile = s.TaskFile,
                        SubmittedOn = s.SubmittedOn
                    })
                    .ToListAsync();
                return View("viewSubmitedTask", result);

            }
            catch (Exception ex)
            {

                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }
    }
}
