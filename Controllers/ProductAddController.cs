using Employee_Management_System.Data;
using Employee_Management_System.Models;
using Employee_Management_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.Controllers
{
    public class ProductAddController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public ProductAddController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> ShowAddProductFields()
        {
            var model = new AddProductViewModel
            {
                Categories = await _db.ProductCategories.ToListAsync()
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(AddProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await _db.ProductCategories.ToListAsync();
                return View("ShowAddProductFields", model);
            }

            string imagePath = "";
            if (model.ProductImage != null)
            {
                string folder = Path.Combine(_env.WebRootPath, "images/ProductImages");
                Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(model.ProductImage.FileName);
                string fullPath = Path.Combine(folder, fileName);

                using var stream = new FileStream(fullPath, FileMode.Create);
                await model.ProductImage.CopyToAsync(stream);

                imagePath = "/images/ProductImages/" + fileName;
            }

            var product = new AddProduct
            {
                ProductName = model.ProductName,
                ProductDescription = model.ProductDescription,
                ProductPrice = model.ProductPrice,
                ProductQuantity = model.ProductQuantity,
                ProductMainCatagory = (await _db.ProductCategories.FindAsync(model.ProductMainCategoryId))!.CategoryName,
                ProductSubCatagory = (await _db.ProductSubCategories.FindAsync(model.ProductSubCategoryId))!.SubCategoryName,
                ProductType = (await _db.ProductTypes.FindAsync(model.ProductTypeId))!.TypeName,
                ProductImage = imagePath
            };

            await _db.AddProducts.AddAsync(product);
            await _db.SaveChangesAsync();

            TempData["ProductAddSuccess"] = "Product added successfully!";
            return RedirectToAction("ShowAddProductFields");
        }

        // Cascading dropdown API
        [HttpGet]
        public async Task<JsonResult> GetSubCategories(int categoryId)
        {
            var subs = await _db.ProductSubCategories
                                .Where(s => s.CategoryId == categoryId)
                                .Select(s => new { s.SubCategoryId, s.SubCategoryName })
                                .ToListAsync();
            return Json(subs);
        }

        [HttpGet]
        public async Task<JsonResult> GetProductTypes(int subCategoryId)
        {
            var types = await _db.ProductTypes
                                .Where(t => t.SubCategoryId == subCategoryId)
                                .Select(t => new { t.TypeId, t.TypeName })
                                .ToListAsync();
            return Json(types);
        }
    }
}