using Microsoft.EntityFrameworkCore;
using BuilderManager.Models;
using Task = BuilderManager.Models.Task;

namespace BuilderManager.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Client> Clients { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<StockTransaction> StockTransactions { get; set; }
        public DbSet<MaterialUsage> MaterialUsages { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<ProjectEmployee> ProjectEmployees { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Task> Tasks { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<AppNotification> Notifications { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlite("Data Source=BuilderManager.db");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Client>().HasMany(c => c.Projects).WithOne(p => p.Client).HasForeignKey(p => p.ClientId);
            modelBuilder.Entity<Client>().HasMany(c => c.Invoices).WithOne(i => i.Client).HasForeignKey(i => i.ClientId);
            modelBuilder.Entity<Project>().HasMany(p => p.Tasks).WithOne(t => t.Project).HasForeignKey(t => t.ProjectId);
            modelBuilder.Entity<Project>().HasMany(p => p.MaterialUsages).WithOne(m => m.Project).HasForeignKey(m => m.ProjectId);
            modelBuilder.Entity<Project>().HasMany(p => p.ProjectEmployees).WithOne(pe => pe.Project).HasForeignKey(pe => pe.ProjectId);
            modelBuilder.Entity<Employee>().HasMany(e => e.ProjectEmployees).WithOne(pe => pe.Employee).HasForeignKey(pe => pe.EmployeeId);
            modelBuilder.Entity<Employee>().HasMany(e => e.Attendances).WithOne(a => a.Employee).HasForeignKey(a => a.EmployeeId);
            modelBuilder.Entity<Employee>().HasMany(e => e.Payrolls).WithOne(p => p.Employee).HasForeignKey(p => p.EmployeeId);
            modelBuilder.Entity<Material>().HasMany(m => m.Usages).WithOne(u => u.Material).HasForeignKey(u => u.MaterialId);
            modelBuilder.Entity<Material>().HasMany(m => m.Transactions).WithOne(t => t.Material).HasForeignKey(t => t.MaterialId);
            modelBuilder.Entity<Invoice>().HasMany(i => i.Items).WithOne(it => it.Invoice).HasForeignKey(it => it.InvoiceId);

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Client>().HasData(
                new Client { Id = 1, Name = "John Anderson", Company = "Anderson Builders", Email = "john@anderson.com", Phone = "555-0101", City = "New York", Status = ClientStatus.VIP, TotalRevenue = 125000, CreatedAt = DateTime.Now.AddMonths(-6) },
                new Client { Id = 2, Name = "Sarah Mitchell", Company = "Mitchell Construction", Email = "sarah@mitchell.com", Phone = "555-0102", City = "Chicago", Status = ClientStatus.Active, TotalRevenue = 75000, CreatedAt = DateTime.Now.AddMonths(-3) },
                new Client { Id = 3, Name = "Robert Chen", Company = "Chen Developments", Email = "robert@chen.com", Phone = "555-0103", City = "Los Angeles", Status = ClientStatus.Active, TotalRevenue = 200000, CreatedAt = DateTime.Now.AddMonths(-8) }
            );

            modelBuilder.Entity<Material>().HasData(
                new Material { Id = 1, Name = "Portland Cement", SKU = "CEM-001", Category = "Concrete", Supplier = "BuildSupply Co", Unit = "bags", Quantity = 500, MinimumStock = 100, UnitCost = 12.50m, SellingPrice = 18.00m, Location = "Warehouse A", LastUpdated = DateTime.Now },
                new Material { Id = 2, Name = "Steel Rebar 12mm", SKU = "STL-012", Category = "Steel", Supplier = "MetalWorks Inc", Unit = "tons", Quantity = 15, MinimumStock = 5, UnitCost = 850m, SellingPrice = 1100m, Location = "Yard B", LastUpdated = DateTime.Now },
                new Material { Id = 3, Name = "Plywood 18mm", SKU = "PLY-018", Category = "Wood", Supplier = "TimberPro", Unit = "sheets", Quantity = 200, MinimumStock = 50, UnitCost = 35m, SellingPrice = 50m, Location = "Warehouse A", LastUpdated = DateTime.Now },
                new Material { Id = 4, Name = "PVC Pipe 4\"", SKU = "PVC-004", Category = "Plumbing", Supplier = "PlumbAll", Unit = "meters", Quantity = 80, MinimumStock = 100, UnitCost = 8m, SellingPrice = 12m, Location = "Warehouse C", LastUpdated = DateTime.Now },
                new Material { Id = 5, Name = "Electrical Wire 2.5mm", SKU = "ELW-025", Category = "Electrical", Supplier = "ElecSupply", Unit = "meters", Quantity = 1200, MinimumStock = 500, UnitCost = 1.2m, SellingPrice = 2m, Location = "Warehouse C", LastUpdated = DateTime.Now }
            );

            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = 1, FirstName = "Mike", LastName = "Johnson", Role = "Site Manager", Department = "Management", Email = "mike@company.com", Phone = "555-0201", Status = EmployeeStatus.Active, HourlyRate = 45, MonthlySalary = 7200, HireDate = DateTime.Now.AddYears(-3) },
                new Employee { Id = 2, FirstName = "Lisa", LastName = "Wang", Role = "Architect", Department = "Design", Email = "lisa@company.com", Phone = "555-0202", Status = EmployeeStatus.Active, HourlyRate = 55, MonthlySalary = 8800, HireDate = DateTime.Now.AddYears(-2) },
                new Employee { Id = 3, FirstName = "Carlos", LastName = "Rivera", Role = "Engineer", Department = "Engineering", Email = "carlos@company.com", Phone = "555-0203", Status = EmployeeStatus.Active, HourlyRate = 40, MonthlySalary = 6400, HireDate = DateTime.Now.AddYears(-1) },
                new Employee { Id = 4, FirstName = "Emma", LastName = "Davis", Role = "Accountant", Department = "Finance", Email = "emma@company.com", Phone = "555-0204", Status = EmployeeStatus.Active, HourlyRate = 35, MonthlySalary = 5600, HireDate = DateTime.Now.AddMonths(-8) }
            );

            modelBuilder.Entity<Supplier>().HasData(
                new Supplier { Id = 1, Name = "BuildSupply Co", ContactPerson = "Tom Harris", Email = "tom@buildsupply.com", Phone = "555-0301", Category = "General Materials", Status = SupplierStatus.Active, TotalPurchased = 45000, CreatedAt = DateTime.Now.AddYears(-2) },
                new Supplier { Id = 2, Name = "MetalWorks Inc", ContactPerson = "Anna Steel", Email = "anna@metalworks.com", Phone = "555-0302", Category = "Steel", Status = SupplierStatus.Active, TotalPurchased = 28000, CreatedAt = DateTime.Now.AddYears(-1) },
                new Supplier { Id = 3, Name = "TimberPro", ContactPerson = "Jake Wood", Email = "jake@timberpro.com", Phone = "555-0303", Category = "Wood", Status = SupplierStatus.Active, TotalPurchased = 18000, CreatedAt = DateTime.Now.AddMonths(-10) }
            );
        }
    }
}
