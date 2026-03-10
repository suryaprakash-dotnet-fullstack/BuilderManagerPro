using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using BuilderManager.Data;
using BuilderManager.Models;

namespace BuilderManager.ViewModels
{
    public class ClientsViewModel : BaseViewModel
    {
        private readonly AppDbContext _db;
        private ObservableCollection<Client> _clients = new();
        private Client? _selectedClient;
        private string _searchText = "";
        private string _filterStatus = "All";
        private bool _isEditing;
        private Client _editClient = new();

        public ObservableCollection<Client> Clients { get => _clients; set => SetProperty(ref _clients, value); }
        public ObservableCollection<Client> FilteredClients => new(Clients.Where(c =>
            (string.IsNullOrEmpty(SearchText) || c.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || c.Company.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || c.Email.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) &&
            (FilterStatus == "All" || c.Status.ToString() == FilterStatus)));

        public Client? SelectedClient { get => _selectedClient; set { SetProperty(ref _selectedClient, value); OnPropertyChanged(nameof(HasSelection)); } }
        public string SearchText { get => _searchText; set { SetProperty(ref _searchText, value); OnPropertyChanged(nameof(FilteredClients)); } }
        public string FilterStatus { get => _filterStatus; set { SetProperty(ref _filterStatus, value); OnPropertyChanged(nameof(FilteredClients)); } }
        public bool IsEditing { get => _isEditing; set => SetProperty(ref _isEditing, value); }
        public Client EditClient { get => _editClient; set => SetProperty(ref _editClient, value); }
        public bool HasSelection => SelectedClient != null;

        public int TotalClients => Clients.Count;
        public int ActiveClients => Clients.Count(c => c.Status == ClientStatus.Active);
        public int VIPClients => Clients.Count(c => c.Status == ClientStatus.VIP);
        public decimal TotalRevenue => Clients.Sum(c => c.TotalRevenue);

        public string[] StatusOptions { get; } = { "All", "Active", "Inactive", "VIP", "Prospect" };
        public ClientStatus[] ClientStatusValues { get; } = (ClientStatus[])Enum.GetValues(typeof(ClientStatus));

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }

        public ClientsViewModel(AppDbContext db)
        {
            _db = db;
            AddCommand = new RelayCommand(StartAdd);
            EditCommand = new RelayCommand(StartEdit, () => SelectedClient != null);
            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(() => IsEditing = false);
            DeleteCommand = new RelayCommand(Delete, () => SelectedClient != null);
            RefreshCommand = new RelayCommand(Load);
            Load();
        }

        private void Load()
        {
            Clients = new ObservableCollection<Client>(_db.Clients.OrderBy(c => c.Name).ToList());
            OnPropertyChanged(nameof(FilteredClients));
            OnPropertyChanged(nameof(TotalClients));
            OnPropertyChanged(nameof(ActiveClients));
            OnPropertyChanged(nameof(VIPClients));
            OnPropertyChanged(nameof(TotalRevenue));
        }

        private void StartAdd()
        {
            EditClient = new Client { CreatedAt = DateTime.Now };
            IsEditing = true;
        }

        private void StartEdit()
        {
            if (SelectedClient == null) return;
            EditClient = new Client
            {
                Id = SelectedClient.Id, Name = SelectedClient.Name, Company = SelectedClient.Company,
                Email = SelectedClient.Email, Phone = SelectedClient.Phone, Address = SelectedClient.Address,
                City = SelectedClient.City, Status = SelectedClient.Status, Notes = SelectedClient.Notes,
                TotalRevenue = SelectedClient.TotalRevenue, CreatedAt = SelectedClient.CreatedAt
            };
            IsEditing = true;
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(EditClient.Name)) { MessageBox.Show("Client name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (EditClient.Id == 0)
            {
                _db.Clients.Add(EditClient);
            }
            else
            {
                var existing = _db.Clients.Find(EditClient.Id);
                if (existing != null)
                {
                    existing.Name = EditClient.Name; existing.Company = EditClient.Company; existing.Email = EditClient.Email;
                    existing.Phone = EditClient.Phone; existing.Address = EditClient.Address; existing.City = EditClient.City;
                    existing.Status = EditClient.Status; existing.Notes = EditClient.Notes;
                }
            }
            _db.SaveChanges();
            IsEditing = false;
            Load();
        }

        private void Delete()
        {
            if (SelectedClient == null) return;
            var result = MessageBox.Show($"Delete client '{SelectedClient.Name}'?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                _db.Clients.Remove(SelectedClient);
                _db.SaveChanges();
                Load();
            }
        }
    }
}
