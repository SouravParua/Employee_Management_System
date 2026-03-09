using Employee_Management_System.Data;
using Employee_Management_System.Models;
using Employee_Management_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.Controllers
{
    public class TaskSubmitController : Controller
    {
        private readonly ApplicationDbContext _db;

        public TaskSubmitController(ApplicationDbContext db)
        {
            _db = db;
        }

       
        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> ViewTask(int id)
        {
          
            if (HttpContext.Session.GetString("UserRole") != "Employee" ||
                HttpContext.Session.GetInt32("EmployeeId") == null)
            {
                return RedirectToAction("Login", "LoginController2");
            }

            int empId = HttpContext.Session.GetInt32("EmployeeId")!.Value;

            var task = await _db.AssignTasks
                .AsNoTracking()
                .Include(t => t.Admin)
                .Include(t => t.Employee)
                .FirstOrDefaultAsync(t => t.TaskId == id && t.EmployeeId == empId);

            if (task == null)
                return NotFound();

            
            var SubmitpageVm = new SubmitTaskPageViewModel
            {
                TaskViewModel = new SubmitTaskViewModel
                {
                    TaskId = task.TaskId,
                    EmployeeId = task.EmployeeId,
                    EmployeeName = task.Employee.FullName,
                    AdminEmail = task.Admin.Email,
                    AdminPhoneNumber = task.Admin.PhoneNumber,
                    TaskQuery = task.TaskQuery,
                    TaskAssignDateTime = task.TaskAssignDateTime,
                    TaskDueDateTime = task.TaskDueDateTime,
                    SubmissionStatus = task.TaskStatus
                },
                Submit = new SubmitTaskPostViewModel
                {
                    TaskId = task.TaskId,
                    SubmissionStatus = task.TaskStatus
                }
            };

            return View(SubmitpageVm);
        }

       
        [HttpPost]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> SubmitTask(SubmitTaskPostViewModel submit)
        {
  
            if (HttpContext.Session.GetString("UserRole") != "Employee" ||
                HttpContext.Session.GetInt32("EmployeeId") == null)
            {
                return RedirectToAction("Login", "LoginController2");
            }

           
            if (!ModelState.IsValid)
            {
                var task = await _db.AssignTasks
                    .Include(t => t.Admin)
                    .Include(t => t.Employee)
                    .FirstOrDefaultAsync(t => t.TaskId == submit.TaskId);

                var SubmitpageVm = new SubmitTaskPageViewModel
                {
                    TaskViewModel = new SubmitTaskViewModel
                    {
                        TaskId = task!.TaskId,
                        EmployeeId = task.EmployeeId,
                        EmployeeName = task.Employee.FullName,
                        AdminEmail = task.Admin.Email,
                        AdminPhoneNumber = task.Admin.PhoneNumber,
                        TaskQuery = task.TaskQuery,
                        TaskAssignDateTime = task.TaskAssignDateTime,
                        TaskDueDateTime = task.TaskDueDateTime,
                        SubmissionStatus = task.TaskStatus
                    },
                    Submit = submit
                };

                return View("ViewTask", SubmitpageVm);
            }

            try
            {
                int empId = HttpContext.Session.GetInt32("EmployeeId")!.Value;
                string? fileName = null;

                if (submit.TaskFile != null)
                {
                    var folderPath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot/uploadTaskFiles"
                    );

                    Directory.CreateDirectory(folderPath);

                    fileName = Guid.NewGuid() + Path.GetExtension(submit.TaskFile.FileName);
                    var filePath = Path.Combine(folderPath, fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await submit.TaskFile.CopyToAsync(stream);
                }


                     var existingSubmission = await _db.SubmitTasks
                    .FirstOrDefaultAsync(s =>
                        s.TaskId == submit.TaskId &&
                       s.EmployeeId == empId
                    );

                if (existingSubmission == null)
                {
                    
                    var submitTask = new SubmitTask
                    {
                        TaskId = submit.TaskId,
                        EmployeeId = empId,
                        SubmissionStatus = submit.SubmissionStatus,
                        SubmissionNote = submit.SubmissionNote,
                        TaskFile = fileName,
                        SubmittedOn = DateTime.Now
                    };

                    _db.SubmitTasks.Add(submitTask);
                }
                else
                {
                    existingSubmission.SubmissionStatus = submit.SubmissionStatus;
                    existingSubmission.SubmissionNote = submit.SubmissionNote;

                    if (fileName != null)
                        existingSubmission.TaskFile = fileName;

                    existingSubmission.SubmittedOn = DateTime.Now;

                    _db.SubmitTasks.Update(existingSubmission);
                }


                var assignTask = await _db.AssignTasks.FindAsync(submit.TaskId);
                if (assignTask != null)
                    assignTask.TaskStatus = submit.SubmissionStatus;

                await _db.SaveChangesAsync();

                TempData["Success"] = "Task submitted successfully!";


                return RedirectToAction("TaskListAcc", "TaskList");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View("ViewTask", submit);
            }
        }
    }
}
