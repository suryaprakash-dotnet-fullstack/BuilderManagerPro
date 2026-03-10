using System;
using System.Collections.ObjectModel;
using System.Linq;
using BuilderManager.Data;
using BuilderManager.Models;
using LiveCharts;
using LiveCharts.Wpf;

namespace BuilderManager.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private readonly AppDbContext _db;

        public int TotalClients { get; set; }
        public int ActiveProjects { get; set; }
        public int TotalEmployees { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetProfit { get; set; }
        public int LowStockItems { get; set; }
        public int PendingInvoices { get; set; }
        public int TasksDueToday { get; set; }

        public ObservableCollection<Project> RecentProjects { get; set; } = new();
        public ObservableCollection<Material> LowStockMaterials { get; set; } = new();
        public ObservableCollection<Invoice> RecentInvoices { get; set; } = new();
        public ObservableCollection<AppNotification> Alerts { get; set; } = new();

        // Charts
        public SeriesCollection RevenueChartSeries { get; set; } = new();
        public SeriesCollection ProjectStatusSeries { get; set; } = new();
        public string[] MonthLabels { get; set; } = Array.Empty<string>();

        public DashboardViewModel(AppDbContext db)
        {
            _db = db;
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            try
            {
                TotalClients = _db.Clients.Count();
                ActiveProjects = _db.Projects.Count(p => p.Status == ProjectStatus.InProgress);
                TotalEmployees = _db.Employees.Count(e => e.Status == EmployeeStatus.Active);

                var thisMonth = DateTime.Now.Month;
                var thisYear = DateTime.Now.Year;
                TotalRevenue = _db.Invoices.Where(i => i.Status == InvoiceStatus.Paid).Sum(i => (decimal?)i.Total) ?? 0;
                MonthlyRevenue = _db.Invoices.Where(i => i.Status == InvoiceStatus.Paid && i.InvoiceDate.Month == thisMonth && i.InvoiceDate.Year == thisYear).Sum(i => (decimal?)i.Total) ?? 0;
                TotalExpenses = _db.Expenses.Where(e => e.Date.Month == thisMonth && e.Date.Year == thisYear).Sum(e => (decimal?)e.Amount) ?? 0;
                NetProfit = MonthlyRevenue - TotalExpenses;
                LowStockItems = _db.Materials.Count(m => m.Quantity <= m.MinimumStock);
                PendingInvoices = _db.Invoices.Count(i => i.Status == InvoiceStatus.Sent);
                TasksDueToday = _db.Tasks.Count(t => t.DueDate.HasValue && t.DueDate.Value.Date == DateTime.Today && t.Status != Models.TaskStatus.Completed);

                var projects = _db.Projects.OrderByDescending(p => p.StartDate).Take(5).ToList();
                RecentProjects = new ObservableCollection<Project>(projects);

                var lowStock = _db.Materials.Where(m => m.Quantity <= m.MinimumStock).Take(5).ToList();
                LowStockMaterials = new ObservableCollection<Material>(lowStock);

                var invoices = _db.Invoices.OrderByDescending(i => i.InvoiceDate).Take(5).ToList();
                RecentInvoices = new ObservableCollection<Invoice>(invoices);

                LoadCharts();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Dashboard error: {ex.Message}");
            }
        }

        private void LoadCharts()
        {
            // Revenue chart - last 6 months
            var months = new string[6];
            var values = new ChartValues<decimal>();
            for (int i = 5; i >= 0; i--)
            {
                var date = DateTime.Now.AddMonths(-i);
                months[5 - i] = date.ToString("MMM");
                var rev = _db.Invoices
                    .Where(inv => inv.Status == InvoiceStatus.Paid && inv.InvoiceDate.Month == date.Month && inv.InvoiceDate.Year == date.Year)
                    .Sum(inv => (decimal?)inv.Total) ?? 0;
                values.Add(rev);
            }
            MonthLabels = months;
            RevenueChartSeries = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Revenue",
                    Values = values,
                    PointGeometrySize = 8,
                    StrokeThickness = 2
                }
            };

            // Project status pie
            var planning = _db.Projects.Count(p => p.Status == ProjectStatus.Planning);
            var inProgress = _db.Projects.Count(p => p.Status == ProjectStatus.InProgress);
            var completed = _db.Projects.Count(p => p.Status == ProjectStatus.Completed);
            var onHold = _db.Projects.Count(p => p.Status == ProjectStatus.OnHold);

            ProjectStatusSeries = new SeriesCollection
            {
                new PieSeries { Title = "Planning", Values = new ChartValues<int> { planning } },
                new PieSeries { Title = "In Progress", Values = new ChartValues<int> { inProgress } },
                new PieSeries { Title = "Completed", Values = new ChartValues<int> { completed } },
                new PieSeries { Title = "On Hold", Values = new ChartValues<int> { onHold } }
            };
        }
    }
}
