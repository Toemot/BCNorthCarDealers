# BCNorthCarDealer Application Plan

## Overview
This document outlines the complete architecture plan for the BCNorthCarDealer web application. The application will manage car inventory, customer information, dealer records, and track all purchase transactions with full CRUD functionality.

---

## 1. Technology Stack

| Component | Technology | Rationale |
|-----------|------------|-----------|
| Database Engine | SQL Server | Structured relational data, ACID compliance, robust querying |
| Data Access | ADO.NET | Direct control, better performance, easier structure |
| Backend | ASP.NET Core Web API | RESTful API, C# ecosystem |
| Frontend | HTML, CSS, Vanilla JavaScript | Simple, no framework overhead |
| CSS Framework | Bootstrap 5 | Responsive design, ready components |
| Authentication | None | Not required for this version |
| IDE | Visual Studio / VS Code | Standard tooling |

---

## 2. Database Schema Design

### 2.1 Core Tables

#### **Cars**
| Column | Data Type | Constraints | Description |
|--------|-----------|-------------|-------------|
| CarId | INT | PK, IDENTITY | Unique car identifier |
| Make | NVARCHAR(50) | NOT NULL | Car manufacturer (e.g., Toyota, Ford) |
| Model | NVARCHAR(50) | NOT NULL | Car model name |
| Year | INT | NOT NULL | Manufacturing year |
| Price | DECIMAL(18,2) | NOT NULL | Sale price |
| VIN | NVARCHAR(17) | UNIQUE, NOT NULL | Vehicle Identification Number |
| Color | NVARCHAR(30) | NULL | Car color |
| Status | NVARCHAR(20) | NOT NULL, DEFAULT 'Available' | Available, Sold, Reserved |
| IsActive | BIT | NOT NULL, DEFAULT 1 | Soft delete flag (1=Active, 0=Deleted) |
| CreatedDate | DATETIME | DEFAULT GETDATE() | Record creation timestamp |

#### **Customers**
| Column | Data Type | Constraints | Description |
|--------|-----------|-------------|-------------|
| CustomerId | INT | PK, IDENTITY | Unique customer identifier |
| FirstName | NVARCHAR(50) | NOT NULL | Customer first name |
| LastName | NVARCHAR(50) | NOT NULL | Customer last name |
| Email | NVARCHAR(100) | UNIQUE, NOT NULL | Customer email address |
| Phone | NVARCHAR(20) | NULL | Contact phone number |
| Address | NVARCHAR(200) | NULL | Customer address |
| IsActive | BIT | NOT NULL, DEFAULT 1 | Soft delete flag (1=Active, 0=Deleted) |
| CreatedDate | DATETIME | DEFAULT GETDATE() | Record creation timestamp |

#### **Dealers**
| Column | Data Type | Constraints | Description |
|--------|-----------|-------------|-------------|
| DealerId | INT | PK, IDENTITY | Unique dealer identifier |
| DealerName | NVARCHAR(100) | NOT NULL | Dealership name |
| Email | NVARCHAR(100) | UNIQUE, NOT NULL | Dealer contact email |
| Phone | NVARCHAR(20) | NULL | Dealer phone number |
| Address | NVARCHAR(200) | NULL | Dealership location |
| IsActive | BIT | NOT NULL, DEFAULT 1 | Soft delete flag (1=Active, 0=Deleted) |
| CreatedDate | DATETIME | DEFAULT GETDATE() | Record creation timestamp |

---

### 2.2 Relationship Tables

#### **DealerInventory** (Links Cars to Dealers)
| Column | Data Type | Constraints | Description |
|--------|-----------|-------------|-------------|
| InventoryId | INT | PK, IDENTITY | Unique inventory record |
| DealerId | INT | FK → Dealers | Dealer who has the car |
| CarId | INT | FK → Cars | Car in inventory |
| DateAdded | DATETIME | DEFAULT GETDATE() | When car was added to inventory |

#### **Sales** (Links Customers, Cars, and Dealers - The Purchase Record)
| Column | Data Type | Constraints | Description |
|--------|-----------|-------------|-------------|
| SaleId | INT | PK, IDENTITY | Unique sale identifier |
| CustomerId | INT | FK → Customers | Customer who purchased |
| CarId | INT | FK → Cars | Car that was sold |
| DealerId | INT | FK → Dealers | Dealer who sold the car |
| SalePrice | DECIMAL(18,2) | NOT NULL | Final sale price |
| SaleDate | DATETIME | NOT NULL, DEFAULT GETDATE() | Date of sale |
| PaymentMethod | NVARCHAR(50) | NULL | Cash, Finance, Lease |
| Notes | NVARCHAR(500) | NULL | Additional sale notes |

---

### 2.3 Audit Table

#### **AuditLog**
| Column | Data Type | Constraints | Description |
|--------|-----------|-------------|-------------|
| AuditId | INT | PK, IDENTITY | Unique audit record |
| TableName | NVARCHAR(50) | NOT NULL | Table that was modified |
| RecordId | INT | NOT NULL | ID of the affected record |
| Action | NVARCHAR(20) | NOT NULL | INSERT, UPDATE, DELETE |
| OldValues | NVARCHAR(MAX) | NULL | JSON of previous values |
| NewValues | NVARCHAR(MAX) | NULL | JSON of new values |
| ChangedBy | NVARCHAR(100) | NULL | User who made the change |
| ChangedDate | DATETIME | DEFAULT GETDATE() | Timestamp of change |

---

## 3. Entity Relationship Diagram (ERD)

```
┌─────────────┐       ┌─────────────────┐       ┌─────────────┐
│  Customers  │       │     Sales       │       │   Dealers   │
├─────────────┤       ├─────────────────┤       ├─────────────┤
│ CustomerId  │──┐    │ SaleId          │    ┌──│ DealerId    │
│ FirstName   │  │    │ CustomerId (FK) │────┘  │ DealerName  │
│ LastName    │  └───>│ CarId (FK)      │       │ Email       │
│ Email       │       │ DealerId (FK)   │<──┐   │ Phone       │
│ Phone       │       │ SalePrice       │   │   │ Address     │
│ Address     │       │ SaleDate        │   │   └─────────────┘
└─────────────┘       │ PaymentMethod   │   │         │
                      └─────────────────┘   │         │
                              │             │         │
                              │             │   ┌─────────────────┐
                              ▼             │   │ DealerInventory │
                      ┌─────────────┐       │   ├─────────────────┤
                      │    Cars     │       │   │ InventoryId     │
                      ├─────────────┤       │   │ DealerId (FK)   │
                      │ CarId       │<──────┴───│ CarId (FK)      │
                      │ Make        │           │ DateAdded       │
                      │ Model       │           └─────────────────┘
                      │ Year        │
                      │ Price       │       ┌─────────────────┐
                      │ VIN         │       │    AuditLog     │
                      │ Color       │       ├─────────────────┤
                      │ Status      │       │ AuditId         │
                      └─────────────┘       │ TableName       │
                                            │ RecordId        │
                                            │ Action          │
                                            │ OldValues       │
                                            │ NewValues       │
                                            │ ChangedBy       │
                                            │ ChangedDate     │
                                            └─────────────────┘
```

---

## 4. Relationships Summary

| Relationship | Type | Description |
|--------------|------|-------------|
| Dealer → Cars | One-to-Many | A dealer can have many cars in inventory |
| Customer → Sales | One-to-Many | A customer can make multiple purchases |
| Dealer → Sales | One-to-Many | A dealer can make multiple sales |
| Car → Sale | One-to-One | Each car can only be sold once |
| Customer ↔ Dealer | Many-to-Many (via Sales) | Customers can buy from multiple dealers |

---

## 5. Sample Data Plan

### 5.1 Dealers (3 records)
- BC North Vancouver Motors
- BC North Surrey Auto
- BC North Richmond Cars

### 5.2 Cars (30 records)
Mix of popular makes distributed across dealers:
- **Makes**: Toyota, Honda, Ford, Chevrolet, BMW, Mercedes, Nissan, Hyundai, Kia, Volkswagen
- **Models**: Various popular models per make
- **Years**: 2020-2025
- **Price Range**: $15,000 - $85,000
- **Status**: Mix of Available and Sold

### 5.3 Customers (10 records)
- Realistic Canadian names
- Unique email addresses
- BC-based addresses

### 5.4 Sample Sales
- Create 8-12 sales records showing:
  - One customer buying multiple cars from same dealer
  - One customer buying cars from different dealers
  - Various payment methods

---

## 6. Implementation Steps

### Phase 1: Database Setup ✅ COMPLETED
1. [x] Create SQL Server database named `BCNorthCarDealerDB`
2. [x] Create core tables (Cars, Customers, Dealers)
3. [x] Create relationship tables (DealerInventory, Sales)
4. [x] Create AuditLog table
5. [x] Add foreign key constraints
6. [x] Add indexes for performance

**Script:** `Database/01_CreateDatabase.sql`

### Phase 2: Sample Data ✅ COMPLETED
7. [x] Insert 3 dealer records
8. [x] Insert 30 car records
9. [x] Insert 10 customer records
10. [x] Insert dealer inventory records
11. [x] Insert sample sales records (10 sales demonstrating various scenarios)
12. [x] Verify data integrity

**Script:** `Database/02_SampleData.sql`

### Phase 3: Audit Implementation ✅ COMPLETED
13. [x] Create triggers for INSERT/UPDATE/DELETE on Sales table only
14. [x] Test audit logging

**Script:** `Database/03_AuditTriggers.sql`

### Phase 4: Useful Views ✅ COMPLETED
15. [x] Create views for common queries
16. [x] Available cars by dealer view
17. [x] Sales history view
18. [x] Customer and dealer summary views

**Script:** `Database/04_ViewsAndQueries.sql`

### Phase 5: ADO.NET Data Access (PENDING)
19. [ ] Create connection string configuration
20. [ ] Create data access layer classes
21. [ ] Implement CRUD operations (with soft delete support)
22. [ ] Implement transaction support for sales

---

## 8. Frontend Architecture Plan

### 8.1 Technology Choices

| Component | Choice | Notes |
|-----------|--------|-------|
| HTML | HTML5 | Semantic markup |
| CSS Framework | Bootstrap 5 | Via CDN, responsive grid, components |
| JavaScript | Vanilla ES6+ | No React/Vue/Angular |
| HTTP Client | Fetch API | Native browser API |
| Icons | Bootstrap Icons | Consistent with Bootstrap |

### 8.2 Project Structure

```
wwwroot/
├── index.html                 # Main dashboard/landing page
├── css/
│   └── styles.css             # Custom styles (Bootstrap overrides)
├── js/
│   ├── api.js                 # API service layer (fetch wrapper)
│   ├── utils.js               # Helper functions (formatting, validation)
│   ├── cars.js                # Cars CRUD logic
│   ├── customers.js           # Customers CRUD logic
│   ├── dealers.js             # Dealers CRUD logic
│   └── sales.js               # Sales CRUD logic
└── pages/
    ├── cars.html              # Cars management page
    ├── customers.html         # Customers management page
    ├── dealers.html           # Dealers management page
    └── sales.html             # Sales management page
```

### 8.3 Page Layouts

#### Dashboard (index.html)
- **Header**: App logo, navigation menu
- **Summary Cards**: Total cars, customers, dealers, sales
- **Quick Stats**: Recent sales, available inventory count
- **Navigation**: Links to all CRUD pages

#### Entity Pages (Cars, Customers, Dealers)
Each page follows the same layout pattern:

```
┌─────────────────────────────────────────────────────────────┐
│  Navigation Bar                                             │
├─────────────────────────────────────────────────────────────┤
│  Page Title              [+ Add New] Button                 │
├─────────────────────────────────────────────────────────────┤
│  Search/Filter Bar                                          │
├─────────────────────────────────────────────────────────────┤
│  ┌─────────────────────────────────────────────────────┐   │
│  │  Data Table                                          │   │
│  │  - Column headers (sortable)                         │   │
│  │  - Data rows with Edit/Delete actions                │   │
│  │  - Pagination controls                               │   │
│  └─────────────────────────────────────────────────────┘   │
├─────────────────────────────────────────────────────────────┤
│  Footer                                                     │
└─────────────────────────────────────────────────────────────┘
```

#### Sales Page (sales.html) - Special Layout
```
┌─────────────────────────────────────────────────────────────┐
│  Navigation Bar                                             │
├─────────────────────────────────────────────────────────────┤
│  "Create New Sale"                    "Sales History"       │
│  ┌─────────────────────┐             ┌─────────────────────┐│
│  │ Customer Dropdown   │             │  Sales Table        ││
│  │ Dealer Dropdown     │             │  - Date             ││
│  │ Available Cars List │             │  - Customer         ││
│  │ (filtered by dealer)│             │  - Car              ││
│  │ Sale Price          │             │  - Dealer           ││
│  │ Payment Method      │             │  - Price            ││
│  │ Notes               │             │  - Actions          ││
│  │ [Create Sale]       │             │                     ││
│  └─────────────────────┘             └─────────────────────┘│
└─────────────────────────────────────────────────────────────┘
```

### 8.4 UI Components

#### Navigation Bar
- Logo/Brand: "BC North Car Dealers"
- Menu Items: Dashboard, Cars, Customers, Dealers, Sales
- Responsive hamburger menu for mobile

#### Data Tables
- Bootstrap table with striped rows
- Sortable columns (client-side)
- Search/filter functionality
- Edit and Delete action buttons per row
- Pagination (10/25/50 items per page)

#### Forms (Modal-based)
- Add/Edit forms open in Bootstrap modals
- Form validation (required fields, email format, etc.)
- Success/Error toast notifications
- Confirmation dialog for delete actions

#### Cards (Dashboard)
- Bootstrap cards for summary stats
- Icon + number + label format
- Clickable to navigate to respective pages

### 8.5 CRUD Operations by Entity

#### Cars
| Operation | UI Element | API Call |
|-----------|------------|----------|
| Create | Modal form | POST /api/cars |
| Read | Data table | GET /api/cars |
| Update | Modal form (pre-filled) | PUT /api/cars/{id} |
| Delete | Confirm dialog | DELETE /api/cars/{id} |

**Form Fields:**
- Make (dropdown or text)
- Model (text)
- Year (number, 2000-2026)
- Price (currency input)
- VIN (text, 17 chars)
- Color (dropdown)
- Status (dropdown: Available, Reserved)
- Dealer (dropdown - for inventory assignment)

#### Customers
| Operation | UI Element | API Call |
|-----------|------------|----------|
| Create | Modal form | POST /api/customers |
| Read | Data table | GET /api/customers |
| Update | Modal form (pre-filled) | PUT /api/customers/{id} |
| Delete | Confirm dialog | DELETE /api/customers/{id} |

**Form Fields:**
- First Name (text, required)
- Last Name (text, required)
- Email (email input, required, unique)
- Phone (tel input)
- Address (textarea)

#### Dealers
| Operation | UI Element | API Call |
|-----------|------------|----------|
| Create | Modal form | POST /api/dealers |
| Read | Data table | GET /api/dealers |
| Update | Modal form (pre-filled) | PUT /api/dealers/{id} |
| Delete | Confirm dialog | DELETE /api/dealers/{id} |

**Form Fields:**
- Dealer Name (text, required)
- Email (email input, required, unique)
- Phone (tel input)
- Address (textarea)

#### Sales
| Operation | UI Element | API Call |
|-----------|------------|----------|
| Create | Inline form (left panel) | POST /api/sales |
| Read | Data table (right panel) | GET /api/sales |
| Update | Modal form | PUT /api/sales/{id} |
| Delete | Confirm dialog | DELETE /api/sales/{id} |

**Form Fields:**
- Customer (dropdown, required) → GET /api/customers
- Dealer (dropdown, required) → GET /api/dealers
- Car (dropdown, filtered by dealer, required) → GET /api/cars/dealer/{dealerId}?status=Available
- Sale Price (currency, pre-filled from car price)
- Sale Date (date picker, default today)
- Payment Method (dropdown: Cash, Finance, Lease)
- Notes (textarea)

### 8.6 JavaScript Module Design

#### api.js - API Service Layer
```javascript
// Base URL configuration
// Generic CRUD functions: get, post, put, delete
// Error handling wrapper
// Response parsing
```

#### utils.js - Utility Functions
```javascript
// formatCurrency(amount)
// formatDate(dateString)
// showToast(message, type)
// showConfirmDialog(message)
// validateForm(formElement)
// populateDropdown(selectElement, data, valueField, textField)
```

#### Entity Modules (cars.js, customers.js, dealers.js, sales.js)
```javascript
// loadData() - Fetch and display in table
// openAddModal() - Open empty form
// openEditModal(id) - Open pre-filled form
// saveRecord(formData) - Create or update
// deleteRecord(id) - Soft delete with confirmation
// renderTable(data) - Build table HTML
// bindEvents() - Attach event listeners
```

### 8.7 User Workflows

#### Creating a Sale (Primary Workflow)
1. User navigates to Sales page
2. User selects a Customer from dropdown
3. User selects a Dealer from dropdown
4. Available cars for that dealer are loaded
5. User selects a Car (price auto-fills)
6. User optionally adjusts price, selects payment method, adds notes
7. User clicks "Create Sale"
8. System validates all fields
9. System calls POST /api/sales
10. Backend updates car status to "Sold"
11. Audit log entry created automatically
12. Success toast shown
13. Sales table refreshes

#### Editing an Existing Record
1. User clicks Edit button on table row
2. Modal opens with pre-filled data
3. User modifies fields
4. User clicks Save
5. System validates and calls PUT endpoint
6. Success toast shown
7. Table refreshes

#### Deleting a Record
1. User clicks Delete button on table row
2. Confirmation dialog appears
3. User confirms
4. System calls DELETE endpoint (soft delete)
5. Success toast shown
6. Row removed from table

### 8.8 Responsive Design

| Breakpoint | Layout Changes |
|------------|----------------|
| Desktop (≥992px) | Full table, side-by-side panels on Sales page |
| Tablet (768-991px) | Scrollable table, stacked panels |
| Mobile (<768px) | Card view instead of table, hamburger menu |

### 8.9 Error Handling

| Error Type | User Feedback |
|------------|---------------|
| Network error | "Unable to connect to server. Please try again." |
| Validation error | Inline field messages + form highlight |
| 404 Not Found | "Record not found. It may have been deleted." |
| 409 Conflict | "This record already exists (duplicate email/VIN)." |
| 500 Server Error | "Something went wrong. Please try again later." |

---

## 9. Third-Party API Specification

### 9.1 Overview
The API enables third-party tools to query all car sales data. The API returns JSON and supports filtering.

### 9.2 API Requirements

| Requirement | Decision |
|-------------|----------|
| Access Level | **Read-only** (GET requests only) |
| Response Format | **JSON** |
| Authentication | **None** (open access) |
| Pagination | **Not required** (small dataset) |
| Data Detail | **Full details** (names, not just IDs) |

### 9.3 Sales API Endpoints

#### GET /api/sales
Returns all sales with full details.

**Response Format:**
```json
{
  "success": true,
  "count": 10,
  "data": [
    {
      "saleId": 1,
      "saleDate": "2025-06-15T00:00:00",
      "salePrice": 24500.00,
      "paymentMethod": "Finance",
      "notes": "Trade-in discount applied",
      "customer": {
        "customerId": 1,
        "firstName": "James",
        "lastName": "Wilson",
        "email": "james.wilson@email.com"
      },
      "car": {
        "carId": 3,
        "make": "Toyota",
        "model": "Corolla",
        "year": 2024,
        "vin": "5YFBURHE7JP123456",
        "color": "Blue"
      },
      "dealer": {
        "dealerId": 1,
        "dealerName": "BC North Vancouver Motors",
        "email": "sales@bcnorthvan.com"
      }
    }
  ]
}
```

#### GET /api/sales/{id}
Returns a single sale by ID with full details.

#### GET /api/sales/filter
Filter sales by various criteria.

**Query Parameters:**
| Parameter | Type | Description | Example |
|-----------|------|-------------|---------|
| `startDate` | date | Filter sales from this date | `2025-01-01` |
| `endDate` | date | Filter sales until this date | `2025-12-31` |
| `dealerId` | int | Filter by dealer ID | `1` |
| `customerId` | int | Filter by customer ID | `1` |

**Example Requests:**
```
GET /api/sales/filter?startDate=2025-01-01&endDate=2025-06-30
GET /api/sales/filter?dealerId=1
GET /api/sales/filter?customerId=1
GET /api/sales/filter?dealerId=1&startDate=2025-01-01&endDate=2025-12-31
```

### 9.4 Error Response Format
```json
{
  "success": false,
  "error": {
    "code": "NOT_FOUND",
    "message": "Sale with ID 999 not found"
  }
}
```

### 9.5 HTTP Status Codes

| Code | Meaning |
|------|---------|
| 200 | Success |
| 400 | Bad Request (invalid parameters) |
| 404 | Not Found |
| 500 | Server Error |

---

## 10. Implementation Phases

### Phase 6: Backend API (PENDING)
23. [ ] Create ASP.NET Core Web API project
24. [ ] Create entity models (Car, Customer, Dealer, Sale)
25. [ ] Create ADO.NET data access classes
26. [ ] Create API controllers with CRUD endpoints
27. [ ] Implement Sales filter endpoint for third-party access
28. [ ] Configure CORS for frontend
29. [ ] Test all endpoints with Postman/curl

### Phase 7: Frontend - Core Setup (PENDING)
30. [ ] Create wwwroot folder structure
31. [ ] Create index.html with Bootstrap layout
32. [ ] Create navigation component
33. [ ] Create api.js service layer
34. [ ] Create utils.js helper functions

### Phase 8: Frontend - Entity Pages (PENDING)
35. [ ] Create cars.html and cars.js
36. [ ] Create customers.html and customers.js
37. [ ] Create dealers.html and dealers.js
38. [ ] Create sales.html and sales.js
39. [ ] Implement all CRUD operations
40. [ ] Add form validation
41. [ ] Add toast notifications

### Phase 9: Testing & Polish (PENDING)
42. [ ] Test all CRUD operations
43. [ ] Test responsive design
44. [ ] Add loading spinners
45. [ ] Handle edge cases
46. [ ] Final UI polish

---

## 11. Design Decisions (Confirmed)

| Decision | Choice | Notes |
|----------|--------|-------|
| Users Table | ❌ Not needed | No authentication at database level |
| Additional Car Details | ❌ Not needed | Keep Cars table simple |
| Audit Scope | ✅ Sales only | Only track sales transactions |
| Delete Strategy | ✅ Soft Delete | IsActive flag on all main tables |
| Frontend Framework | ❌ None | Vanilla JS only (no React/Vue/Angular) |
| CSS Framework | ✅ Bootstrap 5 | Responsive, component library |
| Authentication | ❌ None | Not required for this version |
| Third-Party API | ✅ Read-only | JSON response, filter support |
| API Authentication | ❌ None | Open access for third parties |

---

## 12. Open Questions

1. **Reporting**: What reports will be needed? (Sales by dealer, inventory levels, etc.)
2. **Print functionality**: Should sales receipts be printable?
3. **Export**: Should data be exportable to CSV/Excel?

---

## 13. File Reference

| File | Description |
|------|-------------|
| `Claude.md` | AI assistant guidance for this repository |
| `Plan.md` | This file - project architecture plan |
| `Database/01_CreateDatabase.sql` | Database and table creation |
| `Database/02_SampleData.sql` | Sample data insertion |
| `Database/03_AuditTriggers.sql` | Sales audit triggers |
| `Database/04_ViewsAndQueries.sql` | Useful views and queries |

---

*Document Version: 2.0*  
*Created: January 22, 2026*  
*Last Updated: January 22, 2026*
