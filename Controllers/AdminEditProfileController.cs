using Employee_Management_System.Data;
using Employee_Management_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.Controllers
{
    public class AdminEditProfileController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AdminEditProfileController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: Admin Edit Profile
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> AdminEditDetails()
        {
            if (HttpContext.Session.GetString("AdminId") == null)
                return RedirectToAction("Login", "LoginController2");

            try
            {
                int? adminId = HttpContext.Session.GetInt32("AdminId");
                if (adminId == null)
                    return RedirectToAction("Login", "LoginController2");

                var admin = await _db.Admins
                    .Include(a => a.Designation)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.AdminId == adminId);

                if (admin == null)
                    return NotFound();

                // Get designations for dropdown
                var designations = await _db.Designations
                    .AsNoTracking()
                    .Select(d => new SelectListItem
                    {
                        Value = d.DesignationId.ToString(),
                        Text = d.DesignationName
                    }).ToListAsync();

                var model = new AdminEditProfileViewModel
                {
                    AdminId = admin.AdminId,
                    FullName = admin.FullName,
                    Email = admin.Email,
                    PhoneNumber = admin.PhoneNumber,
                    DesignationId = admin.DesignationId,
                    ExistingImage = admin.ImagePath,
                    DesignationList = designations
                };

                return View(model);
            }
            catch
            {
                TempData["Error"] = "Something went wrong while loading profile.";
                return RedirectToAction("AdminDashboard", "AdminDashboard");
            }
        }

        // POST: Update Profile
        [HttpPost]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> EditProfile(AdminEditProfileViewModel model)
        {
            if (HttpContext.Session.GetString("AdminId") == null)
                return RedirectToAction("Login", "LoginController2");

            if (!ModelState.IsValid)
            {
                // reload dropdown if validation fails
                model.DesignationList = await _db.Designations
                    .AsNoTracking()
                    .Select(d => new SelectListItem
                    {
                        Value = d.DesignationId.ToString(),
                        Text = d.DesignationName
                    }).ToListAsync();

                return View("AdminEditDetails", model);
            }

            try
            {
                int? adminId = HttpContext.Session.GetInt32("AdminId");
                var admin = await _db.Admins.FirstOrDefaultAsync(a => a.AdminId == adminId);

                if (admin == null)
                    return NotFound();

                // Update basic info
                admin.FullName = model.FullName;
                admin.Email = model.Email;
                admin.PhoneNumber = model.PhoneNumber;
                admin.DesignationId = model.DesignationId;

                // Image upload
                if (model.NewImage != null && model.NewImage.Length > 0)
                {
                    var allowedExt = new[] { ".jpg", ".jpeg", ".png" };
                    var ext = Path.GetExtension(model.NewImage.FileName).ToLower();

                    if (!allowedExt.Contains(ext))
                    {
                        ModelState.AddModelError("", "Only JPG, JPEG, PNG images allowed.");
                        model.DesignationList = await _db.Designations
                            .AsNoTracking()
                            .Select(d => new SelectListItem
                            {
                                Value = d.DesignationId.ToString(),
                                Text = d.DesignationName
                            }).ToListAsync();
                        return View("AdminEditDetails", model);
                    }

                    string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "admins");
                    Directory.CreateDirectory(folder);

                    string fileName = Guid.NewGuid() + ext;
                    string filePath = Path.Combine(folder, fileName);

                    // Delete old image
                    if (!string.IsNullOrEmpty(admin.ImagePath))
                    {
                        string oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", admin.ImagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }

                    // Save new image
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.NewImage.CopyToAsync(stream);
                    }

                    admin.ImagePath = "/images/admins/" + fileName;
                }

                await _db.SaveChangesAsync();
                TempData["Success"] = "Profile updated successfully!";
                return RedirectToAction("AdminDashboard", "AdminDashboard");
            }
            catch
            {
                TempData["Error"] = "Update failed.";
                model.DesignationList = await _db.Designations
                    .AsNoTracking()
                    .Select(d => new SelectListItem
                    {
                        Value = d.DesignationId.ToString(),
                        Text = d.DesignationName
                    }).ToListAsync();
                return View("AdminEditDetails", model);
            }
        }
    }
}