using BudgetTracker.Domain;
using BudgetTracker.Domain.Enums;

Guid userId = Guid.NewGuid();

var transaction = new Transaction(
    userId: userId,
    title: "  Weekly groceries  ",
    amount: 32.50m,
    type: TransactionType.Expense,
    transactionDate: new DateOnly(2026, 11, 24),
    categoryId: 1);

Console.WriteLine(transaction.Title);  // Weekly groceries
Console.WriteLine(transaction.Amount); // 32.50

transaction.UpdateDetails(
    title: "Weekly groceries",
    amount: 35.75m,
    type: TransactionType.Expense,
    transactionDate: new DateOnly(2026,11, 24),
    categoryId: 1);   

Console.WriteLine(transaction.Title);  // Weekly groceries
Console.WriteLine(transaction.Amount); // 32.75