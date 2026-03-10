using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using BuilderManager.Data;
using BuilderManager.Models;
using Microsoft.EntityFrameworkCore;

namespace BuilderManager.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly AppDbContext _db;
        private BaseViewModel _currentView;
        private string _currentPageTitle = "Dashboard";
        private string _searchText = "";
        private int _lowStockCount;
        private int _overdueInvoicesCount;
        private int _activeProjectsCount;
        private decimal _monthlyRevenue;
        private bool _isMenuOpen = true;
        private ObservableCollection<AppNotification> _notifications = new();
        private int _unreadNotificationsCount;

        public BaseViewModel CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public string CurrentPageTitle
        {
            get => _currentPageTitle;
            set => SetProperty(ref _currentPageTitle, value);
        }

        public string SearchText
        {
            get => _searchText;
            set => SetProperty(ref _searchText, value);
        }

        public int LowStockCount { get => _lowStockCount; set => SetProperty(ref _lowStockCount, value); }
        public int OverdueInvoicesCount { get => _overdueInvoicesCount; set => SetProperty(ref _overdueInvoicesCount, value); }
        public int ActiveProjectsCount { get => _activeProjectsCount; set => SetProperty(ref _activeProjectsCount, value); }
        public decimal MonthlyRevenue { get => _monthlyRevenue; set => SetProperty(ref _monthlyRevenue, value); }
        public bool IsMenuOpen { get => _isMenuOpen; set => SetProperty(ref _isMenuOpen, value); }
        public ObservableCollection<AppNotification> Notifications { get => _notifications; set => SetProperty(ref _notifications, value); }
        public int UnreadNotificationsCount { get => _unreadNotificationsCount; set => SetProperty(ref _unreadNotificationsCount, value); }

        // Navigation Commands
        public ICommand NavDashboardCommand { get; }
        public ICommand NavClientsCommand { get; }
        public ICommand NavProjectsCommand { get; }
        public ICommand NavStockCommand { get; }
        public ICommand NavEmployeesCommand { get; }
        public ICommand NavInvoicesCommand { get; }
        public ICommand NavExpensesCommand { get; }
        public ICommand NavSuppliersCommand { get; }
        public ICommand NavReportsCommand { get; }
        public ICommand NavSettingsCommand { get; }
        public ICommand ToggleMenuCommand { get; }

        public MainViewModel()
        {
            _db = new AppDbContext();
            _db.Database.EnsureCreated();

            NavDashboardCommand = new RelayCommand(() => Navigate("Dashboard"));
            NavClientsCommand = new RelayCommand(() => Navigate("Clients"));
            NavProjectsCommand = new RelayCommand(() => Navigate("Projects"));
            NavStockCommand = new RelayCommand(() => Navigate("Stock"));
            NavEmployeesCommand = new RelayCommand(() => Navigate("Employees"));
            NavInvoicesCommand = new RelayCommand(() => Navigate("Invoices"));
            NavExpensesCommand = new RelayCommand(() => Navigate("Expenses"));
            NavSuppliersCommand = new RelayCommand(() => Navigate("Suppliers"));
            NavReportsCommand = new RelayCommand(() => Navigate("Reports"));
            NavSettingsCommand = new RelayCommand(() => Navigate("Settings"));
            ToggleMenuCommand = new RelayCommand(() => IsMenuOpen = !IsMenuOpen);

            Navigate("Dashboard");
            LoadAlerts();
        }

        private void Navigate(string page)
        {
            CurrentPageTitle = page;
            CurrentView = page switch
            {
                "Dashboard" => new DashboardViewModel(_db),
                "Clients" => new ClientsViewModel(_db),
                "Projects" => new ProjectsViewModel(_db),
                "Stock" => new StockViewModel(_db),
                "Employees" => new EmployeesViewModel(_db),
                "Invoices" => new InvoicesViewModel(_db),
                "Expenses" => new ExpensesViewModel(_db),
                "Suppliers" => new SuppliersViewModel(_db),
                "Reports" => new ReportsViewModel(_db),
                "Settings" => new SettingsViewModel(),
                _ => new DashboardViewModel(_db)
            };
        }

        private void LoadAlerts()
        {
            try
            {
                LowStockCount = _db.Materials.Count(m => m.Quantity <= m.MinimumStock);
                OverdueInvoicesCount = _db.Invoices.Count(i => i.Status == InvoiceStatus.Sent && i.DueDate < DateTime.Now);
                ActiveProjectsCount = _db.Projects.Count(p => p.Status == ProjectStatus.InProgress);
                var thisMonth = DateTime.Now.Month;
                var thisYear = DateTime.Now.Year;
                MonthlyRevenue = _db.Invoices.Where(i => i.Status == InvoiceStatus.Paid && i.InvoiceDate.Month == thisMonth && i.InvoiceDate.Year == thisYear).Sum(i => (decimal?)i.Total) ?? 0;

                Notifications.Clear();
                if (LowStockCount > 0)
                    Notifications.Add(new AppNotification { Title = "Low Stock Alert", Message = $"{LowStockCount} materials are below minimum stock level", Type = NotificationType.Warning, CreatedAt = DateTime.Now });
                if (OverdueInvoicesCount > 0)
                    Notifications.Add(new AppNotification { Title = "Overdue Invoices", Message = $"{OverdueInvoicesCount} invoices are overdue", Type = NotificationType.Alert, CreatedAt = DateTime.Now });

                UnreadNotificationsCount = Notifications.Count(n => !n.IsRead);
            }
            catch { }
        }
    }
}
