using Employee_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
           : base(options)
        { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<AdminTaskAssign> AssignTasks { get; set; }

        public DbSet<AddProduct> AddProducts { get; set; }

        public DbSet<SubmitTask> SubmitTasks { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Designation> Designations { get; set; }
        // Data/ApplicationDbContext.cs
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<ProductSubCategory> ProductSubCategories { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Employees → Department
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany() // or .WithMany(d => d.Employees) if you have collection
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict); // important change

            // Admin → Designation
            modelBuilder.Entity<Admin>()
                .HasOne(a => a.Designation)
                .WithMany()
                .HasForeignKey(a => a.DesignationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Designation → Department
            modelBuilder.Entity<Designation>()
                .HasOne(d => d.Department)
                .WithMany()
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // SubmitTask → AdminTaskAssign
            modelBuilder.Entity<SubmitTask>()
                .HasOne(s => s.AdminTaskAssign)
                .WithMany(a => a.SubmitTasks)
                .HasForeignKey(s => s.TaskId)
                .OnDelete(DeleteBehavior.Restrict);

            //product category 
            modelBuilder.Entity<ProductCategory>().HasData(
       new ProductCategory { CategoryId = 1, CategoryName = "Electronics" },
       new ProductCategory { CategoryId = 2, CategoryName = "Clothing" },
       new ProductCategory { CategoryId = 3, CategoryName = "Books" }
   );

            modelBuilder.Entity<ProductSubCategory>().HasData(
                new ProductSubCategory { SubCategoryId = 1, SubCategoryName = "Mobile Phones", CategoryId = 1 },
                new ProductSubCategory { SubCategoryId = 2, SubCategoryName = "Laptops", CategoryId = 1 },
                new ProductSubCategory { SubCategoryId = 3, SubCategoryName = "Men Clothing", CategoryId = 2 },
                new ProductSubCategory { SubCategoryId = 4, SubCategoryName = "Women Clothing", CategoryId = 2 },
                new ProductSubCategory { SubCategoryId = 5, SubCategoryName = "Fiction", CategoryId = 3 },
                new ProductSubCategory { SubCategoryId = 6, SubCategoryName = "Non-Fiction", CategoryId = 3 }
            );

            modelBuilder.Entity<ProductType>().HasData(
                new ProductType { TypeId = 1, TypeName = "Smartphones", SubCategoryId = 1 },
                new ProductType { TypeId = 2, TypeName = "Feature Phones", SubCategoryId = 1 },
                new ProductType { TypeId = 3, TypeName = "Gaming Laptops", SubCategoryId = 2 },
                new ProductType { TypeId = 4, TypeName = "Ultrabooks", SubCategoryId = 2 },
                new ProductType { TypeId = 5, TypeName = "T-Shirts", SubCategoryId = 3 },
                new ProductType { TypeId = 6, TypeName = "Jeans", SubCategoryId = 3 },
                new ProductType { TypeId = 7, TypeName = "Dresses", SubCategoryId = 4 },
                new ProductType { TypeId = 8, TypeName = "Skirts", SubCategoryId = 4 },
                new ProductType { TypeId = 9, TypeName = "Novels", SubCategoryId = 5 },
                new ProductType { TypeId = 10, TypeName = "Short Stories", SubCategoryId = 5 },
                new ProductType { TypeId = 11, TypeName = "Biographies", SubCategoryId = 6 },
                new ProductType { TypeId = 12, TypeName = "History Books", SubCategoryId = 6 }
            );
        }
    }
}
