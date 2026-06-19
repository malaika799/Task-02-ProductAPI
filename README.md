# Task 2 — Product Management API
**Name:** Malaika Shehzadi
**Stack:** ASP.NET Core 8 Web API (C#) + Entity Framework Core + SQL Server
**Project:** DecodeLabs Full Stack Development — Industrial Training Kit (Project 2: Backend API Development)

This is a fully working REST API for managing Products, with:
- ✅ Add Product (`POST`)
- ✅ Product Detail / view single product (`GET by id`)
- ✅ Edit / Update Product (`PUT`)
- ✅ Delete Product (`DELETE`)
- ✅ List all Products (`GET`)

It includes input validation, proper HTTP status codes (200, 201, 204, 400, 404), Swagger UI for testing, and a SQL Server database via Entity Framework Core.

---

## 1. Requirements

- **Visual Studio 2022** (you already have this) — with the **"ASP.NET and web development"** workload installed.
  - To check: Open Visual Studio Installer → Modify → make sure "ASP.NET and web development" is ticked.
- **SQL Server** (Express, Developer, or full) + **SQL Server Management Studio (SSMS)** — you already have this.
- .NET 8 SDK (Visual Studio 2022 17.8+ installs this automatically. If not, download from https://dotnet.microsoft.com/download/dotnet/8.0)

---

## 2. Folder Structure

```
Task2_MalaikaShehzadi/
│
├── ProductAPI.sln                  ← Open THIS file in Visual Studio 2022
├── Database_Script.sql             ← Optional manual SQL script for SSMS
│
└── ProductAPI/
    ├── Controllers/
    │   └── ProductsController.cs   ← All 5 API endpoints (GET, GET/id, POST, PUT, DELETE)
    ├── Models/
    │   └── Product.cs              ← Product entity (maps to SQL table)
    ├── DTOs/
    │   └── ProductDtos.cs          ← Request shapes for Create/Update
    ├── Data/
    │   └── ApplicationDbContext.cs ← EF Core DB context + seed data
    ├── Migrations/                 ← EF Core migration that builds the DB table
    ├── Program.cs                  ← App startup (Swagger, CORS, DB config)
    ├── appsettings.json            ← ⚠️ Connection string lives here
    └── ProductAPI.csproj
```

---

## 3. Step-by-Step Setup

### Step 1 — Unzip and Open
1. Unzip the project anywhere (e.g. Desktop).
2. Double-click **`ProductAPI.sln`** — this opens the whole solution in Visual Studio 2022.
3. Visual Studio will automatically restore the NuGet packages (EF Core, Swagger). If it doesn't, right-click the **Solution** in Solution Explorer → **Restore NuGet Packages**.

### Step 2 — Set Up the Database Connection
1. Open **`ProductAPI/appsettings.json`**.
2. Find the `ConnectionStrings` section:
   ```json
   "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=ProductDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
   ```
3. **Check your SQL Server instance name** — open SSMS, look at the "Server name" you use to connect (top-left when you log in). Common values:
   - `localhost\SQLEXPRESS` (default for SQL Server Express) ✅ already set
   - `.` or `localhost` (default instance)
   - `YOUR-PC-NAME\SQLEXPRESS`
   - If you connect with a **SQL login** (username/password) instead of Windows Authentication, replace `Trusted_Connection=True` with:
     `User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;`

   Update the `Server=` part in `appsettings.json` to match what works in SSMS. You do **not** need to create the `ProductDB` database yourself — EF Core will create it for you in the next step.

### Step 3 — Create the Database Table (choose ONE option)

**Option A — Recommended: EF Core Migrations (auto-creates everything)**
1. In Visual Studio, go to **Tools → NuGet Package Manager → Package Manager Console**.
2. Make sure the dropdown at the top says **"Default project: ProductAPI"**.
3. Run:
   ```powershell
   Update-Database
   ```
4. This reads the migration in the `Migrations` folder and automatically creates the `ProductDB` database + `Products` table + 3 sample rows in SQL Server. Refresh "Databases" in SSMS and you'll see `ProductDB` appear.

**Option B — Manual: Run the SQL script yourself**
1. Open SSMS, connect to your server.
2. Open `Database_Script.sql` (included in this zip) in SSMS.
3. Click **Execute** (or press F5).
4. This creates `ProductDB`, the `Products` table, and inserts 3 sample products.
   *(If you use this option, skip `Update-Database` in Step 3A — both achieve the same result.)*

### Step 4 — Run the API
1. In Visual Studio, make sure the green ▶ Run button at the top shows **"http"** or **"https"** (not IIS Express — either works, but `https` is the default).
2. Press **F5** (or click ▶ Run).
3. Your browser will open automatically to the **Swagger UI** — a built-in test page for your API — at a URL like:
   `https://localhost:7080/`
4. You'll see all 5 endpoints listed under **Products**.

---

## 4. Testing the API (via Swagger UI)

Swagger UI opens automatically when you run the project. For each endpoint:
1. Click the endpoint to expand it.
2. Click **"Try it out"**.
3. Fill in any required fields (for POST/PUT, edit the JSON sample shown).
4. Click **"Execute"**.
5. Scroll down to see the response (status code + returned data).

| Action | Method | URL | Notes |
|---|---|---|---|
| **List all products** | GET | `/api/products` | Returns array of all products |
| **Get one product (detail)** | GET | `/api/products/{id}` | e.g. `/api/products/1` |
| **Add a new product** | POST | `/api/products` | Send JSON body (see below) |
| **Edit/update a product** | PUT | `/api/products/{id}` | Send full JSON body with updated values |
| **Delete a product** | DELETE | `/api/products/{id}` | Removes the product |

### Example: Add Product (POST) — Request Body
```json
{
  "name": "Gaming Headset",
  "description": "Over-ear headset with noise-cancelling mic",
  "price": 3500.00,
  "quantity": 25,
  "category": "Electronics"
}
```

### Example: Edit Product (PUT) — Request Body
```json
{
  "name": "Gaming Headset Pro",
  "description": "Updated: now with 7.1 surround sound",
  "price": 3999.00,
  "quantity": 20,
  "category": "Electronics",
  "isActive": true
}
```

You can also test with **Postman** instead of Swagger — same URLs, same JSON bodies, base URL is whatever Visual Studio shows in the console window when it runs (e.g. `https://localhost:7080`).

---

## 5. HTTP Status Codes Used (matches the training kit's slides)

| Code | Meaning | When it happens |
|---|---|---|
| 200 OK | Success | GET requests that find data |
| 201 Created | Resource created | Successful POST |
| 204 No Content | Success, nothing to return | Successful PUT or DELETE |
| 400 Bad Request | Validation failed | Missing/invalid fields (e.g. price = 0) |
| 404 Not Found | Resource doesn't exist | GET/PUT/DELETE with a non-existent id |

---

## 6. Validation Rules Implemented

- `Name` — required, max 150 characters
- `Price` — required, must be greater than 0
- `Quantity` — required, cannot be negative
- `Description`, `Category` — optional, max length enforced

If you submit invalid data, the API returns `400 Bad Request` with a clear error message per field — try it in Swagger by leaving "name" blank.

---

## 7. Troubleshooting

- **"Cannot open database ProductDB"** → Run `Update-Database` again, or check your connection string's `Server=` value matches SSMS.
- **"A network-related or instance-specific error..."** → Your SQL Server instance name in `appsettings.json` doesn't match. Open SSMS and copy the exact server name shown at login into `appsettings.json`.
- **Login failed for user** → You're using SQL auth not Windows auth. Update the connection string with `User Id=...;Password=...;` instead of `Trusted_Connection=True`.
- **Port already in use** → Stop any other running instance of the project, or change the port in `Properties/launchSettings.json`.
- **NuGet packages not restoring** → Right-click solution → "Restore NuGet Packages", make sure you have an internet connection.

---

## 8. What Each File Does (for your understanding / viva)

- **Product.cs** — defines what a "Product" looks like (the data model), maps directly to the SQL table.
- **ApplicationDbContext.cs** — the bridge between C# code and the SQL Server database (Entity Framework Core).
- **ProductsController.cs** — contains the actual API logic: the 5 endpoints (List, Detail, Add, Edit, Delete), following REST naming conventions (nouns for resources, HTTP verbs for actions) as covered in the training slides.
- **ProductDtos.cs** — separate "shapes" of data used for incoming requests (Create/Update), so users can't set fields like `ProductId` or `CreatedAt` directly — this is a security/validation best practice ("never trust the client").
- **Program.cs** — configures the whole app: connects EF Core to SQL Server, enables Swagger, enables CORS.
- **Migrations/** — auto-generated scripts that build your database schema in sync with `Product.cs`.

---

Good luck with your submission! 🚀
