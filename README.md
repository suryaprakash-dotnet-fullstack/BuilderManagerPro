# 🏗 Builder Manager Pro
### Complete Business Management System for Builders & Contractors
**Built with .NET 8 WPF + Material Design + Entity Framework Core + SQLite**

---

## ✅ FEATURES

### 📊 Dashboard
- Live KPI cards: Clients, Projects, Revenue, Employees
- 6-month revenue trend chart (LiveCharts)
- Project status pie chart
- Low stock alerts
- Recent projects, invoices, and overdue warnings

### 👥 Client Management
- Full CRUD (Add, Edit, Delete)
- Filter by status (Active, VIP, Prospect, Inactive)
- Search by name, company, email
- Track total revenue per client
- Status color coding

### 🏛 Project Management
- Track Residential, Commercial, Industrial, Renovation, Infrastructure projects
- Budget vs Spent tracking with remaining budget
- Progress % tracking
- Link projects to clients
- Filter by status (Planning, In Progress, On Hold, Completed)
- Deadline management

### 📦 Stock / Material Management
- Full inventory with SKU, category, supplier, unit
- Minimum stock alerts (highlighted in yellow)
- Stock transaction log (Purchase, Usage, Return, Adjustment, Transfer)
- Auto-update quantity on transactions
- Export stock report to Excel (Desktop)
- Filter by category and low-stock

### 👤 Employee Management
- Full employee profiles with role, department, salary
- Hourly rate and monthly salary tracking
- Status management (Active, On Leave, Probation, Terminated)
- Search by name, role, department
- Monthly payroll KPI

### 🧾 Invoice Management
- Auto-generated invoice numbers (INV-YYYYMM-XXXX)
- Tax rate and discount support
- One-click Mark as Paid
- Status: Draft → Sent → Paid / Overdue
- Row color coding (green = paid, red = overdue)
- Track amount due

### 💸 Expense Tracking
- Categorized expenses (Materials, Labor, Equipment, etc.)
- Date range filter
- Link expenses to projects
- Payment method tracking

### 🏭 Supplier Management
- Full supplier profiles with contact info
- Category and status management
- Total purchased tracking

### 📈 Reports & Analytics
- Revenue vs Expenses bar chart (6 months)
- Stock value by category pie chart
- Profit margin calculation
- Project completion stats
- Export financial report to Excel

### ⚙ Settings
- Company information configuration
- Currency and theme preferences
- Auto-backup toggle
- App version and tech stack info

---

## 🚀 HOW TO RUN

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Windows 10/11

### Steps
```bash
# 1. Restore packages
dotnet restore

# 2. Build and run
dotnet run

# OR build a release EXE:
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The app creates `BuilderManager.db` (SQLite) in the same folder automatically on first run with sample data.

---

## 🏗 TECH STACK

| Layer | Technology |
|---|---|
| UI Framework | WPF (.NET 8) |
| Architecture | MVVM (Manual) |
| ORM | Entity Framework Core 8 |
| Database | SQLite (file-based, no server needed) |
| UI Theme | Material Design in XAML Toolkit |
| Charts | LiveCharts.Wpf |
| Excel Export | ClosedXML |
| PDF Export | iTextSharp |

---

## 📁 PROJECT STRUCTURE

```
BuilderManager/
├── Models/          # All domain models (Client, Project, Material, Employee, etc.)
├── ViewModels/      # MVVM ViewModels with business logic
├── Views/           # XAML Views (UserControls per module)
├── Data/            # AppDbContext + seed data
├── Assets/          # Icons
├── App.xaml         # Global styles and themes
└── BuilderManager.csproj
```

---

## 💡 EXTENDING THE APP

- **Add PDF invoices**: Use iTextSharp (already referenced) in InvoicesViewModel
- **Add user login**: Add a `Users` table and LoginWindow
- **Add attendance tracking**: The `Attendance` model is ready in Models.cs
- **Add payroll**: The `Payroll` model is ready - build a PayrollViewModel
- **Add dark mode**: Change `BaseTheme="Dark"` in App.xaml

---

*Builder Manager Pro — Built for contractors, construction companies, and project managers*
