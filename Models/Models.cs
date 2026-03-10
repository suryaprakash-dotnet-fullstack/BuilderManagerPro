using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BuilderManager.Models
{
    // ─── CLIENT ───────────────────────────────────────────────
    public class Client
    {
        public int Id { get; set; }
        [Required] public string Name { get; set; } = "";
        public string Company { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
        public string City { get; set; } = "";
        public ClientStatus Status { get; set; } = ClientStatus.Active;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public decimal TotalRevenue { get; set; }
        public string Notes { get; set; } = "";
        public List<Project> Projects { get; set; } = new();
        public List<Invoice> Invoices { get; set; } = new();
    }

    public enum ClientStatus { Active, Inactive, Prospect, VIP }

    // ─── PROJECT ──────────────────────────────────────────────
    public class Project
    {
        public int Id { get; set; }
        [Required] public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int ClientId { get; set; }
        public Client? Client { get; set; }
        public ProjectStatus Status { get; set; } = ProjectStatus.Planning;
        public ProjectType Type { get; set; } = ProjectType.Residential;
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime? EndDate { get; set; }
        public DateTime? Deadline { get; set; }
        public decimal Budget { get; set; }
        public decimal SpentAmount { get; set; }
        public string Location { get; set; } = "";
        public string SiteAddress { get; set; } = "";
        public int Progress { get; set; } // 0-100%
        public string Notes { get; set; } = "";
        public List<Task> Tasks { get; set; } = new();
        public List<MaterialUsage> MaterialUsages { get; set; } = new();
        public List<ProjectEmployee> ProjectEmployees { get; set; } = new();
        public decimal RemainingBudget => Budget - SpentAmount;
    }

    public enum ProjectStatus { Planning, InProgress, OnHold, Completed, Cancelled }
    public enum ProjectType { Residential, Commercial, Industrial, Renovation, Infrastructure }

    // ─── STOCK / MATERIAL ─────────────────────────────────────
    public class Material
    {
        public int Id { get; set; }
        [Required] public string Name { get; set; } = "";
        public string SKU { get; set; } = "";
        public string Category { get; set; } = "";
        public string Supplier { get; set; } = "";
        public string Unit { get; set; } = "pcs";
        public decimal Quantity { get; set; }
        public decimal MinimumStock { get; set; }
        public decimal UnitCost { get; set; }
        public decimal SellingPrice { get; set; }
        public string Location { get; set; } = "";
        public DateTime LastUpdated { get; set; } = DateTime.Now;
        public string Notes { get; set; } = "";
        public bool IsLowStock => Quantity <= MinimumStock;
        public decimal TotalValue => Quantity * UnitCost;
        public List<MaterialUsage> Usages { get; set; } = new();
        public List<StockTransaction> Transactions { get; set; } = new();
    }

    public class StockTransaction
    {
        public int Id { get; set; }
        public int MaterialId { get; set; }
        public Material? Material { get; set; }
        public TransactionType Type { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string Supplier { get; set; } = "";
        public string Reference { get; set; } = "";
        public DateTime Date { get; set; } = DateTime.Now;
        public string Notes { get; set; } = "";
        public decimal Total => Quantity * UnitPrice;
    }

    public enum TransactionType { Purchase, Usage, Return, Adjustment, Transfer }

    public class MaterialUsage
    {
        public int Id { get; set; }
        public int MaterialId { get; set; }
        public Material? Material { get; set; }
        public int ProjectId { get; set; }
        public Project? Project { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public DateTime UsageDate { get; set; } = DateTime.Now;
        public string Notes { get; set; } = "";
        public decimal Total => Quantity * UnitCost;
    }

    // ─── EMPLOYEE ─────────────────────────────────────────────
    public class Employee
    {
        public int Id { get; set; }
        [Required] public string FirstName { get; set; } = "";
        [Required] public string LastName { get; set; } = "";
        public string FullName => $"{FirstName} {LastName}";
        public string Role { get; set; } = "";
        public string Department { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;
        public decimal HourlyRate { get; set; }
        public decimal MonthlySalary { get; set; }
        public DateTime HireDate { get; set; } = DateTime.Now;
        public string Notes { get; set; } = "";
        public List<ProjectEmployee> ProjectEmployees { get; set; } = new();
        public List<Attendance> Attendances { get; set; } = new();
        public List<Payroll> Payrolls { get; set; } = new();
    }

    public enum EmployeeStatus { Active, OnLeave, Terminated, Probation }

    public class ProjectEmployee
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public Project? Project { get; set; }
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public string Role { get; set; } = "";
        public DateTime AssignedDate { get; set; } = DateTime.Now;
    }

    public class Attendance
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;
        public TimeSpan? CheckIn { get; set; }
        public TimeSpan? CheckOut { get; set; }
        public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;
        public decimal OvertimeHours { get; set; }
        public string Notes { get; set; } = "";
        public double HoursWorked => CheckOut.HasValue && CheckIn.HasValue
            ? (CheckOut.Value - CheckIn.Value).TotalHours : 0;
    }

    public enum AttendanceStatus { Present, Absent, HalfDay, Leave, Holiday }

    public class Payroll
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal Overtime { get; set; }
        public decimal Bonus { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetSalary => BasicSalary + Overtime + Bonus - Deductions;
        public PayrollStatus Status { get; set; } = PayrollStatus.Pending;
        public DateTime? PaidDate { get; set; }
        public string Notes { get; set; } = "";
    }

    public enum PayrollStatus { Pending, Approved, Paid }

    // ─── INVOICE / REVENUE ────────────────────────────────────
    public class Invoice
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = "";
        public int ClientId { get; set; }
        public Client? Client { get; set; }
        public int? ProjectId { get; set; }
        public Project? Project { get; set; }
        public DateTime InvoiceDate { get; set; } = DateTime.Now;
        public DateTime? DueDate { get; set; }
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Draft;
        public decimal SubTotal { get; set; }
        public decimal TaxRate { get; set; } = 0;
        public decimal TaxAmount => SubTotal * TaxRate / 100;
        public decimal Discount { get; set; }
        public decimal Total => SubTotal + TaxAmount - Discount;
        public decimal AmountPaid { get; set; }
        public decimal AmountDue => Total - AmountPaid;
        public string Notes { get; set; } = "";
        public List<InvoiceItem> Items { get; set; } = new();
    }

    public enum InvoiceStatus { Draft, Sent, Paid, Overdue, Cancelled }

    public class InvoiceItem
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }
        public string Description { get; set; } = "";
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total => Quantity * UnitPrice;
    }

    // ─── EXPENSE ──────────────────────────────────────────────
    public class Expense
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public int? ProjectId { get; set; }
        public Project? Project { get; set; }
        public string PaymentMethod { get; set; } = "";
        public string Reference { get; set; } = "";
        public string Notes { get; set; } = "";
    }

    // ─── TASK ─────────────────────────────────────────────────
    public class Task
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public int ProjectId { get; set; }
        public Project? Project { get; set; }
        public int? AssignedToId { get; set; }
        public Employee? AssignedTo { get; set; }
        public TaskStatus Status { get; set; } = TaskStatus.Todo;
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedAt { get; set; }
        public string Notes { get; set; } = "";
    }

    public enum TaskStatus { Todo, InProgress, Review, Completed, Cancelled }
    public enum TaskPriority { Low, Medium, High, Critical }

    // ─── SUPPLIER ─────────────────────────────────────────────
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string ContactPerson { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
        public string Category { get; set; } = "";
        public SupplierStatus Status { get; set; } = SupplierStatus.Active;
        public decimal TotalPurchased { get; set; }
        public string Notes { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public enum SupplierStatus { Active, Inactive, Blacklisted }

    // ─── NOTIFICATION ─────────────────────────────────────────
    public class AppNotification
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Message { get; set; } = "";
        public NotificationType Type { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public enum NotificationType { Info, Warning, Alert, Success }
}
