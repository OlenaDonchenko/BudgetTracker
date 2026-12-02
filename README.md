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
