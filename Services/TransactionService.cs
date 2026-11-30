using BudgetTracker.Models;
using BudgetTracker.Events;

namespace BudgetTracker.Services;

public class TransactionService
{
    private readonly StorageService _storageService;

    public event EventHandler<TransactionAddedEventArgs>? TransactionAdded;

    public TransactionService(StorageService storageService)
    {
        _storageService = storageService;
    }

    public Transaction AddTransaction(
    TransactionType type,
    string description,
    decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero.");
        }

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            Timestamp = DateTimeOffset.Now,
            Type = type,
            Description = description,
            Amount = amount
        };

        _storageService.SaveTransaction(transaction);

        TransactionAdded?.Invoke(
            this,
            new TransactionAddedEventArgs(transaction)
        );

        return transaction;
    }

    public bool DeleteTransaction(Guid id)
    {
        return _storageService.DeleteTransaction(id);
    }

    public List<Transaction> GetTransactions(DateOnly from, DateOnly to)
    {
        return _storageService.LoadTransactions(from, to);
    }
}