using BudgetTracker.Domain;
using BudgetTracker.Domain.Enums;

using Xunit;

namespace BudgetTrakcer.Domain.Tests.Entities;

public class TransactionTests
{
    private static Transaction CreateValidExpense()
    {
        return new Transaction(
            userId: Guid.NewGuid(),
            title: "Weekly groceries",
            amount: 32.50m,
            type: TransactionType.Expense,
            transactionDate: new DateOnly(2026, 11, 24),
            categoryId: 1);
    }

    [Fact]
    public void UpdateDetails_AmountHasThreeDecimalPlaces_ThrowsAndKeepsOriginalValues()
    {
        // Arrange
        var transaction = CreateValidExpense();

        var originalId = transaction.Id;
        var originalUserId = transaction.UserId;
        var originalTitle = transaction.Title;
        var originalAmount = transaction.Amount;
        var originalType = transaction.Type;
        var originalDate = transaction.TransactionDate;
        var originalCategoryId = transaction.CategoryId;
        var originalCreatedAt = transaction.CreatedAt;

        // Act
        var exception = Assert.Throws<ArgumentException>(() =>
            transaction.UpdateDetails(
                title: "Changed title",
                amount: 32.5224m,
                type: TransactionType.Income,
                transactionDate: new DateOnly(2026, 12, 1),
                categoryId: null
            )
        );

        // Assert
        Assert.Equal("amount", exception.ParamName);

        Assert.Equal(originalId, transaction.Id);
        Assert.Equal(originalUserId, transaction.UserId);
        Assert.Equal(originalTitle, transaction.Title);
        Assert.Equal(originalAmount, transaction.Amount);
        Assert.Equal(originalType, transaction.Type);
        Assert.Equal(originalDate, transaction.TransactionDate);
        Assert.Equal(originalCategoryId, transaction.CategoryId);
        Assert.Equal(originalCreatedAt, transaction.CreatedAt);
    }
}