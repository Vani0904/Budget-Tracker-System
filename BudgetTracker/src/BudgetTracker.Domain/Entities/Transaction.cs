using BudgetTracker.Domain.Enums;

namespace BudgetTracker.Domain;

public class Transaction
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid UserId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public TransactionType Type { get; private set; }
    public int? CategoryId { get; private set; }
    public DateOnly TransactionDate { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public Category? Category { get; private set; }

    public Transaction(
        Guid userId,
        string title,
        decimal amount,
        TransactionType type,
        DateOnly transactionDate,
        int? categoryId)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException(
                "An owner ID is required",
                nameof(userId));
        }

        ValidateDetails(title, amount, type, categoryId);

        Id = Guid.NewGuid();
        UserId = userId;
        Title = title.Trim();
        Amount = amount;
        Type = type;
        TransactionDate = transactionDate;
        CategoryId = categoryId;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string title,
        decimal amount,
        TransactionType type,
        DateOnly transactionDate,
        int? categoryId)
    {

        ValidateDetails(title, amount, type, categoryId);

        // Clear a previously loaded category if its ID changes.
        if (CategoryId != categoryId)
        {
            Category = null;
        }

        Title = title.Trim();
        Amount = amount;
        Type = type;
        TransactionDate = transactionDate;
        CategoryId = categoryId;
    }

    private static void ValidateDetails(
        string title,
        decimal amount,
        TransactionType type,
        int? categoryId)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(
                "Title must contain text.",
                nameof(title));
        }

        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                "Amount must be greater than zero.");
        }

        if (decimal.Round(amount, 2) != amount)
        {
            throw new ArgumentException(
                "Amount must not contain fractions of a penny.",
                nameof(amount));
        }

        if (type != TransactionType.Income &&
            type != TransactionType.Expense)
        {
            throw new ArgumentOutOfRangeException(
                nameof(type),
                "Transaction type must be Income or Expense.");
        }

        if (categoryId.HasValue && categoryId.Value <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(categoryId),
                "Category Id must be greater than zero.");
        }

        if (type == TransactionType.Expense &&
            !categoryId.HasValue)
        {
            throw new ArgumentException(
                "An expense requires a category.",
                nameof(categoryId));
        }

        if (type == TransactionType.Income &&
            categoryId.HasValue)
        {
            throw new ArgumentException(
                "Income must not have an expense category.",
                nameof(categoryId));
        }
    }
}