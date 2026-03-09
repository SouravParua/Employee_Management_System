using Employee_Management_System.Data;
using Employee_Management_System.Models;
using Employee_Management_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.IO;
using System.Transactions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Employee_Management_System.Controllers
{
    public class EmpTaskReportsController : Controller
    {
        private readonly ApplicationDbContext _db;

        public EmpTaskReportsController(ApplicationDbContext db)
        {
            _db = db;
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult EmployeeTaskReport()
        {

            if (HttpContext.Session.GetString("UserRole") != "Admin" ||
                HttpContext.Session.GetInt32("AdminId") == null
                )
            {
                return RedirectToAction("Login", "LoginController2");
            }
            return View();
        }

        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> EmployeeTaskReportView(string status)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin" ||
                HttpContext.Session.GetInt32("AdminId") == null
                )
            {
                return RedirectToAction("Login", "LoginController2");
            }
            try
            {
                if (string.IsNullOrEmpty(status))
                    return BadRequest();

                List<TaskReportViewModel> result;
                int adminId = HttpContext.Session.GetInt32("AdminId")!.Value;

                if (status == "Pending")
                {
                    result = await _db.AssignTasks

                                    .Where(t => t.TaskStatus == "Pending" && t.AdminId == adminId)
                                    .Select(t => new TaskReportViewModel
                                    {
                                        TaskId = t.TaskId,
                                        EmployeeId = t.EmployeeId,
                                        EmployeeName = t.EmployeeName,
                                        EmployeeEmail = t.EmployeeEmail,

                                        EmployeeImage = t.EmployeeImage,
                                        TaskAssignQuery = t.TaskQuery,
                                        TaskAssignDate = t.TaskAssignDateTime,
                                        TaskDueDate = t.TaskDueDateTime,
                                        TaskStatus = t.TaskStatus


                                    })
                                    .ToListAsync();
                }
                else if (status == "Processing" || status == "Submitted")
                {
                    result = await _db.SubmitTasks
                        .Include(s => s.AdminTaskAssign)

                        .Where(s => s.SubmissionStatus == status
                                        && s.AdminTaskAssign != null
                                        && s.AdminTaskAssign.AdminId == adminId)
                        .Select(s => new TaskReportViewModel
                        {
                            TaskId = s.TaskId,

                            EmployeeId = s.EmployeeId,
                            EmployeeName = s.AdminTaskAssign!.EmployeeName,
                            EmployeeEmail = s.AdminTaskAssign.EmployeeEmail,
                            EmployeeImage = s.AdminTaskAssign.EmployeeImage,

                            TaskAssignQuery = s.AdminTaskAssign.TaskQuery,
                            TaskAssignDate = s.AdminTaskAssign.TaskAssignDateTime,
                            TaskDueDate = s.AdminTaskAssign.TaskDueDateTime,
                            TaskStatus = s.SubmissionStatus,

                            SubmissionNote = s.SubmissionNote,
                            SubmissionFile = s.TaskFile,
                            SubmittedOn = s.SubmittedOn
                        })
                        .ToListAsync();
                }
                else
                {
                    result = new List<TaskReportViewModel>();
                }
                return PartialView("_TaskReportTableView", result);

            }
            catch (Exception ex)
            {

                return View("", ex.Message);
            }
        }

        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult ViewSubmissionFile(string fileName)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin" ||
               HttpContext.Session.GetInt32("AdminId") == null
               )
            {
                return RedirectToAction("Login", "LoginController2");
            }
            try
            {
                if (string.IsNullOrEmpty(fileName))
                    return NotFound();

                var filePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot", "uploadTaskFiles", fileName);
               
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound();
                }
                return PhysicalFile(filePath, "application/octet-stream", fileName);

            }
            catch (Exception ex)
            {

                return View("", ex.Message);
            }

        }


        [HttpPost]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> DeleteTask(int taskId)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin" ||
               HttpContext.Session.GetInt32("AdminId") == null
               )
            {
                return RedirectToAction("Login", "LoginController2");
            }

            using var transaction = await _db.Database.BeginTransactionAsync();
            
            try
            {
                var submitTaskData = await _db.SubmitTasks
                     .FirstOrDefaultAsync(s => s.TaskId == taskId);

                if (submitTaskData != null)

                { 
                    if (!string.IsNullOrEmpty(submitTaskData.TaskFile))
                    {
                        var filePath = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot", "uploadTaskFiles", submitTaskData.TaskFile);

                        if (System.IO.File.Exists(filePath))
                            System.IO.File.Delete(filePath);

                    }


                   _db.SubmitTasks.Remove(submitTaskData);
                   await _db.SaveChangesAsync();
                }

                var assignTaskData = await _db.AssignTasks
                          .FirstOrDefaultAsync(t => t.TaskId == taskId);

               if(assignTaskData != null)
               {
                _db.AssignTasks.Remove(assignTaskData);
                await _db.SaveChangesAsync();
               }
                await transaction.CommitAsync();
               return RedirectToAction("EmployeeTaskReport");
         
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
             
                return BadRequest(ex.Message);

            }

        }
    }
}
