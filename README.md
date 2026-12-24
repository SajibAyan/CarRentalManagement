# On The Go — Car Rental Management System

**OOP2 Final Project** · C# WinForms (.NET 8) + Microsoft SQL Server

| | |
|---|---|
| **Student** | MD Sajibul Islam |
| **Student ID** | 24-59636-3 |
| **Section** | L |
| **Group No** | 00 |
| **Faculty** | Dr. Md. Iftekharul Mobin |

On The Go replaces a paper car-rental register with one desktop app and one SQL Server
database. A customer calls a ride from a map of Dhaka. A driver sees only the rides that are
on the road now. A Super Admin sees every ride, every login and the money collected.

---

## Project report

- [Full project report (PDF)](docs/Project_Report.pdf) — Chapters 1 to 8, 28 pages
- [Editable report (DOCX)](OOP2-Project-Report-On-The-Go.docx)
- [UI navigation flowchart](On-The-Go-UI-Navigation-Flowchart.png)
- [Entity–relationship diagram](tools/er-diagram.png)

---

## Features

- **Three roles, three pages.** The login reads the role from the `Users` table and opens the
  right page: Super Admin, Admin (driver) or Customer.
- **One-click login and self sign-up.** The login page has *Remember me* and a *Create account* link.
- **Call a Ride (customer).** Type **From** and **To** in Dhaka. The map pins, the route and the
  fare follow your two places. Press **CALL RIDE**. After 10 seconds a box shows the car and the
  price. **Accept ride** saves the ride and the payment.
- **Full CRUD with search.** Users, cars, trips and payments each have Add, Edit and Delete
  windows with a search box.
- **Role data isolation.** An Admin sees only **Ongoing Rides** (no money, no other module).
  A Customer sees only their own page. `Data/Session.cs` blocks every other page.
- **Money rule.** The Super Admin sees Total Rides, Total Money, App Commission (25%) and
  On Trip Now. `Data/Money.cs` keeps the 75 / 25 split in two constants.
- **SQL Server rules.** Foreign keys and `CHECK` constraints block bad rows: duplicate email or
  plate, bad role, negative amount, a trip that ends before it starts.
- **Passwords are hashed.** SHA-256 hex in SQL and in C#. The plain password is never stored.
- **Clickable Design view.** Open a form in Visual Studio Design view. One click selects a part.
  A double-click opens its code.

---

## Demo logins

| Role | Email | Password |
|---|---|---|
| Super Admin | `sajib@gmail.com` | `admin123` |
| Super Admin | `nafisa@gmail.com` | `admin123` |
| Admin (driver) | `rafiq@gmail.com` | `admin123` |
| Admin (driver) | `mehedi@gmail.com` | `admin123` |
| Customer | `nusrat@gmail.com` | `cust1234` |

Only `sajib@gmail.com` and `nafisa@gmail.com` are Super Admin.

---

## How to run

**Needed:** Visual Studio 2022 or newer with the *.NET desktop development* workload,
.NET SDK 8.0 or newer, SQL Server Express (or Developer) and SSMS.

1. Unzip the project folder. Double-click **`CarRentalManagement.sln`**.
2. Visual Studio restores the NuGet packages (`Microsoft.Data.SqlClient`,
   `System.Configuration.ConfigurationManager`).
3. Open **SSMS** → connect to `(local)\SQLEXPRESS` with Windows Authentication →
   **File → Open → File** → pick **`database.sql`** → press **F5**.
   It creates `CarRentalDB` with 4 tables, the `vw_TripSummary` view and demo data.
4. Press **Ctrl + Shift + B** to build, then **F5** to run.

The connection string is in one place: **`CarRentalManagement/App.config`**.
Change `Data Source` to your server name. `Data/Db.cs` also tries the common local instance
names by itself, so most PCs need no edit.

---

## Database

Database name: **`CarRentalDB`**

| Table | Holds |
|---|---|
| `Users` | every login: name, email, mobile, hashed password, role, active flag |
| `Cars` | the fleet: plate, make, model, year, category, seats, daily rate, status |
| `Trips` | one booking: customer, car, driver, pickup, drop, dates, amount, status |
| `Payments` | the money for a trip: amount, method, status, paid date, reference |
| `vw_TripSummary` (view) | one joined row per trip: customer, car, route, days, payment status |

Trip status goes through six states: `Requested` → `Assigned` → `Ongoing` → `Completed`,
plus `Cancelled` and `Rejected`. The `CHECK` constraint allows only these six.

---

## Project structure

```
CarRentalManagement.sln
database.sql                     run this in SSMS first
README.md
docs/Project_Report.pdf          the full report
On-The-Go-UI-Navigation-Flowchart.png
CarRentalManagement/
    CarRentalManagement.csproj
    App.config                   the connection string lives here
    Program.cs
    Data/
        Db.cs                    SQL connection and query helpers
        Account.cs  Accounts.cs  login model and small seed fallback
        Users.cs                 sign in, add, update, delete users
        Car.cs  Cars.cs          car model and CRUD
        Trip.cs  Trips.cs        trip model, CRUD and status
        Money.cs  Payments.cs    payment model, CRUD and 75 / 25 split
        Reports.cs               SUM and COUNT for the dashboard cards
        Session.cs               signed-in person and page access checks
        Remember.cs              Remember me file
        Schema.cs                builds a missing database by itself
    Forms/
        LoginForm.cs             login page
        RegisterForm.cs          Create account window
        CustomerForm.cs          Call a Ride page
        RideOfferForm.cs         "Your ride is here" box
        DashboardForm.cs         Super Admin and Admin pages
        DriversForm.cs           Find a Driver window
        ManageForm.cs            list + Add / Edit / Delete window
        FieldForm.cs             small form that asks for field values
        Modules.cs               what each window manages
        DesignSupport.cs         demo values for Design view only
    UI/
        Theme.cs  Ext.cs         colours, fonts, drawing helpers
        LoginScreen.cs           painted login page
        DashboardScreen.cs       painted dashboard
        RideScreen.cs            painted Call a Ride page
        FieldTextBox.cs  MascotCar.cs  PartHotspot.cs
        Resources/map.jpg        map of Dhaka
tools/
    er-diagram.png               Figure 4.1 in the report
```

---

## Build from the terminal

```bash
dotnet restore
dotnet build
dotnet run --project CarRentalManagement
```

---

## Common errors

| Message | Fix |
|---|---|
| `A network-related or instance-specific error` | SQL Server service is stopped, or `Data Source` is wrong. Start *SQL Server (SQLEXPRESS)* in `services.msc` and check the name in SSMS. |
| `Cannot open database "CarRentalDB"` | Run `database.sql` in SSMS. The app can also create a missing database by itself. |
| `The certificate chain was issued by an authority that is not trusted` | Keep `TrustServerCertificate=True;Encrypt=False;` in `App.config`. |
| `Login failed for user` | Use Windows Authentication, or add `User ID=sa;Password=...` to the connection string. |
| Yellow "not compatible" bar in Visual Studio | Project → Properties → Application → Target framework → .NET 8.0 or newer. |
| NuGet restore failed | Right-click the solution → **Restore NuGet Packages**. Needs internet the first time. |
