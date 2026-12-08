using BudgetTracker.Models;
using BudgetTracker.Services;

Directory.CreateDirectory("data");
Directory.CreateDirectory("logs");

StorageService storageService = new StorageService("data");

TransactionService transactionService =
    new TransactionService(storageService);

LoggerService loggerService =
    new LoggerService(transactionService);

Console.WriteLine("================================");
Console.WriteLine("       BUDGET TRACKER");
Console.WriteLine("================================");

bool running = true;

while (running)
{
    Console.WriteLine();
    Console.WriteLine("1. Add transaction");
    Console.WriteLine("2. Delete transaction");
    Console.WriteLine("3. View reports");
    Console.WriteLine("4. Exit");

    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            {
                Console.Write("Enter transaction type (Income/Expense): ");
                string? typeInput = Console.ReadLine();

                if (!Enum.TryParse<TransactionType>(
                    typeInput,
                    true,
                    out TransactionType type) || !Enum.IsDefined(typeof(TransactionType), type))
                {
                    Console.WriteLine("Invalid transaction type.");
                    break;
                }

                Console.Write("Enter description: ");
                string? description = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(description))
                {
                    Console.WriteLine("Description cannot be empty.");
                    break;
                }

                decimal amount;

                while (true)
                {
                    Console.Write("Enter amount: ");
                    string? amountInput = Console.ReadLine();

                    if (decimal.TryParse(amountInput, out amount) && amount > 0)
                    {
                        break;
                    }

                    Console.WriteLine("Please enter a valid positive amount.");
                }

                try
                {
                    Transaction transaction = transactionService.AddTransaction(
                        type,
                        description,
                        amount
                    );

                    Console.WriteLine("Transaction added successfully!");
                    Console.WriteLine($"ID: {transaction.Id}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }

                break;
            }

        case "2":
            {
                Console.Write("Enter transaction ID: ");
                string? idInput = Console.ReadLine();

                if (!Guid.TryParse(idInput, out Guid id))
                {
                    Console.WriteLine("Invalid transaction ID.");
                    break;
                }

                try
                {
                    bool deleted = transactionService.DeleteTransaction(id);

                    if (deleted)
                    {
                        Console.WriteLine("Transaction deleted successfully!");
                    }
                    else
                    {
                        Console.WriteLine("Transaction not found.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }

                break;
            }

        case "3":
            {
                DateOnly from;
                DateOnly to;

                while (true)
                {
                    Console.Write("Enter start date (yyyy-MM-dd): ");
                    string? fromInput = Console.ReadLine();

                    if (DateOnly.TryParseExact(
                        fromInput,
                        "yyyy-MM-dd",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out from))
                    {
                        break;
                    }

                    Console.WriteLine("Invalid date. Try again.");
                }

                while (true)
                {
                    Console.Write("Enter end date (yyyy-MM-dd): ");
                    string? toInput = Console.ReadLine();

                    if (DateOnly.TryParseExact(
                        toInput,
                        "yyyy-MM-dd",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out to))
                    {
                        if (to >= from)
                        {
                            break;
                        }
                    }

                    Console.WriteLine("Invalid date or end date is earlier than start date.");
                }

                try
                {
                    List<Transaction> transactions =
                        transactionService.GetTransactions(from, to);

                    Console.WriteLine("\nFilter transactions:");
                    Console.WriteLine("1. All");
                    Console.WriteLine("2. Income");
                    Console.WriteLine("3. Expense");
                    Console.Write("Choose filter: ");

                    string? filterChoice = Console.ReadLine();

                    IEnumerable<Transaction> filteredTransactions = transactions;

                    switch (filterChoice)
                    {
                        case "2":
                            filteredTransactions = transactions
                                .Where(t => t.Type == TransactionType.Income);
                            break;

                        case "3":
                            filteredTransactions = transactions
                                .Where(t => t.Type == TransactionType.Expense);
                            break;

                        default:
                            filteredTransactions = transactions;
                            break;
                    }

                    Console.WriteLine("\n--- Transactions ---");

                    foreach (Transaction transaction in filteredTransactions)
                    {
                        Console.WriteLine(
                            $"{transaction.Timestamp:yyyy-MM-dd} | " +
                            $"{transaction.Type} | " +
                            $"{transaction.Description} | " +
                            $"{transaction.Amount:F2} | " +
                            $"{transaction.Id}"
                        );
                    }

                    decimal totalIncome = transactions
                        .Where(t => t.Type == TransactionType.Income)
                        .Sum(t => t.Amount);

                    decimal totalExpenses = transactions
                        .Where(t => t.Type == TransactionType.Expense)
                        .Sum(t => t.Amount);

                    decimal balance = totalIncome - totalExpenses;

                    Console.WriteLine("\n--- Summary ---");
                    Console.WriteLine($"Total income: {totalIncome:F2}");
                    Console.WriteLine($"Total expenses: {totalExpenses:F2}");
                    Console.WriteLine($"Balance: {balance:F2}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading report: {ex.Message}");
                }

                break;
            }

        case "4":
            running = false;
            Console.WriteLine("Goodbye!");
            break;

        default:
            Console.WriteLine("Invalid option. Try again.");
            break;
    }
}

