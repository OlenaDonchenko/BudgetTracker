# BudgetTracker

## Project Overview

BudgetTracker is a console-based budget management application developed in C# using .NET.

The application allows users to manage their personal finances by recording income and expenses, deleting transactions, and generating financial reports for selected date ranges.

All transactions are stored in JSON files, while important application events are recorded in a log file.

## Flowchart

```mermaid
flowchart TD
    A([Start]) --> B[Initialize data and logs folders]
    B --> C[Create StorageService]
    C --> D[Create TransactionService]
    D --> E[Create LoggerService]
    E --> F[Display Menu]

    F --> G{User Choice}

    G -->|1| H[Add Transaction]
    H --> I[Validate Type, Description and Amount]
    I --> J[Generate Guid and Timestamp]
    J --> K[Save Transaction to JSON]
    K --> L[Raise TransactionAdded Event]
    L --> M[Logger writes to log file]
    M --> F

    G -->|2| N[Delete Transaction]
    N --> O[Search JSON files by Guid]
    O --> P[Update JSON file]
    P --> F

    G -->|3| Q[View Reports]
    Q --> R[Select Date Range]
    R --> S[Load Transactions]
    S --> T[Filter by Income or Expense]
    T --> U[Calculate Income, Expenses and Balance]
    U --> V[Display Report]
    V --> F

    G -->|4| W([Exit])
    G -->|Other| X[Show Error Message]
    X --> F
```

## Features

- Add income and expense transactions.
- Validate transaction types and amounts.
- Generate unique transaction IDs using `Guid`.
- Automatically record transaction timestamps.
- Store transactions in daily JSON files.
- Delete transactions by their unique ID.
- Generate financial reports for selected date ranges.
- Filter transactions by type: All, Income, or Expense.
- Calculate total income, total expenses, and balance.
- Log transaction events using C# events and delegates.
- Handle invalid user input and file operations.

## Project Structure

```text
BudgetTracker/
│
├── Models/
│   ├── Transaction.cs
│   └── TransactionType.cs
│
├── Events/
│   └── TransactionAddedEventArgs.cs
│
├── Services/
│   ├── StorageService.cs
│   ├── TransactionService.cs
│   └── LoggerService.cs
│
├── data/
│   └── yyyy-MM-dd.json
│
├── logs/
│   └── transactions.log
│
├── Program.cs
├── BudgetTracker.csproj
└── README.md
```

## Installation and Setup

### Requirements

- .NET SDK
- Visual Studio Code (recommended)

### Clone the Repository

```bash
git clone https://github.com/OlenaDonchenko/BudgetTracker.git
```

### Navigate to the Project Directory

```bash
cd BudgetTracker
```

### Restore Dependencies

```bash
dotnet restore
```

### Build the Project

```bash
dotnet build
```

### Run the Application

```bash
dotnet run
```

## Application Menu

After starting the application, the following menu is displayed:

```text
================================
       BUDGET TRACKER
================================

1. Add transaction
2. Delete transaction
3. View reports
4. Exit

Choose an option:
```

### 1. Add Transaction

Allows the user to create a new financial transaction.

The application asks for:

- Transaction type (`Income` or `Expense`).
- Transaction description.
- Transaction amount.

The application validates the input, generates a unique ID and timestamp, and saves the transaction in a JSON file.

### 2. Delete Transaction

Allows the user to delete an existing transaction by entering its unique `Guid`.

The application searches through the stored JSON files and removes the matching transaction.

### 3. View Reports

Allows the user to generate a financial report for a selected date range.

The user enters:

- Start date (`yyyy-MM-dd`).
- End date (`yyyy-MM-dd`).

The application provides three filtering options:

- All — displays all transactions.
- Income — displays income transactions only.
- Expense — displays expense transactions only.

The report includes:

- Total income.
- Total expenses.
- Balance.

### 4. Exit

Closes the application.

## Data Storage

Transactions are stored in separate JSON files based on their dates.

Each file follows this naming convention:

```text
data/yyyy-MM-dd.json
```

Example transaction:

```json
{
  "Id": "00000000-0000-0000-0000-000000000001",
  "Timestamp": "2026-12-02T10:30:00+01:00",
  "Type": "Income",
  "Description": "Monthly salary",
  "Amount": 2500.0
}
```

The application automatically creates the `data` and `logs` directories when needed.

## Logging

The application uses an event-driven logging mechanism.

When a new transaction is added, the `TransactionAdded` event is raised.

`LoggerService` subscribes to this event and records transaction information in:

```text
logs/transactions.log
```

## Architecture

The project follows a service-based structure:

- **Program** — handles the console menu and user interaction.
- **Transaction** — represents a financial transaction.
- **TransactionType** — defines transaction types.
- **StorageService** — handles JSON file operations.
- **TransactionService** — manages transaction business logic.
- **TransactionAddedEventArgs** — carries transaction event data.
- **LoggerService** — records transaction events.

## UML Diagrams

### Application Workflow

```mermaid

flowchart TD
    A([Start]) --> B[Initialize folders]
    B --> C[Create Services]
    C --> D[Display Menu]
    D --> E{User Choice}

    E -->|1| F[Add Transaction]
    E -->|2| G[Delete Transaction]
    E -->|3| H[View Reports]
    E -->|4| I([Exit])
    E -->|Invalid choice| J[Display Error Message]

    F --> D
    G --> D
    H --> D
    J --> D

```

## Author

Developed as a C# and .NET software engineering project.
