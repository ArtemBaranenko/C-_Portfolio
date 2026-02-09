# Portfolio_AB — Employee Management (MAUI + MySQL)

A simple **.NET MAUI** app for managing employees in a **MySQL** database.  
Supports listing, adding, editing, deleting and filtering employees, plus a small sales summary query.

## Features
- **Load all employees** (read from `employees` table)
- **Add employee** (with basic validation)
- **Select employee** from the list to auto-fill the form
- **Edit / Save changes** for selected employee
- **Delete** selected employee (with confirmation)
- **Search by name** (given and/or family name, partial match)
- **Filter by salary**
  - Show employees with salary **less than** a value
  - Show employees with salary **more than** a value
- **Load by branch** (filter employees by `branch_id`)
- **Total Sales** for an employee (SUM from `working_with`, grouped by client)

## Tech Stack
- **.NET MAUI** (UI: `MainPage.xaml`)
- **C#** (logic: `MainPage.xaml.cs`)
- **MySQL** + `MySqlConnector`
- Repository pattern: `EmployeeRepository`

## How to Run
1. **Clone the repo**
2. Open the solution in **Visual Studio** (or VS Code with MAUI setup).
3. Make sure you have a **MySQL server** running.
4. Configure the database connection in:
   - `Portfolio_AB/Data/Database.cs` (connection string)
5. Restore dependencies and run the MAUI project.

> The app uses `EmployeeRepository` which connects via the `Database` helper class.

## Database Dump (for quick testing)
This repository includes a **MySQL database dump** so you can quickly test the app with sample data.

1. Create an empty database in MySQL (example: `portfolio_ab`)
2. Import the dump:
   - Using MySQL Workbench: **Server → Data Import**
   - Or CLI:
     ```bash
     mysql -u YOUR_USER -p portfolio_ab < path/to/dump.sql
     ```
3. Update the connection string in `Database.cs` to match your local MySQL setup.

### Expected Tables
The code expects at least:
- `employees`
- `working_with` (used for the **Total Sales** feature)

## Usage (UI)
- Fill in fields (Given Name, Family Name, Salary, Branch Id, optional Supervisor Id)
- Use buttons:
  - **Add** — insert employee
  - **Remove** — delete selected employee
  - **Edit** — update selected employee with form values
  - **Search** — search by given/family name
  - **Load By Branches** — filter by Branch Id
  - **Load All** — reset list
  - **Show Less Than / Show More Than** — salary filters
  - **Total Sales** — shows total sales + per-client breakdown for the entered/selected employee

## Notes
- Required fields: **Given Name, Family Name, Gross Salary, Branch Id**
- Salary and IDs must be valid numbers (validated in the UI)

## License
Educational / portfolio project.
