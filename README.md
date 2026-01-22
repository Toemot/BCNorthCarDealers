# BC North Car Dealers

A car dealership management web application with full CRUD functionality for Cars, Customers, Dealers, and Sales.

---

## Project Overview

BC North Car Dealers is a web application that enables:
- **Inventory Management**: Track cars across multiple dealerships
- **Customer Management**: Maintain customer records
- **Dealer Management**: Manage dealership information
- **Sales Processing**: Create and track car sales
- **Third-Party API**: Query sales data via JSON API

---

## Solution Structure

```
BCNorthCarDealers/
├── BCNorthCarDealers.sln           # Visual Studio solution file
│
├── BCNorthCarDealerAPI/            # ASP.NET Core Web API
│   ├── BCNorthCarDealerAPI.csproj  # Project file (.NET 8.0)
│   ├── Program.cs                  # Application entry point & configuration
│   ├── appsettings.json            # Configuration (connection string)
│   ├── Models/
│   │   └── Models.cs               # All entity models
│   ├── Controllers/
│   │   ├── CarsController.cs       # Cars CRUD API
│   │   ├── CustomersController.cs  # Customers CRUD API
│   │   ├── DealersController.cs    # Dealers CRUD API
│   │   └── SalesController.cs      # Sales CRUD + Third-party API
│   └── wwwroot/                    # Static frontend files
│       ├── index.html              # Dashboard
│       ├── css/styles.css          # Custom styles
│       ├── js/api.js               # API helper functions
│       └── pages/
│           ├── cars.html           # Cars management
│           ├── customers.html      # Customers management
│           ├── dealers.html        # Dealers management
│           └── sales.html          # Sales management
│
├── Database/                       # SQL Server scripts
│   ├── 01_CreateDatabase.sql       # Database & table creation
│   ├── 02_SampleData.sql           # Sample data (30 cars, 10 customers, 3 dealers)
│   ├── 03_AuditTriggers.sql        # Sales audit triggers
│   └── 04_ViewsAndQueries.sql      # Useful views
│
├── Plan.md                         # Project architecture plan
├── Claude.md                       # AI assistant guidance
└── README.md                       # This file
```

---

## Getting Started (Step-by-Step)

### Prerequisites

| Requirement | Version | Download |
|-------------|---------|----------|
| Visual Studio | 2022 or later | [Download](https://visualstudio.microsoft.com/) |
| .NET SDK | 8.0 | [Download](https://dotnet.microsoft.com/download/dotnet/8.0) |
| SQL Server | LocalDB (included with VS) or SQL Server Express | Included with Visual Studio |

### Step 1: Clone/Open the Project

1. Open **Visual Studio**
2. Select **File → Open → Project/Solution**
3. Navigate to `BCNorthCarDealers.sln` and open it
4. Wait for NuGet packages to restore automatically

### Step 2: Set Up the Database

#### Option A: Using Visual Studio SQL Server Object Explorer

1. Open **View → SQL Server Object Explorer**
2. Expand **SQL Server → (localdb)\MSSQLLocalDB**
3. Right-click **Databases** → **Add New Database** (skip this, script will create it)
4. Right-click **(localdb)\MSSQLLocalDB** → **New Query**
5. Run scripts in this exact order:

**Script 1: Create Database & Tables**
```
Open: Database/01_CreateDatabase.sql
Execute: Ctrl+Shift+E (or click Execute button)
```

**Script 2: Insert Sample Data**
```
Open: Database/02_SampleData.sql
Execute: Ctrl+Shift+E
```

**Script 3: Create Audit Triggers**
```
Open: Database/03_AuditTriggers.sql
Execute: Ctrl+Shift+E
```

**Script 4: Create Views (Optional)**
```
Open: Database/04_ViewsAndQueries.sql
Execute: Ctrl+Shift+E
```

#### Option B: Using SQL Server Management Studio (SSMS)

1. Open **SSMS**
2. Connect to: `(localdb)\MSSQLLocalDB`
3. Open each script file and execute in order (F5)

#### Verify Database Setup

After running all scripts, you should see:
- Database: `BCNorthCarDealerDB`
- Tables: Cars (30 rows), Customers (10 rows), Dealers (3 rows), Sales (11 rows), DealerInventory, AuditLog
- Views: vw_AvailableCarsByDealer, vw_SalesHistory, vw_CustomerPurchaseSummary, vw_DealerSalesSummary

### Step 3: Configure Connection String

The connection string is already configured for LocalDB in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=BCNorthCarDealerDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**If using a different SQL Server instance**, update the connection string:
```json
"DefaultConnection": "Server=YOUR_SERVER_NAME;Database=BCNorthCarDealerDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

### Step 4: Run the Application

#### Using Visual Studio (Recommended)

1. Set **BCNorthCarDealerAPI** as the startup project (right-click → Set as Startup Project)
2. Press **F5** (Debug) or **Ctrl+F5** (Run without debugging)
3. Visual Studio will open a browser automatically

#### Using Command Line

```powershell
cd BCNorthCarDealerAPI
dotnet restore
dotnet run
```

### Step 5: Access the Application

Once running, the console will show URLs like:
```
Now listening on: https://localhost:52959
Now listening on: http://localhost:52960
```

| Page | URL | Description |
|------|-----|-------------|
| **Dashboard** | https://localhost:52959/ | Home page with summary stats |
| **Swagger UI** | https://localhost:52959/swagger | API documentation & testing |
| **Cars** | https://localhost:52959/pages/cars.html | Manage car inventory |
| **Customers** | https://localhost:52959/pages/customers.html | Manage customers |
| **Dealers** | https://localhost:52959/pages/dealers.html | Manage dealers |
| **Sales** | https://localhost:52959/pages/sales.html | Create and manage sales |

> **Note:** Your port number may differ. Check the console output for the actual URL.

### Step 6: Test with Swagger

1. Navigate to **https://localhost:52959/swagger**
2. You'll see all API endpoints grouped by controller
3. Click on an endpoint to expand it
4. Click **Try it out** → **Execute** to test

**Test the Sales API (Third-Party Endpoint):**
```
GET /api/sales          → Returns all sales with full details
GET /api/sales/1        → Returns sale #1
GET /api/sales/filter?dealerId=1 → Filter by dealer
```

### Troubleshooting

| Issue | Solution |
|-------|----------|
| Database connection failed | Verify LocalDB is running: `sqllocaldb info MSSQLLocalDB` |
| Port already in use | Close other instances or change port in `launchSettings.json` |
| Tables not found | Run database scripts in correct order (01, 02, 03, 04) |
| Swagger not loading | Ensure `Swashbuckle.AspNetCore` package is installed |
| CORS errors | API is configured to allow all origins by default |

### Quick Test Checklist

- [ ] Database created with sample data
- [ ] Application starts without errors
- [ ] Dashboard shows counts (30 cars, 10 customers, 3 dealers)
- [ ] Swagger UI loads and shows all endpoints
- [ ] Can create a new sale from Sales page

---

## Architecture

### Technology Stack

| Layer | Technology |
|-------|------------|
| Database | SQL Server |
| Data Access | ADO.NET (direct SQL) |
| Backend | ASP.NET Core 8.0 Web API |
| Frontend | HTML5, Bootstrap 5, Vanilla JavaScript |

### Design Principles
- **KISS**: Simple architecture, no unnecessary layers
- **YAGNI**: Only implement what's needed
- **Minimal Abstraction**: Direct ADO.NET in controllers, no repository pattern
- **Single File Models**: All models in one file

### API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| **Cars** |||
| GET | /api/cars | Get all cars |
| GET | /api/cars/{id} | Get car by ID |
| GET | /api/cars/available | Get available cars |
| GET | /api/cars/dealer/{dealerId} | Get cars by dealer |
| POST | /api/cars | Create car |
| PUT | /api/cars/{id} | Update car |
| DELETE | /api/cars/{id} | Delete car (soft) |
| **Customers** |||
| GET | /api/customers | Get all customers |
| GET | /api/customers/{id} | Get customer by ID |
| POST | /api/customers | Create customer |
| PUT | /api/customers/{id} | Update customer |
| DELETE | /api/customers/{id} | Delete customer (soft) |
| **Dealers** |||
| GET | /api/dealers | Get all dealers |
| GET | /api/dealers/{id} | Get dealer by ID |
| GET | /api/dealers/{id}/inventory | Get dealer inventory |
| POST | /api/dealers | Create dealer |
| PUT | /api/dealers/{id} | Update dealer |
| DELETE | /api/dealers/{id} | Delete dealer (soft) |
| **Sales (Third-Party API)** |||
| GET | /api/sales | Get all sales (full details) |
| GET | /api/sales/{id} | Get sale by ID |
| GET | /api/sales/filter | Filter sales |
| POST | /api/sales | Create sale |
| PUT | /api/sales/{id} | Update sale |
| DELETE | /api/sales/{id} | Delete sale |

### Third-Party API Filter Parameters
```
GET /api/sales/filter?startDate=2025-01-01&endDate=2025-12-31&dealerId=1&customerId=1
```

---

## Database Context

### Tables

| Table | Purpose |
|-------|---------|
| Cars | Vehicle inventory (Make, Model, Year, Price, VIN, Status) |
| Customers | Customer records (Name, Email, Phone, Address) |
| Dealers | Dealership information |
| DealerInventory | Links cars to dealers |
| Sales | Purchase transactions |
| AuditLog | Tracks changes to Sales table |

### Key Constraints
- **Soft Delete**: All main tables use `IsActive` flag
- **Unique VIN**: Each car must have unique VIN
- **One Sale Per Car**: Car can only be sold once
- **Audit**: Sales INSERT/UPDATE/DELETE logged automatically

### Entity Relationships
```
Customer (1) ──────< (N) Sales (N) >────── (1) Dealer
                         │
                         │
                        (1)
                         │
                        Car
```

---

## Dataflow

### Creating a Sale
```
1. User selects Customer → GET /api/customers
2. User selects Dealer → GET /api/dealers  
3. Load available cars → GET /api/cars/dealer/{id}?status=Available
4. User selects Car (price auto-fills)
5. User submits sale → POST /api/sales
6. Backend:
   - Validates car is Available
   - Creates Sale record
   - Updates Car status to 'Sold'
   - Audit trigger logs INSERT
7. Response: { saleId, message }
```

### Third-Party Sales Query
```
Third Party → GET /api/sales/filter?dealerId=1&startDate=2025-01-01
           ↓
      SalesController.Filter()
           ↓
      ADO.NET Query (with JOIN)
           ↓
      JSON Response:
      {
        "success": true,
        "count": 5,
        "data": [
          {
            "saleId": 1,
            "customer": { "firstName": "...", ... },
            "car": { "make": "...", ... },
            "dealer": { "dealerName": "...", ... },
            ...
          }
        ]
      }
```

---

## Configuration

### Connection String
Edit `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=BCNorthCarDealerDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### CORS
Configured to allow all origins (development only).

---

## Sample Data

The database includes:
- **3 Dealers**: BC North Vancouver Motors, BC North Surrey Auto, BC North Richmond Cars
- **30 Cars**: Toyota, Honda, Ford, Chevrolet, BMW, Mercedes, Nissan, Hyundai, Kia, Volkswagen
- **10 Customers**: Realistic Canadian names and BC addresses
- **10 Sales**: Demonstrating various scenarios (multi-dealer, repeat customer)

---

## Features & Improvements

### Database Layer

| Feature | Description |
|---------|-------------|
| **Soft Delete** | `IsActive` flag on Cars, Customers, Dealers - records are never physically deleted |
| **Audit Trail** | `AuditLog` table with triggers on Sales (INSERT/UPDATE/DELETE) - stores old/new values as JSON |
| **Data Integrity** | Foreign key constraints between Sales ↔ Cars, Customers, Dealers |
| **Unique Constraints** | VIN (Cars), Email (Customers, Dealers) - prevents duplicates |
| **Status Tracking** | Car status (Available/Sold/Reserved) with CHECK constraint |
| **Dealer Inventory** | `DealerInventory` junction table - tracks which cars belong to which dealer |
| **Performance Indexes** | Indexes on frequently queried columns (Status, IsActive, SaleDate, etc.) |
| **Pre-built Views** | 4 views for common queries (AvailableCarsByDealer, SalesHistory, CustomerPurchaseSummary, DealerSalesSummary) |

### Backend (ASP.NET Core API)

| Feature | Description |
|---------|-------------|
| **RESTful API** | Full CRUD for all 4 entities (Cars, Customers, Dealers, Sales) |
| **Third-Party API** | Read-only Sales endpoint with full details (JSON response with nested objects) |
| **Filtering** | Sales filter by date range, dealer, customer via query parameters |
| **Transaction Support** | Create/Update operations use `SqlTransaction` for data consistency |
| **Automatic Status Update** | Creating a sale automatically sets car status to "Sold" |
| **Sale Reversal** | Deleting a sale sets car back to "Available" |
| **Conflict Handling** | Returns 409 Conflict for duplicate VIN/Email |
| **Parameterized Queries** | All SQL uses parameters to prevent SQL injection |
| **CORS Enabled** | Allows cross-origin requests for frontend |
| **Swagger/OpenAPI** | Auto-generated API documentation at `/swagger` |
| **Async/Await** | All database operations are asynchronous |
| **Proper HTTP Status Codes** | 200, 201, 400, 404, 409, 500 based on result |

### Frontend (HTML/CSS/JavaScript)

| Feature | Description |
|---------|-------------|
| **Dashboard** | Summary cards (total cars, customers, dealers, sales) with quick stats |
| **Recent Sales Widget** | Shows last 5 sales on dashboard |
| **Inventory Summary** | Available cars count per dealer on dashboard |
| **Data Tables** | Sortable, searchable tables for all entities |
| **Modal Forms** | Add/Edit operations via Bootstrap modals |
| **Form Validation** | HTML5 required fields, email validation |
| **Search/Filter** | Real-time filtering on all entity pages |
| **Multi-Filter (Cars)** | Filter by status AND dealer simultaneously |
| **Sales Page** | Split layout - form on left, history on right |
| **Cascading Dropdowns** | Select dealer → loads available cars for that dealer |
| **Auto-fill Price** | Selecting a car auto-fills the sale price |
| **Date Filters** | Sales page has date range filtering |
| **Toast Notifications** | Success/error messages via Bootstrap toast |
| **Confirm Dialogs** | Delete confirmations to prevent accidents |
| **Responsive Design** | Bootstrap 5 responsive grid for mobile/tablet |
| **Disable Delete** | Can't delete cars that are already sold |
| **Currency Formatting** | Prices displayed with proper formatting ($XX,XXX.XX) |

---

## Future Improvements

| Area | Potential Enhancement |
|------|----------------------|
| **Database** | Soft delete for Sales, Car service history, Payment tracking |
| **Backend** | Pagination, Sorting, API rate limiting, Structured logging |
| **Frontend** | Export to CSV, Print receipts, Charts/Reports, Dark mode |
| **Security** | API key authentication, Input sanitization, HTTPS enforcement |

---

*Created: January 22, 2026*
