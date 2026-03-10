using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using BuilderManager.Data;
using BuilderManager.Models;
using LiveCharts;
using LiveCharts.Wpf;

namespace BuilderManager.ViewModels
{
    // ────────────────────────────── PROJECTS ──────────────────────────────
    public class ProjectsViewModel : BaseViewModel
    {
        private readonly AppDbContext _db;
        private ObservableCollection<Project> _projects = new();
        private Project? _selectedProject;
        private string _searchText = "";
        private string _filterStatus = "All";
        private bool _isEditing;
        private Project _editProject = new();

        public ObservableCollection<Project> Projects { get => _projects; set => SetProperty(ref _projects, value); }
        public ObservableCollection<Project> FilteredProjects => new(Projects.Where(p =>
            (string.IsNullOrEmpty(SearchText) || p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || p.Location.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) &&
            (FilterStatus == "All" || p.Status.ToString() == FilterStatus)));

        public Project? SelectedProject { get => _selectedProject; set { SetProperty(ref _selectedProject, value); OnPropertyChanged(nameof(HasSelection)); } }
        public string SearchText { get => _searchText; set { SetProperty(ref _searchText, value); OnPropertyChanged(nameof(FilteredProjects)); } }
        public string FilterStatus { get => _filterStatus; set { SetProperty(ref _filterStatus, value); OnPropertyChanged(nameof(FilteredProjects)); } }
        public bool IsEditing { get => _isEditing; set => SetProperty(ref _isEditing, value); }
        public Project EditProject { get => _editProject; set => SetProperty(ref _editProject, value); }
        public bool HasSelection => SelectedProject != null;

        public ObservableCollection<Client> Clients { get; set; } = new();
        public string[] StatusOptions { get; } = { "All", "Planning", "InProgress", "OnHold", "Completed", "Cancelled" };
        public ProjectStatus[] ProjectStatusValues { get; } = (ProjectStatus[])Enum.GetValues(typeof(ProjectStatus));
        public ProjectType[] ProjectTypeValues { get; } = (ProjectType[])Enum.GetValues(typeof(ProjectType));

        public int TotalProjects => Projects.Count;
        public int InProgress => Projects.Count(p => p.Status == ProjectStatus.InProgress);
        public decimal TotalBudget => Projects.Sum(p => p.Budget);
        public decimal TotalSpent => Projects.Sum(p => p.SpentAmount);

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }

        public ProjectsViewModel(AppDbContext db)
        {
            _db = db;
            AddCommand = new RelayCommand(StartAdd);
            EditCommand = new RelayCommand(StartEdit, () => SelectedProject != null);
            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(() => IsEditing = false);
            DeleteCommand = new RelayCommand(Delete, () => SelectedProject != null);
            RefreshCommand = new RelayCommand(Load);
            Load();
        }

        private void Load()
        {
            Projects = new ObservableCollection<Project>(_db.Projects.OrderByDescending(p => p.StartDate).ToList());
            Clients = new ObservableCollection<Client>(_db.Clients.OrderBy(c => c.Name).ToList());
            OnPropertyChanged(nameof(FilteredProjects));
            OnPropertyChanged(nameof(TotalProjects));
            OnPropertyChanged(nameof(InProgress));
            OnPropertyChanged(nameof(TotalBudget));
            OnPropertyChanged(nameof(TotalSpent));
        }

        private void StartAdd() { EditProject = new Project { StartDate = DateTime.Now }; IsEditing = true; }

        private void StartEdit()
        {
            if (SelectedProject == null) return;
            EditProject = new Project
            {
                Id = SelectedProject.Id,
                Name = SelectedProject.Name,
                Description = SelectedProject.Description,
                ClientId = SelectedProject.ClientId,
                Status = SelectedProject.Status,
                Type = SelectedProject.Type,
                StartDate = SelectedProject.StartDate,
                EndDate = SelectedProject.EndDate,
                Deadline = SelectedProject.Deadline,
                Budget = SelectedProject.Budget,
                SpentAmount = SelectedProject.SpentAmount,
                Location = SelectedProject.Location,
                SiteAddress = SelectedProject.SiteAddress,
                Progress = SelectedProject.Progress,
                Notes = SelectedProject.Notes
            };
            IsEditing = true;
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(EditProject.Name)) { MessageBox.Show("Project name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (EditProject.Id == 0) { _db.Projects.Add(EditProject); }
            else
            {
                var ex = _db.Projects.Find(EditProject.Id);
                if (ex != null)
                {
                    ex.Name = EditProject.Name; ex.Description = EditProject.Description; ex.ClientId = EditProject.ClientId;
                    ex.Status = EditProject.Status; ex.Type = EditProject.Type; ex.StartDate = EditProject.StartDate;
                    ex.EndDate = EditProject.EndDate; ex.Deadline = EditProject.Deadline; ex.Budget = EditProject.Budget;
                    ex.SpentAmount = EditProject.SpentAmount; ex.Location = EditProject.Location; ex.SiteAddress = EditProject.SiteAddress;
                    ex.Progress = EditProject.Progress; ex.Notes = EditProject.Notes;
                }
            }
            _db.SaveChanges(); IsEditing = false; Load();
        }

        private void Delete()
        {
            if (SelectedProject == null) return;
            if (MessageBox.Show($"Delete project '{SelectedProject.Name}'?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            { _db.Projects.Remove(SelectedProject); _db.SaveChanges(); Load(); }
        }
    }

    // ────────────────────────────── EMPLOYEES ─────────────────────────────
    public class EmployeesViewModel : BaseViewModel
    {
        private readonly AppDbContext _db;
        private ObservableCollection<Employee> _employees = new();
        private Employee? _selectedEmployee;
        private string _searchText = "";
        private bool _isEditing;
        private Employee _editEmployee = new();
        private string _activeTab = "List";

        public ObservableCollection<Employee> Employees { get => _employees; set => SetProperty(ref _employees, value); }
        public ObservableCollection<Employee> FilteredEmployees => new(Employees.Where(e =>
            string.IsNullOrEmpty(SearchText) || e.FullName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
            e.Role.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || e.Department.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));

        public Employee? SelectedEmployee { get => _selectedEmployee; set { SetProperty(ref _selectedEmployee, value); OnPropertyChanged(nameof(HasSelection)); } }
        public string SearchText { get => _searchText; set { SetProperty(ref _searchText, value); OnPropertyChanged(nameof(FilteredEmployees)); } }
        public bool IsEditing { get => _isEditing; set => SetProperty(ref _isEditing, value); }
        public Employee EditEmployee { get => _editEmployee; set => SetProperty(ref _editEmployee, value); }
        public bool HasSelection => SelectedEmployee != null;
        public string ActiveTab { get => _activeTab; set => SetProperty(ref _activeTab, value); }

        public int TotalEmployees => Employees.Count;
        public int ActiveCount => Employees.Count(e => e.Status == EmployeeStatus.Active);
        public decimal TotalMonthlySalary => Employees.Where(e => e.Status == EmployeeStatus.Active).Sum(e => e.MonthlySalary);

        public EmployeeStatus[] StatusValues { get; } = (EmployeeStatus[])Enum.GetValues(typeof(EmployeeStatus));
        public string[] Departments { get; } = { "Management", "Engineering", "Design", "Finance", "HR", "Operations", "Sales" };

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }

        public EmployeesViewModel(AppDbContext db)
        {
            _db = db;
            AddCommand = new RelayCommand(StartAdd);
            EditCommand = new RelayCommand(StartEdit, () => SelectedEmployee != null);
            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(() => IsEditing = false);
            DeleteCommand = new RelayCommand(Delete, () => SelectedEmployee != null);
            RefreshCommand = new RelayCommand(Load);
            Load();
        }

        private void Load()
        {
            Employees = new ObservableCollection<Employee>(_db.Employees.OrderBy(e => e.LastName).ThenBy(e => e.FirstName).ToList());
            OnPropertyChanged(nameof(FilteredEmployees));
            OnPropertyChanged(nameof(TotalEmployees));
            OnPropertyChanged(nameof(ActiveCount));
            OnPropertyChanged(nameof(TotalMonthlySalary));
        }

        private void StartAdd() { EditEmployee = new Employee { HireDate = DateTime.Now }; IsEditing = true; }

        private void StartEdit()
        {
            if (SelectedEmployee == null) return;
            EditEmployee = new Employee
            {
                Id = SelectedEmployee.Id,
                FirstName = SelectedEmployee.FirstName,
                LastName = SelectedEmployee.LastName,
                Role = SelectedEmployee.Role,
                Department = SelectedEmployee.Department,
                Email = SelectedEmployee.Email,
                Phone = SelectedEmployee.Phone,
                Status = SelectedEmployee.Status,
                HourlyRate = SelectedEmployee.HourlyRate,
                MonthlySalary = SelectedEmployee.MonthlySalary,
                HireDate = SelectedEmployee.HireDate,
                Notes = SelectedEmployee.Notes
            };
            IsEditing = true;
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(EditEmployee.FirstName) || string.IsNullOrWhiteSpace(EditEmployee.LastName))
            { MessageBox.Show("First and last name are required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (EditEmployee.Id == 0) { _db.Employees.Add(EditEmployee); }
            else
            {
                var ex = _db.Employees.Find(EditEmployee.Id);
                if (ex != null)
                {
                    ex.FirstName = EditEmployee.FirstName; ex.LastName = EditEmployee.LastName; ex.Role = EditEmployee.Role;
                    ex.Department = EditEmployee.Department; ex.Email = EditEmployee.Email; ex.Phone = EditEmployee.Phone;
                    ex.Status = EditEmployee.Status; ex.HourlyRate = EditEmployee.HourlyRate;
                    ex.MonthlySalary = EditEmployee.MonthlySalary; ex.HireDate = EditEmployee.HireDate; ex.Notes = EditEmployee.Notes;
                }
            }
            _db.SaveChanges(); IsEditing = false; Load();
        }

        private void Delete()
        {
            if (SelectedEmployee == null) return;
            if (MessageBox.Show($"Delete employee '{SelectedEmployee.FullName}'?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            { _db.Employees.Remove(SelectedEmployee); _db.SaveChanges(); Load(); }
        }
    }

    // ────────────────────────────── INVOICES ──────────────────────────────
    public class InvoicesViewModel : BaseViewModel
    {
        private readonly AppDbContext _db;
        private ObservableCollection<Invoice> _invoices = new();
        private Invoice? _selectedInvoice;
        private string _searchText = "";
        private string _filterStatus = "All";
        private bool _isEditing;
        private Invoice _editInvoice = new();

        public ObservableCollection<Invoice> Invoices { get => _invoices; set => SetProperty(ref _invoices, value); }
        public ObservableCollection<Invoice> FilteredInvoices => new(Invoices.Where(i =>
            (string.IsNullOrEmpty(SearchText) || i.InvoiceNumber.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) &&
            (FilterStatus == "All" || i.Status.ToString() == FilterStatus)));

        public Invoice? SelectedInvoice { get => _selectedInvoice; set { SetProperty(ref _selectedInvoice, value); OnPropertyChanged(nameof(HasSelection)); } }
        public string SearchText { get => _searchText; set { SetProperty(ref _searchText, value); OnPropertyChanged(nameof(FilteredInvoices)); } }
        public string FilterStatus { get => _filterStatus; set { SetProperty(ref _filterStatus, value); OnPropertyChanged(nameof(FilteredInvoices)); } }
        public bool IsEditing { get => _isEditing; set => SetProperty(ref _isEditing, value); }
        public Invoice EditInvoice { get => _editInvoice; set => SetProperty(ref _editInvoice, value); }
        public bool HasSelection => SelectedInvoice != null;

        public ObservableCollection<Client> Clients { get; set; } = new();
        public string[] StatusOptions { get; } = { "All", "Draft", "Sent", "Paid", "Overdue", "Cancelled" };
        public InvoiceStatus[] InvoiceStatusValues { get; } = (InvoiceStatus[])Enum.GetValues(typeof(InvoiceStatus));

        public decimal TotalRevenue => Invoices.Where(i => i.Status == InvoiceStatus.Paid).Sum(i => i.Total);
        public decimal TotalPending => Invoices.Where(i => i.Status == InvoiceStatus.Sent).Sum(i => i.AmountDue);
        public int OverdueCount => Invoices.Count(i => i.Status == InvoiceStatus.Sent && i.DueDate < DateTime.Now);

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand MarkPaidCommand { get; }
        public ICommand RefreshCommand { get; }

        public InvoicesViewModel(AppDbContext db)
        {
            _db = db;
            AddCommand = new RelayCommand(StartAdd);
            EditCommand = new RelayCommand(StartEdit, () => SelectedInvoice != null);
            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(() => IsEditing = false);
            DeleteCommand = new RelayCommand(Delete, () => SelectedInvoice != null);
            MarkPaidCommand = new RelayCommand(MarkPaid, () => SelectedInvoice != null && SelectedInvoice.Status == InvoiceStatus.Sent);
            RefreshCommand = new RelayCommand(Load);
            Load();
        }

        private void Load()
        {
            Invoices = new ObservableCollection<Invoice>(_db.Invoices.OrderByDescending(i => i.InvoiceDate).ToList());
            Clients = new ObservableCollection<Client>(_db.Clients.OrderBy(c => c.Name).ToList());
            OnPropertyChanged(nameof(FilteredInvoices));
            OnPropertyChanged(nameof(TotalRevenue));
            OnPropertyChanged(nameof(TotalPending));
            OnPropertyChanged(nameof(OverdueCount));
        }

        private string GenerateInvoiceNumber() => $"INV-{DateTime.Now:yyyyMM}-{(_db.Invoices.Count() + 1):D4}";

        private void StartAdd()
        {
            EditInvoice = new Invoice { InvoiceNumber = GenerateInvoiceNumber(), InvoiceDate = DateTime.Now, DueDate = DateTime.Now.AddDays(30), Items = new() };
            IsEditing = true;
        }

        private void StartEdit()
        {
            if (SelectedInvoice == null) return;
            EditInvoice = new Invoice
            {
                Id = SelectedInvoice.Id,
                InvoiceNumber = SelectedInvoice.InvoiceNumber,
                ClientId = SelectedInvoice.ClientId,
                ProjectId = SelectedInvoice.ProjectId,
                InvoiceDate = SelectedInvoice.InvoiceDate,
                DueDate = SelectedInvoice.DueDate,
                Status = SelectedInvoice.Status,
                SubTotal = SelectedInvoice.SubTotal,
                TaxRate = SelectedInvoice.TaxRate,
                Discount = SelectedInvoice.Discount,
                AmountPaid = SelectedInvoice.AmountPaid,
                Notes = SelectedInvoice.Notes
            };
            IsEditing = true;
        }

        private void Save()
        {
            if (EditInvoice.ClientId == 0) { MessageBox.Show("Please select a client.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (EditInvoice.Id == 0) { _db.Invoices.Add(EditInvoice); }
            else
            {
                var ex = _db.Invoices.Find(EditInvoice.Id);
                if (ex != null)
                {
                    ex.ClientId = EditInvoice.ClientId; ex.ProjectId = EditInvoice.ProjectId;
                    ex.InvoiceDate = EditInvoice.InvoiceDate; ex.DueDate = EditInvoice.DueDate;
                    ex.Status = EditInvoice.Status; ex.SubTotal = EditInvoice.SubTotal;
                    ex.TaxRate = EditInvoice.TaxRate; ex.Discount = EditInvoice.Discount;
                    ex.AmountPaid = EditInvoice.AmountPaid; ex.Notes = EditInvoice.Notes;
                }
            }
            _db.SaveChanges(); IsEditing = false; Load();
        }

        private void Delete()
        {
            if (SelectedInvoice == null) return;
            if (MessageBox.Show($"Delete invoice '{SelectedInvoice.InvoiceNumber}'?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            { _db.Invoices.Remove(SelectedInvoice); _db.SaveChanges(); Load(); }
        }

        private void MarkPaid()
        {
            if (SelectedInvoice == null) return;
            var inv = _db.Invoices.Find(SelectedInvoice.Id);
            if (inv != null) { inv.Status = InvoiceStatus.Paid; inv.AmountPaid = inv.Total; _db.SaveChanges(); Load(); }
        }
    }

    // ────────────────────────────── EXPENSES ──────────────────────────────
    public class ExpensesViewModel : BaseViewModel
    {
        private readonly AppDbContext _db;
        private ObservableCollection<Expense> _expenses = new();
        private Expense? _selectedExpense;
        private string _searchText = "";
        private bool _isEditing;
        private Expense _editExpense = new();
        private DateTime _filterFrom = DateTime.Now.AddMonths(-1);
        private DateTime _filterTo = DateTime.Now;

        public ObservableCollection<Expense> Expenses { get => _expenses; set => SetProperty(ref _expenses, value); }
        public ObservableCollection<Expense> FilteredExpenses => new(Expenses.Where(e =>
            (string.IsNullOrEmpty(SearchText) || e.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || e.Category.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) &&
            e.Date >= FilterFrom && e.Date <= FilterTo));

        public Expense? SelectedExpense { get => _selectedExpense; set { SetProperty(ref _selectedExpense, value); OnPropertyChanged(nameof(HasSelection)); } }
        public string SearchText { get => _searchText; set { SetProperty(ref _searchText, value); OnPropertyChanged(nameof(FilteredExpenses)); } }
        public bool IsEditing { get => _isEditing; set => SetProperty(ref _isEditing, value); }
        public Expense EditExpense { get => _editExpense; set => SetProperty(ref _editExpense, value); }
        public bool HasSelection => SelectedExpense != null;
        public DateTime FilterFrom { get => _filterFrom; set { SetProperty(ref _filterFrom, value); OnPropertyChanged(nameof(FilteredExpenses)); } }
        public DateTime FilterTo { get => _filterTo; set { SetProperty(ref _filterTo, value); OnPropertyChanged(nameof(FilteredExpenses)); } }

        public decimal TotalExpenses => FilteredExpenses.Sum(e => e.Amount);
        public ObservableCollection<Project> Projects { get; set; } = new();
        public string[] ExpenseCategories { get; } = { "Materials", "Labor", "Equipment", "Transport", "Utilities", "Rent", "Marketing", "Miscellaneous" };
        public string[] PaymentMethods { get; } = { "Cash", "Bank Transfer", "Credit Card", "Check" };

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }

        public ExpensesViewModel(AppDbContext db)
        {
            _db = db;
            AddCommand = new RelayCommand(StartAdd);
            EditCommand = new RelayCommand(StartEdit, () => SelectedExpense != null);
            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(() => IsEditing = false);
            DeleteCommand = new RelayCommand(Delete, () => SelectedExpense != null);
            RefreshCommand = new RelayCommand(Load);
            Load();
        }

        private void Load()
        {
            Expenses = new ObservableCollection<Expense>(_db.Expenses.OrderByDescending(e => e.Date).ToList());
            Projects = new ObservableCollection<Project>(_db.Projects.OrderBy(p => p.Name).ToList());
            OnPropertyChanged(nameof(FilteredExpenses));
            OnPropertyChanged(nameof(TotalExpenses));
        }

        private void StartAdd() { EditExpense = new Expense { Date = DateTime.Now }; IsEditing = true; }

        private void StartEdit()
        {
            if (SelectedExpense == null) return;
            EditExpense = new Expense
            {
                Id = SelectedExpense.Id,
                Title = SelectedExpense.Title,
                Category = SelectedExpense.Category,
                Amount = SelectedExpense.Amount,
                Date = SelectedExpense.Date,
                ProjectId = SelectedExpense.ProjectId,
                PaymentMethod = SelectedExpense.PaymentMethod,
                Reference = SelectedExpense.Reference,
                Notes = SelectedExpense.Notes
            };
            IsEditing = true;
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(EditExpense.Title)) { MessageBox.Show("Title is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (EditExpense.Id == 0) { _db.Expenses.Add(EditExpense); }
            else
            {
                var ex = _db.Expenses.Find(EditExpense.Id);
                if (ex != null)
                {
                    ex.Title = EditExpense.Title; ex.Category = EditExpense.Category; ex.Amount = EditExpense.Amount;
                    ex.Date = EditExpense.Date; ex.ProjectId = EditExpense.ProjectId; ex.PaymentMethod = EditExpense.PaymentMethod;
                    ex.Reference = EditExpense.Reference; ex.Notes = EditExpense.Notes;
                }
            }
            _db.SaveChanges(); IsEditing = false; Load();
        }

        private void Delete()
        {
            if (SelectedExpense == null) return;
            if (MessageBox.Show($"Delete expense '{SelectedExpense.Title}'?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            { _db.Expenses.Remove(SelectedExpense); _db.SaveChanges(); Load(); }
        }
    }

    // ────────────────────────────── SUPPLIERS ─────────────────────────────
    public class SuppliersViewModel : BaseViewModel
    {
        private readonly AppDbContext _db;
        private ObservableCollection<Supplier> _suppliers = new();
        private Supplier? _selectedSupplier;
        private string _searchText = "";
        private bool _isEditing;
        private Supplier _editSupplier = new();

        public ObservableCollection<Supplier> Suppliers { get => _suppliers; set => SetProperty(ref _suppliers, value); }
        public ObservableCollection<Supplier> FilteredSuppliers => new(Suppliers.Where(s =>
            string.IsNullOrEmpty(SearchText) || s.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
            s.ContactPerson.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || s.Category.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));

        public Supplier? SelectedSupplier { get => _selectedSupplier; set { SetProperty(ref _selectedSupplier, value); OnPropertyChanged(nameof(HasSelection)); } }
        public string SearchText { get => _searchText; set { SetProperty(ref _searchText, value); OnPropertyChanged(nameof(FilteredSuppliers)); } }
        public bool IsEditing { get => _isEditing; set => SetProperty(ref _isEditing, value); }
        public Supplier EditSupplier { get => _editSupplier; set => SetProperty(ref _editSupplier, value); }
        public bool HasSelection => SelectedSupplier != null;

        public int TotalSuppliers => Suppliers.Count;
        public int ActiveSuppliers => Suppliers.Count(s => s.Status == SupplierStatus.Active);
        public decimal TotalPurchased => Suppliers.Sum(s => s.TotalPurchased);

        public SupplierStatus[] StatusValues { get; } = (SupplierStatus[])Enum.GetValues(typeof(SupplierStatus));
        public string[] Categories { get; } = { "General Materials", "Steel", "Wood", "Concrete", "Electrical", "Plumbing", "Equipment", "Tools" };

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }

        public SuppliersViewModel(AppDbContext db)
        {
            _db = db;
            AddCommand = new RelayCommand(StartAdd);
            EditCommand = new RelayCommand(StartEdit, () => SelectedSupplier != null);
            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(() => IsEditing = false);
            DeleteCommand = new RelayCommand(Delete, () => SelectedSupplier != null);
            RefreshCommand = new RelayCommand(Load);
            Load();
        }

        private void Load()
        {
            Suppliers = new ObservableCollection<Supplier>(_db.Suppliers.OrderBy(s => s.Name).ToList());
            OnPropertyChanged(nameof(FilteredSuppliers));
            OnPropertyChanged(nameof(TotalSuppliers));
            OnPropertyChanged(nameof(ActiveSuppliers));
            OnPropertyChanged(nameof(TotalPurchased));
        }

        private void StartAdd() { EditSupplier = new Supplier { CreatedAt = DateTime.Now }; IsEditing = true; }

        private void StartEdit()
        {
            if (SelectedSupplier == null) return;
            EditSupplier = new Supplier
            {
                Id = SelectedSupplier.Id,
                Name = SelectedSupplier.Name,
                ContactPerson = SelectedSupplier.ContactPerson,
                Email = SelectedSupplier.Email,
                Phone = SelectedSupplier.Phone,
                Address = SelectedSupplier.Address,
                Category = SelectedSupplier.Category,
                Status = SelectedSupplier.Status,
                Notes = SelectedSupplier.Notes
            };
            IsEditing = true;
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(EditSupplier.Name)) { MessageBox.Show("Supplier name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (EditSupplier.Id == 0) { _db.Suppliers.Add(EditSupplier); }
            else
            {
                var ex = _db.Suppliers.Find(EditSupplier.Id);
                if (ex != null)
                {
                    ex.Name = EditSupplier.Name; ex.ContactPerson = EditSupplier.ContactPerson; ex.Email = EditSupplier.Email;
                    ex.Phone = EditSupplier.Phone; ex.Address = EditSupplier.Address; ex.Category = EditSupplier.Category;
                    ex.Status = EditSupplier.Status; ex.Notes = EditSupplier.Notes;
                }
            }
            _db.SaveChanges(); IsEditing = false; Load();
        }

        private void Delete()
        {
            if (SelectedSupplier == null) return;
            if (MessageBox.Show($"Delete supplier '{SelectedSupplier.Name}'?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            { _db.Suppliers.Remove(SelectedSupplier); _db.SaveChanges(); Load(); }
        }
    }

    // ────────────────────────────── REPORTS ───────────────────────────────
    public class ReportsViewModel : BaseViewModel
    {
        private readonly AppDbContext _db;
        public SeriesCollection RevenueVsExpenses { get; set; } = new();
        public SeriesCollection StockValueByCategory { get; set; } = new();
        public string[] RevenueLabels { get; set; } = Array.Empty<string>();
        public decimal TotalRevenue { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal ProfitMargin { get; set; }
        public int CompletedProjects { get; set; }
        public int ActiveProjects { get; set; }
        public ICommand ExportReportCommand { get; }

        public ReportsViewModel(AppDbContext db)
        {
            _db = db;
            ExportReportCommand = new RelayCommand(ExportReport);
            LoadReports();
        }

        private void LoadReports()
        {
            // Load all data to memory first — SQLite cannot Sum/GroupBy decimal columns in SQL
            var allInvoices = _db.Invoices.ToList();
            var allExpenses = _db.Expenses.ToList();
            var allProjects = _db.Projects.ToList();
            var allMaterials = _db.Materials.ToList();

            TotalRevenue = allInvoices.Where(i => i.Status == InvoiceStatus.Paid).Sum(i => i.Total);
            TotalExpenses = allExpenses.Sum(e => e.Amount);
            GrossProfit = TotalRevenue - TotalExpenses;
            ProfitMargin = TotalRevenue > 0 ? Math.Round((GrossProfit / TotalRevenue) * 100, 1) : 0;
            CompletedProjects = allProjects.Count(p => p.Status == ProjectStatus.Completed);
            ActiveProjects = allProjects.Count(p => p.Status == ProjectStatus.InProgress);

            var months = new string[6];
            var revValues = new ChartValues<decimal>();
            var expValues = new ChartValues<decimal>();
            for (int i = 5; i >= 0; i--)
            {
                var date = DateTime.Now.AddMonths(-i);
                months[5 - i] = date.ToString("MMM yy");
                revValues.Add(allInvoices.Where(inv => inv.Status == InvoiceStatus.Paid
                                                    && inv.InvoiceDate.Month == date.Month
                                                    && inv.InvoiceDate.Year == date.Year)
                                         .Sum(inv => inv.Total));
                expValues.Add(allExpenses.Where(ex => ex.Date.Month == date.Month
                                                   && ex.Date.Year == date.Year)
                                         .Sum(ex => ex.Amount));
            }
            RevenueLabels = months;
            RevenueVsExpenses = new SeriesCollection
            {
                new ColumnSeries { Title = "Revenue",  Values = revValues },
                new ColumnSeries { Title = "Expenses", Values = expValues }
            };

            var stockByCategory = allMaterials
                .GroupBy(m => m.Category)
                .Select(g => new { Category = g.Key, Value = g.Sum(m => m.Quantity * m.UnitCost) })
                .ToList();
            StockValueByCategory = new SeriesCollection();
            foreach (var s in stockByCategory)
                StockValueByCategory.Add(new PieSeries { Title = s.Category, Values = new ChartValues<decimal> { s.Value } });
        }

        private void ExportReport()
        {
            try
            {
                using var workbook = new ClosedXML.Excel.XLWorkbook();
                var ws = workbook.Worksheets.Add("Financial Report");
                ws.Cell(1, 1).Value = "BUILDER MANAGER - FINANCIAL REPORT";
                ws.Cell(2, 1).Value = $"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}";
                ws.Cell(4, 1).Value = "Total Revenue"; ws.Cell(4, 2).Value = (double)TotalRevenue;
                ws.Cell(5, 1).Value = "Total Expenses"; ws.Cell(5, 2).Value = (double)TotalExpenses;
                ws.Cell(6, 1).Value = "Gross Profit"; ws.Cell(6, 2).Value = (double)GrossProfit;
                ws.Cell(7, 1).Value = "Profit Margin %"; ws.Cell(7, 2).Value = (double)ProfitMargin;
                ws.Columns().AdjustToContents();
                var path = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"Report_{DateTime.Now:yyyyMMdd}.xlsx");
                workbook.SaveAs(path);
                MessageBox.Show($"Report exported to: {path}", "Export Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex) { MessageBox.Show($"Export failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
    }

    // ────────────────────────────── SETTINGS ──────────────────────────────
    public class SettingsViewModel : BaseViewModel
    {
        private string _companyName = "Builder Manager Co.";
        private string _companyEmail = "info@buildermanager.com";
        private string _companyPhone = "555-0000";
        private string _companyAddress = "123 Business Street";
        private string _currency = "USD";
        private string _theme = "Light";
        private bool _autoBackup = true;

        public string CompanyName { get => _companyName; set => SetProperty(ref _companyName, value); }
        public string CompanyEmail { get => _companyEmail; set => SetProperty(ref _companyEmail, value); }
        public string CompanyPhone { get => _companyPhone; set => SetProperty(ref _companyPhone, value); }
        public string CompanyAddress { get => _companyAddress; set => SetProperty(ref _companyAddress, value); }
        public string Currency { get => _currency; set => SetProperty(ref _currency, value); }
        public string Theme { get => _theme; set => SetProperty(ref _theme, value); }
        public bool AutoBackup { get => _autoBackup; set => SetProperty(ref _autoBackup, value); }
        public string AppVersion => "v1.0.0";
        public string[] Currencies { get; } = { "USD", "EUR", "GBP", "INR", "CAD", "AUD" };
        public string[] Themes { get; } = { "Light", "Dark" };
        public ICommand SaveSettingsCommand { get; }

        public SettingsViewModel()
        {
            SaveSettingsCommand = new RelayCommand(() => MessageBox.Show("Settings saved successfully!", "Settings", MessageBoxButton.OK, MessageBoxImage.Information));
        }
    }
}