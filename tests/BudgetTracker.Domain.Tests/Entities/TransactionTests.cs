using BudgetTracker.Domain;
using BudgetTracker.Domain.Enums;
using Microsoft.VisualBasic;
using Xunit;

namespace BudgetTracker.Domain.Tests.Entities;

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

    [Fact]
    public void Constructor_ValidExpense_CreatesTransaction()
    {
        var transaction = CreateValidExpense();

        Assert.NotEqual(Guid.Empty, transaction.Id);
        Assert.Equal("Weekly groceries", transaction.Title);
        Assert.Equal(32.50m, transaction.Amount);
        Assert.Equal(TransactionType.Expense, transaction.Type);
        Assert.Equal(1, transaction.CategoryId);
    }

    [Fact]
    public void Constructor_ValidIncomeWithoutCategory_CreatesTransaction()
    {
        var transaction = new Transaction(
            userId: Guid.NewGuid(),
            title: "October salary",
            amount: 1500m,
            type: TransactionType.Income,
            transactionDate: new DateOnly(2026, 11, 30),
            categoryId: null
        );

        Assert.Null(transaction.CategoryId);
    }

    [Fact]
    public void Constructor_TitleHasSurroundingSpaces_TrimsTitle()
    {
        var transaction = new Transaction(
            userId: Guid.NewGuid(),
            title: " Weekly Groceries ",
            amount: 32.50m,
            type: TransactionType.Expense,
            transactionDate: new DateOnly(2026, 12, 11),
            categoryId: 1
        );

        Assert.Equal("Weekly Groceries", transaction.Title);
    }

    [Fact]
    public void UpdateDetails_TrailingZeroAmount_IsAccepted()
    {
        var transaction = CreateValidExpense();

        transaction.UpdateDetails(
            title: "Weekly groceries",
            amount: 32.520m,
            type: TransactionType.Expense,
            transactionDate: new DateOnly(2026, 11, 24),
            categoryId: 1
        );

        Assert.Equal(32.52m, transaction.Amount);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public void Constructor_InvalidTitle_Throws(string? title)
    {
        var exception = Assert.ThrowsAny<ArgumentException>(() =>
            new Transaction(
                userId: Guid.NewGuid(),
                title: title!,
                amount: 32.50m,
                type: TransactionType.Expense,
                transactionDate: new DateOnly(2026, 11, 24),
                categoryId: 1
            )
        );

        Assert.Equal("title", exception.ParamName);
    }

}