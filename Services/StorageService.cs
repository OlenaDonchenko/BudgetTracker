using BudgetTracker.Models;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Globalization;

namespace BudgetTracker.Services;

public class StorageService
{
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        Converters = { new JsonStringEnumConverter() }
    };
    private readonly string _dataDirectory;

    public StorageService(string dataDirectory)
    {
        _dataDirectory = dataDirectory;

        Directory.CreateDirectory(_dataDirectory);
    }


    public void SaveTransaction(Transaction transaction)
    {
        string fileName = transaction.Timestamp.ToString("yyyy-MM-dd") + ".json";
        string filePath = Path.Combine(_dataDirectory, fileName);

        List<Transaction> transactions;

        try
        {
            transactions = File.Exists(filePath)
                ? JsonSerializer.Deserialize<List<Transaction>>(
                    File.ReadAllText(filePath),
                    _jsonOptions
                  ) ?? new List<Transaction>()
                : new List<Transaction>();
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException(
                $"Invalid JSON in file: {Path.GetFileName(filePath)}",
                ex
            );
        }

        transactions.Add(transaction);

        string json = JsonSerializer.Serialize(transactions, _jsonOptions);

        File.WriteAllText(filePath, json);
    }




    public List<Transaction> LoadTransactions(DateOnly from, DateOnly to)
    {
        return Directory.GetFiles(_dataDirectory, "*.json")
            .Where(file =>
            {
                string fileName = Path.GetFileNameWithoutExtension(file);

                return DateOnly.TryParseExact(
                    fileName,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateOnly date)
                    && date >= from
                    && date <= to;
            })
            .SelectMany(file =>
            {
                try
                {
                    return JsonSerializer.Deserialize<List<Transaction>>(
                        File.ReadAllText(file),
                        _jsonOptions
                    ) ?? new List<Transaction>();
                }
                catch (JsonException ex)
                {
                    throw new InvalidDataException(
                        $"Invalid JSON in file: {Path.GetFileName(file)}",
                        ex
                    );
                }
            })
            .ToList();
    }




    public bool DeleteTransaction(Guid id)
    {
        foreach (string file in Directory.GetFiles(_dataDirectory, "*.json"))
        {
            string json = File.ReadAllText(file);

            List<Transaction> transactions;

            try
            {
                transactions =
                    JsonSerializer.Deserialize<List<Transaction>>(json, _jsonOptions)
                    ?? new List<Transaction>();
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException(
                    $"Invalid JSON in file: {Path.GetFileName(file)}",
                    ex
                );
            }

            int removedCount = transactions.RemoveAll(t => t.Id == id);

            if (removedCount > 0)
            {
                string updatedJson =
                    JsonSerializer.Serialize(transactions, _jsonOptions);

                File.WriteAllText(file, updatedJson);

                return true;
            }
        }

        return false;
    }
}
