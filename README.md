# Recreation Facility Asset & Operations Management Platform

A full-stack web app for tracking recreation-facility equipment (pumps, HVAC
units, fitness gear, playground structures, ice equipment...), the
inspections performed on it, and the work orders raised to fix or maintain
it. Built with **C# / ASP.NET Core Web API**, **SQL Server**, and a
**plain HTML/CSS/JavaScript + Bootstrap** frontend.

This README explains the project from the ground up, assuming you're new to
web development. Read it top to bottom once, then use it as a reference.

---

## 1. What's actually in this project

```
RecreationFacilityPlatform/
├── backend/
│   └── RecreationFacilityPlatform.Api/     ← the ASP.NET Core Web API
│       ├── Models/                          entity classes (what a row looks like)
│       ├── Data/AppDbContext.cs              the bridge between C# and SQL
│       ├── DTOs/                             shapes of data sent to/from the browser
│       ├── Controllers/                      the actual API endpoints (URLs)
│       ├── Program.cs                        app startup / configuration
│       └── appsettings.json                  connection string & settings
├── database/
│   ├── schema.sql                            creates the database + tables
│   └── seed.sql                              inserts sample data to explore
└── frontend/
    ├── index.html / assets.html / inspections.html / workorders.html
    ├── css/styles.css
    └── js/ (api.js, dashboard.js, assets.js, inspections.js, workorders.js)
```

Three layers, three jobs:

1. **Database (SQL Server)** — stores the data permanently in tables.
2. **Backend (ASP.NET Core Web API)** — the only thing allowed to talk to
   the database. It exposes URLs like `GET /api/assets` that return JSON.
3. **Frontend (HTML/JS)** — runs in the browser, calls those URLs with
   `fetch()`, and draws the results as tables, forms, and cards. It never
   touches the database directly.

This separation is exactly what your resume describes: C#/.NET + SQL on the
backend, JavaScript/HTML/CSS/Bootstrap on the frontend, connected by REST
APIs.

---

## 2. The data model (what the schema tracks)

| Table | What it represents |
|---|---|
| `Locations` | A physical facility — a pool, gym, arena, park |
| `AssetCategories` | A type of equipment — HVAC, Pool Equipment, Fitness Equipment... |
| `Assets` | One physical item: an asset tag (like `HVAC-0007`), its category, its location, purchase/warranty info, and its current status (`Active`, `InRepair`, `Retired`, `Disposed`) |
| `Inspections` | A completed inspection of one asset: who did it, when, the type (`Routine`/`Safety`/`PostRepair`), and the overall result (`Pass`/`Fail`/`NeedsAttention`) |
| `InspectionChecklistItems` | The individual pass/fail line items inside one inspection (e.g. "Check for visible corrosion") |
| `WorkOrders` | A repair/maintenance task tied to an asset, with a priority, status, assignee, and cost tracking. Can optionally link back to the inspection that triggered it |

`database/schema.sql` contains the exact `CREATE TABLE` statements, with
foreign keys connecting them (an Asset belongs to one Category and one
Location; an Inspection belongs to one Asset; a Work Order belongs to one
Asset and optionally one Inspection).

---

## 3. How a request flows through the app (the important part)

Say a field inspector opens **Inspections → New Inspection**, fills out the
form, and clicks **Save Inspection**. Here's exactly what happens, layer by
layer:

1. **Frontend (`inspections.js`)** collects the form fields into a plain
   JavaScript object and calls `Api.createInspection(dto)`.
2. **`api.js`** turns that into an HTTP request: `POST /api/inspections`
   with the object as JSON in the body.
3. **`InspectionsController.cs`** (backend) receives the request. ASP.NET
   Core automatically converts the incoming JSON into an `InspectionCreateDto`
   C# object.
4. The controller validates it (does the asset exist? is the result one of
   the allowed values?), builds an `Inspection` entity (plus its checklist
   items), and hands it to `AppDbContext`.
5. **`AppDbContext`** (Entity Framework Core) translates that C# object into
   the actual `INSERT` SQL statements and sends them to SQL Server.
6. If the result was `Fail` or `NeedsAttention` and the inspector checked the
   auto-work-order box, the controller **also** creates a linked `WorkOrder`
   row in the same request — this is a business rule living in the backend,
   not the frontend, which is exactly where rules like that belong.
7. The controller maps the saved entity back into an `InspectionReadDto` and
   returns it as JSON.
8. The frontend shows a success toast and refreshes the table.

Every other action in the app (adding an asset, moving a work order to
"Completed", filtering the asset list) follows this same round trip:
**HTML form → JS → fetch → Controller → DbContext → SQL Server → JSON →
JS renders it.** Once this pattern clicks for one flow, the rest of the app
reads the same way.

---

## 4. Why the code is organized this way

- **Models** (`Models/Asset.cs`, etc.) are the plain C# shape of one
  database row. They know nothing about HTTP or JSON.
- **DTOs** ("Data Transfer Objects", `DTOs/AssetDtos.cs`, etc.) are the
  shape of data going *over the wire*. We never send a `Model` directly to
  the browser — DTOs let us control exactly what's exposed (e.g. we send
  `categoryName` as a string instead of making the frontend look it up) and
  avoid circular-reference errors (an Asset references its WorkOrders,
  which reference their Asset, forever).
- **`AppDbContext`** is the only class that knows how to turn C# objects
  into SQL. Nothing else in the backend writes raw SQL.
- **Controllers** are the URLs. Each `[HttpGet]`/`[HttpPost]`/etc. method is
  one endpoint. They're intentionally "thin" — validate input, ask the
  DbContext to do the work, shape the response.
- **`Program.cs`** wires everything together at startup: registers the
  database connection, turns on Swagger (a page that lets you test the API
  without a frontend), and turns on CORS (which is what lets the frontend,
  running on a different port, actually call the API from the browser).

---

## 5. Running it yourself

### Prerequisites
- **Visual Studio 2022** (Community edition is free) with the
  **ASP.NET and web development** workload installed.
- **SQL Server** — either SQL Server Express (free) or SQL Server
  Developer Edition, or you can point this at an existing instance you have.
- A modern browser (Chrome, Edge, Firefox).

### Step 1 — Create the database
1. Open **SQL Server Management Studio** (SSMS) — or Azure Data Studio —
   and connect to your local SQL Server instance.
2. Open `database/schema.sql` and run it (it creates the
   `RecreationFacilityDb` database and all tables).
3. Open `database/seed.sql` and run it (it inserts sample locations,
   categories, assets, inspections, and work orders so the app isn't empty
   the first time you open it).

### Step 2 — Run the backend API
1. Open `backend/RecreationFacilityPlatform.Api` as a folder/project in
   Visual Studio (double-click the `.csproj` file, or **File → Open →
   Project/Solution**).
2. Visual Studio will restore the NuGet packages automatically (this needs
   internet access the first time).
3. Open `appsettings.json` and check the `ConnectionStrings:DefaultConnection`
   value matches your SQL Server instance name. The default assumes a local
   `SQLEXPRESS` instance with Windows Authentication:
   ```
   Server=localhost\SQLEXPRESS;Database=RecreationFacilityDb;Trusted_Connection=True;TrustServerCertificate=True;
   ```
   If your SQL Server has a different name, or you use SQL login
   authentication, update this line accordingly.
4. Press **F5** (or the green "play" button) to run. Your browser should
   open to the **Swagger UI** at `https://localhost:7101/swagger`, where you
   can see and try every API endpoint directly.
5. **Note the port number** shown in the address bar (e.g. `7101`). You'll
   need it in the next step if it differs from the default.

### Step 3 — Run the frontend
The frontend is plain static HTML/CSS/JS, so it doesn't need building or
compiling — just a simple local web server (opening the file directly with
`file://` will hit browser security restrictions on `fetch`).

Easiest options:
- **VS Code + "Live Server" extension**: right-click `frontend/index.html`
  → "Open with Live Server". It'll serve on `http://127.0.0.1:5500` by
  default, which is already whitelisted in `appsettings.json`'s CORS config.
- **Python** (if installed): `cd frontend && python -m http.server 5500`,
  then open `http://localhost:5500`.

If the backend is running on a different port than `7101`, update the one
line at the top of `frontend/js/api.js`:
```js
const API_BASE_URL = "https://localhost:7101/api";
```

### Step 4 — Explore
Open the frontend in your browser. You should see:
- **Dashboard** — fleet-wide stats and anything needing attention.
- **Assets** — the full inventory, with search/filter and an add/edit form.
  Click any row to see its detail (info, recent inspections, recent work
  orders).
- **Inspections** — log a new inspection with a dynamic checklist; failing
  or "needs attention" results can auto-create a work order.
- **Work Orders** — a status board (Open / In Progress / On Hold /
  Completed) with a dropdown on each card to move it along.

---

## 6. Common issues

| Symptom | Likely cause |
|---|---|
| Frontend shows "Failed to load" / network errors | Backend isn't running, or the port in `api.js` doesn't match Visual Studio's actual port |
| `CORS policy` error in the browser console | The frontend's URL isn't in `appsettings.json → Cors:AllowedOrigins`. Add it and restart the backend |
| Certificate/HTTPS warning on first backend run | Run `dotnet dev-certs https --trust` once from a terminal in the backend folder, or click through Visual Studio's prompt to trust the local dev certificate |
| SQL error on startup | Double-check the connection string's server name matches your actual SQL Server instance name (Windows: check "SQL Server Configuration Manager" or your SSMS connection dialog) |

---

## 7. Ideas for extending this (matches the rest of your resume bullets)

- **Preventative maintenance scheduling** — a `MaintenanceSchedule` table
  driving recurring work orders automatically (e.g. "every 90 days").
- **Equipment lifecycle/depreciation** — use `PurchaseDate` +
  `ExpectedLifeYears` (already in the schema) to flag assets nearing
  end-of-life on the dashboard.
- **IoT/sensor integration** — a `SensorReadings` table and a background
  job that creates a work order automatically when a reading crosses a
  threshold.
- **Authentication & roles** — ASP.NET Core Identity, so inspectors and
  coordinators log in and only see what's relevant to their role.
- **Automated tests** — xUnit tests against the controllers, matching the
  "Unit Testing / Integration Testing" line on your resume.

Each of these is a natural "next feature" you could describe in an
interview as your own extension of this platform.
