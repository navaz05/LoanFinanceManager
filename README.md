# Loan Finance Manager

A Windows desktop application for managing clients, loan products, loan records, payment collections, and loan statements. The application is built with **C# Windows Forms** and uses **Microsoft SQL Server** for data storage.

## Features

- **Dashboard** — View the total number of clients and loan types, the overall loan amount, and the payment collection for the current day.
- **Client Management** — Add, update, view, and remove client records.
- **Loan Type Management** — Maintain loan categories with their interest rates and descriptions.
- **Loan Management** — Create loan records by selecting a client and loan type, entering the principal amount and repayment term, and calculating the monthly EMI.
- **EMI Calculation** — Calculate the monthly installment using the loan principal, annual interest rate, and loan term.
- **Payment Management** — Record payments against active loans and review payment history.
- **Loan Statements** — Generate a loan statement showing payment details and the resulting balance.

## Technology Stack

- **Language:** C#
- **Desktop UI:** Windows Forms
- **Framework:** .NET Framework 4.8
- **Database:** Microsoft SQL Server / SQL Server LocalDB
- **Data Access:** ADO.NET (`System.Data.SqlClient`)
- **IDE:** Visual Studio

## Application Structure

The project separates its responsibilities into three main areas:

| Folder / File | Responsibility |
|---|---|
| `BLL/` | Business logic for clients, loan types, loans, payments, and reports |
| `DAL/` | SQL Server data-access operations |
| `*Form.cs` | Windows Forms screens and user interactions |
| `DashboardForm.cs` | Main dashboard and navigation |
| `Program.cs` | Application entry point |
| `SQLQuery3.sql` | Database table definitions and sample records |
| `LoanFinanceManager.sln` | Visual Studio solution |

The application follows a **three-layer structure**:

1. **Presentation Layer** — Windows Forms screens collect input and display records.
2. **Business Logic Layer (BLL)** — Applies application operations, including EMI calculation and report generation.
3. **Data Access Layer (DAL)** — Executes database queries and commands through ADO.NET.

## Database Setup

The project uses four related tables:

- `Clients` — Stores client details and document/photo file paths.
- `LoanTypes` — Stores loan categories, interest rates, and descriptions.
- `Loans` — Stores loan details, including principal, interest rate, term, monthly installment, disbursement date, and status.
- `Payments` — Stores payment dates and amounts linked to loans.

### Setup steps

1. Install **Visual Studio** with the .NET desktop development workload.
2. Install or enable **SQL Server LocalDB** (or configure a compatible SQL Server instance).
3. Open SQL Server Management Studio (SSMS) or another SQL query tool.
4. Create a database for the application.
5. Execute the table creation and sample-data script in `SQLQuery3.sql`.
6. Open `DAL/SqlConfiguration.cs`.
7. Update the `connectionString` to point to your SQL Server instance and the database you created. The connection string currently contains a machine-specific LocalDB MDF file path, so it must be changed for your environment.
8. Open `LoanFinanceManager.sln` in Visual Studio.
9. Build the solution and run the project.

## Configuration

The database connection is configured in:

```text
DAL/SqlConfiguration.cs
```

Update the connection string before running the application. For example, when using a database already attached to LocalDB, configure the server and database name to match your local setup.

Do not commit personal machine paths, credentials, or production connection details to a public repository.

## EMI Calculation

The application calculates the monthly installment from the loan principal, annual interest rate, and repayment term in months. The calculated EMI is displayed in the loan form before the loan record is saved.

## Notes

- This is a Windows desktop application targeting **.NET Framework 4.8**.
- A SQL Server database must be available and correctly configured before using the application.
- The repository includes SQL scripts for creating the required tables and inserting sample client and loan-type records.
- The project does not include a separate web application or mobile application.

## License

No license file is included in this repository. All rights are reserved by the repository owner unless a license is added.
