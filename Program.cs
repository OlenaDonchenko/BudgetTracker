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

