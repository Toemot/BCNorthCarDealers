# Claude.md - BCNorthCarDealer Project Guide

## Project Overview
BCNorthCarDealer is a car dealership management web application that enables full CRUD operations for Cars, Customers, Dealers, and Sales. It also provides a third-party JSON API for querying sales data.

---

## Technology Stack

| Layer | Technology |
|-------|------------|
| **Database** | SQL Server |
| **Data Access** | ADO.NET (direct SQL in controllers) |
| **Backend** | ASP.NET Core 8.0 Web API |
| **Frontend** | HTML5, CSS (Bootstrap 5), Vanilla JavaScript |
| **Authentication** | None (not implemented) |

---

## Project Structure

```
BCNorthCarDealers/
├── BCNorthCarDealers.sln
├── BCNorthCarDealerAPI/
│   ├── BCNorthCarDealerAPI.csproj
│   ├── Program.cs                    # All config in one file
│   ├── appsettings.json              # Connection string
│   ├── Models/
│   │   └── Models.cs                 # All models in one file
│   ├── Controllers/
│   │   ├── CarsController.cs         # CRUD + ADO.NET inline
│   │   ├── CustomersController.cs
│   │   ├── DealersController.cs
│   │   └── SalesController.cs        # Includes third-party filter API
│   └── wwwroot/                      # Static frontend files
│       ├── index.html
│       ├── css/styles.css
│       ├── js/api.js
│       └── pages/*.html
├── Database/                         # SQL scripts
├── README.md                         # Full documentation
├── Plan.md
└── Claude.md                         # This file
```

---

## Architecture Principles

This project follows KISS/YAGNI principles:
- **No Repository Pattern**: ADO.NET code directly in controllers
- **No Service Layer**: No unnecessary abstraction
- **Single Models File**: All entities in Models.cs
- **Minimal Functions**: Only extract if >20 lines and reused
- **Minimal Classes**: No single-function classes

---

## Database Schema

### Core Tables
- **Cars**: CarId, Make, Model, Year, Price, VIN, Color, Status, IsActive
- **Customers**: CustomerId, FirstName, LastName, Email, Phone, Address, IsActive
- **Dealers**: DealerId, DealerName, Email, Phone, Address, IsActive
- **Sales**: SaleId, CustomerId, CarId, DealerId, SalePrice, SaleDate, PaymentMethod, Notes
- **DealerInventory**: InventoryId, DealerId, CarId, DateAdded
- **AuditLog**: Tracks all Sales table changes (INSERT/UPDATE/DELETE)

### Key Relationships
- A Car belongs to one Dealer (via DealerInventory)
- A Sale links a Customer, Car, and Dealer
- A Customer can buy multiple cars from multiple dealers
- Each Car can only be sold once

### Soft Delete
All main tables use `IsActive` flag (1=Active, 0=Deleted). Always filter by `IsActive = 1`.

---

## API Endpoints

### Cars
- `GET /api/cars` - Get all active cars
- `GET /api/cars/{id}` - Get car by ID
- `GET /api/cars/available` - Get available cars only
- `GET /api/cars/dealer/{dealerId}` - Get cars by dealer
- `POST /api/cars` - Create new car
- `PUT /api/cars/{id}` - Update car
- `DELETE /api/cars/{id}` - Soft delete car

### Customers
- `GET /api/customers` - Get all active customers
- `GET /api/customers/{id}` - Get customer by ID
- `POST /api/customers` - Create new customer
- `PUT /api/customers/{id}` - Update customer
- `DELETE /api/customers/{id}` - Soft delete customer

### Dealers
- `GET /api/dealers` - Get all active dealers
- `GET /api/dealers/{id}` - Get dealer by ID
- `GET /api/dealers/{id}/inventory` - Get dealer's inventory
- `POST /api/dealers` - Create new dealer
- `PUT /api/dealers/{id}` - Update dealer
- `DELETE /api/dealers/{id}` - Soft delete dealer

### Sales (Third-Party API)
- `GET /api/sales` - Get all sales with full details (JSON)
- `GET /api/sales/{id}` - Get sale by ID with full details
- `GET /api/sales/filter` - Filter sales by date range, dealer, customer
- `POST /api/sales` - Create new sale (updates car status to 'Sold')
- `PUT /api/sales/{id}` - Update sale
- `DELETE /api/sales/{id}` - Delete sale (sets car back to Available)

### Third-Party API Response Format
```json
{
  "success": true,
  "count": 10,
  "data": [
    {
      "saleId": 1,
      "saleDate": "2025-06-15T00:00:00",
      "salePrice": 24500.00,
      "customer": { "customerId": 1, "firstName": "James", "lastName": "Wilson", "email": "..." },
      "car": { "carId": 3, "make": "Toyota", "model": "Corolla", "year": 2024, "vin": "...", "color": "Blue" },
      "dealer": { "dealerId": 1, "dealerName": "BC North Vancouver Motors", "email": "..." }
    }
  ]
}
```

---

## Coding Conventions

### C# / Backend
- Use async/await for all database operations
- Use parameterized queries to prevent SQL injection
- Return appropriate HTTP status codes (200, 201, 400, 404, 500)
- Use `using` statements for SqlConnection and SqlCommand
- Connection string stored in appsettings.json
- ADO.NET code directly in controllers (no repository)

### JavaScript / Frontend
- Use vanilla JavaScript (ES6+)
- No frameworks (React, Vue, Angular)
- Use Fetch API for HTTP requests
- Use Bootstrap 5 for styling
- Inline scripts in HTML pages (KISS principle)
- Use async/await for API calls

### HTML/CSS
- Semantic HTML5
- Bootstrap 5 components
- Responsive design (mobile-first)
- Consistent naming conventions

---

## Common Tasks

### Adding a New Entity
1. Add SQL table to Database scripts
2. Add C# model to Models/Models.cs
3. Create new controller in Controllers/
4. Create frontend HTML page in wwwroot/pages/
6. Create JavaScript module in wwwroot/js/

### Creating a Sale
1. User selects Customer from dropdown
2. User selects Dealer from dropdown
3. Available cars for selected dealer are shown
4. User selects Car and enters sale details
5. POST to /api/sales
6. Backend updates Car status to 'Sold'
7. Audit log entry is created automatically

### Soft Deleting a Record
1. Call DELETE endpoint
2. Backend sets IsActive = 0
3. Record is hidden from UI but preserved in database

---

## Important Notes

1. **No Authentication**: This app has no login/security. Not for production use.
2. **Audit Trail**: Only Sales table is audited. Check AuditLog for sale history.
3. **VIN Uniqueness**: Each car must have a unique VIN.
4. **One Sale Per Car**: A car can only be sold once (enforced by unique constraint).
5. **Soft Delete**: Records are never physically deleted from the database.

---

## Testing the Database

Run scripts in order:
```sql
-- 1. Create database and tables
01_CreateDatabase.sql

-- 2. Insert sample data
02_SampleData.sql

-- 3. Create audit triggers
03_AuditTriggers.sql

-- 4. Create views (optional)
04_ViewsAndQueries.sql
```

---

## Troubleshooting

| Issue | Solution |
|-------|----------|
| Connection refused | Check SQL Server is running and connection string is correct |
| CORS errors | Ensure CORS is enabled in ASP.NET Core for frontend origin |
| Car not appearing | Check IsActive = 1 and Status = 'Available' |
| Sale not creating | Verify Car is 'Available' and not already sold |
| Audit not logging | Check triggers exist on Sales table |

---

*Last Updated: January 22, 2026*
