using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using BuilderManager.Data;
using BuilderManager.Models;

namespace BuilderManager.ViewModels
{
    public class StockViewModel : BaseViewModel
    {
        private readonly AppDbContext _db;
        private ObservableCollection<Material> _materials = new();
        private Material? _selectedMaterial;
        private string _searchText = "";
        private string _filterCategory = "All";
        private bool _showLowStockOnly;
        private bool _isEditing;
        private Material _editMaterial = new();
        private bool _isAddingTransaction;
        private StockTransaction _newTransaction = new();

        public ObservableCollection<Material> Materials { get => _materials; set => SetProperty(ref _materials, value); }
        public ObservableCollection<Material> FilteredMaterials => new(Materials.Where(m =>
            (string.IsNullOrEmpty(SearchText) || m.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || m.SKU.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) &&
            (FilterCategory == "All" || m.Category == FilterCategory) &&
            (!ShowLowStockOnly || m.IsLowStock)));

        public Material? SelectedMaterial { get => _selectedMaterial; set { SetProperty(ref _selectedMaterial, value); OnPropertyChanged(nameof(HasSelection)); LoadTransactions(); } }
        public string SearchText { get => _searchText; set { SetProperty(ref _searchText, value); OnPropertyChanged(nameof(FilteredMaterials)); } }
        public string FilterCategory { get => _filterCategory; set { SetProperty(ref _filterCategory, value); OnPropertyChanged(nameof(FilteredMaterials)); } }
        public bool ShowLowStockOnly { get => _showLowStockOnly; set { SetProperty(ref _showLowStockOnly, value); OnPropertyChanged(nameof(FilteredMaterials)); } }
        public bool IsEditing { get => _isEditing; set => SetProperty(ref _isEditing, value); }
        public Material EditMaterial { get => _editMaterial; set => SetProperty(ref _editMaterial, value); }
        public bool IsAddingTransaction { get => _isAddingTransaction; set => SetProperty(ref _isAddingTransaction, value); }
        public StockTransaction NewTransaction { get => _newTransaction; set => SetProperty(ref _newTransaction, value); }
        public bool HasSelection => SelectedMaterial != null;

        public ObservableCollection<StockTransaction> RecentTransactions { get; set; } = new();

        public decimal TotalStockValue => Materials.Sum(m => m.TotalValue);
        public int LowStockCount => Materials.Count(m => m.IsLowStock);
        public int TotalItems => Materials.Count;

        public string[] Categories => Materials.Select(m => m.Category).Distinct().Prepend("All").ToArray();
        public string[] Units { get; } = { "pcs", "bags", "tons", "kg", "meters", "liters", "sheets", "boxes" };
        public TransactionType[] TransactionTypes { get; } = (TransactionType[])Enum.GetValues(typeof(TransactionType));

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand AddTransactionCommand { get; }
        public ICommand SaveTransactionCommand { get; }
        public ICommand CancelTransactionCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand ExportCommand { get; }

        public StockViewModel(AppDbContext db)
        {
            _db = db;
            AddCommand = new RelayCommand(StartAdd);
            EditCommand = new RelayCommand(StartEdit, () => SelectedMaterial != null);
            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(() => IsEditing = false);
            DeleteCommand = new RelayCommand(Delete, () => SelectedMaterial != null);
            AddTransactionCommand = new RelayCommand(StartAddTransaction, () => SelectedMaterial != null);
            SaveTransactionCommand = new RelayCommand(SaveTransaction);
            CancelTransactionCommand = new RelayCommand(() => IsAddingTransaction = false);
            RefreshCommand = new RelayCommand(Load);
            ExportCommand = new RelayCommand(ExportToExcel);
            Load();
        }

        private void Load()
        {
            Materials = new ObservableCollection<Material>(_db.Materials.OrderBy(m => m.Name).ToList());
            OnPropertyChanged(nameof(FilteredMaterials));
            OnPropertyChanged(nameof(TotalStockValue));
            OnPropertyChanged(nameof(LowStockCount));
            OnPropertyChanged(nameof(TotalItems));
            OnPropertyChanged(nameof(Categories));
        }

        private void LoadTransactions()
        {
            if (SelectedMaterial == null) { RecentTransactions.Clear(); return; }
            var txns = _db.StockTransactions.Where(t => t.MaterialId == SelectedMaterial.Id).OrderByDescending(t => t.Date).Take(20).ToList();
            RecentTransactions = new ObservableCollection<StockTransaction>(txns);
            OnPropertyChanged(nameof(RecentTransactions));
        }

        private void StartAdd()
        {
            EditMaterial = new Material { LastUpdated = DateTime.Now };
            IsEditing = true;
        }

        private void StartEdit()
        {
            if (SelectedMaterial == null) return;
            EditMaterial = new Material
            {
                Id = SelectedMaterial.Id, Name = SelectedMaterial.Name, SKU = SelectedMaterial.SKU,
                Category = SelectedMaterial.Category, Supplier = SelectedMaterial.Supplier, Unit = SelectedMaterial.Unit,
                Quantity = SelectedMaterial.Quantity, MinimumStock = SelectedMaterial.MinimumStock,
                UnitCost = SelectedMaterial.UnitCost, SellingPrice = SelectedMaterial.SellingPrice,
                Location = SelectedMaterial.Location, Notes = SelectedMaterial.Notes
            };
            IsEditing = true;
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(EditMaterial.Name)) { MessageBox.Show("Material name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            EditMaterial.LastUpdated = DateTime.Now;
            if (EditMaterial.Id == 0)
            {
                _db.Materials.Add(EditMaterial);
            }
            else
            {
                var existing = _db.Materials.Find(EditMaterial.Id);
                if (existing != null)
                {
                    existing.Name = EditMaterial.Name; existing.SKU = EditMaterial.SKU; existing.Category = EditMaterial.Category;
                    existing.Supplier = EditMaterial.Supplier; existing.Unit = EditMaterial.Unit; existing.Quantity = EditMaterial.Quantity;
                    existing.MinimumStock = EditMaterial.MinimumStock; existing.UnitCost = EditMaterial.UnitCost;
                    existing.SellingPrice = EditMaterial.SellingPrice; existing.Location = EditMaterial.Location;
                    existing.Notes = EditMaterial.Notes; existing.LastUpdated = DateTime.Now;
                }
            }
            _db.SaveChanges();
            IsEditing = false;
            Load();
        }

        private void Delete()
        {
            if (SelectedMaterial == null) return;
            var result = MessageBox.Show($"Delete material '{SelectedMaterial.Name}'?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                _db.Materials.Remove(SelectedMaterial);
                _db.SaveChanges();
                Load();
            }
        }

        private void StartAddTransaction()
        {
            if (SelectedMaterial == null) return;
            NewTransaction = new StockTransaction { MaterialId = SelectedMaterial.Id, Date = DateTime.Now, UnitPrice = SelectedMaterial.UnitCost };
            IsAddingTransaction = true;
        }

        private void SaveTransaction()
        {
            if (NewTransaction.Quantity <= 0) { MessageBox.Show("Quantity must be greater than 0.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            _db.StockTransactions.Add(NewTransaction);
            var mat = _db.Materials.Find(NewTransaction.MaterialId);
            if (mat != null)
            {
                mat.Quantity += NewTransaction.Type == TransactionType.Purchase || NewTransaction.Type == TransactionType.Return
                    ? NewTransaction.Quantity : -NewTransaction.Quantity;
                mat.LastUpdated = DateTime.Now;
            }
            _db.SaveChanges();
            IsAddingTransaction = false;
            Load();
            LoadTransactions();
        }

        private void ExportToExcel()
        {
            try
            {
                using var workbook = new ClosedXML.Excel.XLWorkbook();
                var ws = workbook.Worksheets.Add("Stock");
                ws.Cell(1, 1).Value = "Name"; ws.Cell(1, 2).Value = "SKU"; ws.Cell(1, 3).Value = "Category";
                ws.Cell(1, 4).Value = "Quantity"; ws.Cell(1, 5).Value = "Unit"; ws.Cell(1, 6).Value = "Min Stock";
                ws.Cell(1, 7).Value = "Unit Cost"; ws.Cell(1, 8).Value = "Total Value"; ws.Cell(1, 9).Value = "Status";
                int row = 2;
                foreach (var m in Materials)
                {
                    ws.Cell(row, 1).Value = m.Name; ws.Cell(row, 2).Value = m.SKU; ws.Cell(row, 3).Value = m.Category;
                    ws.Cell(row, 4).Value = (double)m.Quantity; ws.Cell(row, 5).Value = m.Unit; ws.Cell(row, 6).Value = (double)m.MinimumStock;
                    ws.Cell(row, 7).Value = (double)m.UnitCost; ws.Cell(row, 8).Value = (double)m.TotalValue;
                    ws.Cell(row, 9).Value = m.IsLowStock ? "LOW STOCK" : "OK";
                    row++;
                }
                ws.Columns().AdjustToContents();
                var path = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"Stock_Export_{DateTime.Now:yyyyMMdd}.xlsx");
                workbook.SaveAs(path);
                MessageBox.Show($"Exported to: {path}", "Export Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex) { MessageBox.Show($"Export failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
    }
}
