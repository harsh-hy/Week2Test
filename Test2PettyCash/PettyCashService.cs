using System;
using System.Collections.Generic;

namespace PettyCash
{
    public static class PettyCashService // Service class for petty cash operations
    {
        public static void Calculations(Ledger<IncomeTransaction> incomeLedger,Ledger<ExpenseTransaction> expenseLedger) // Method to perform calculations and generate final report
        {
            decimal totalIncome = incomeLedger.CalculateTotal(); // Calculate total income
            decimal totalExpense = expenseLedger.CalculateTotal(); // Calculate total expense
            decimal netBalance = totalIncome - totalExpense; // Calculate net balance
            Console.WriteLine("Final Summary");
            Console.WriteLine($"Total Income: ${totalIncome}");
            Console.WriteLine($"Total Expense: ${totalExpense}");
            Console.WriteLine($"Net Balance: ${netBalance}");
            Console.WriteLine("TRANSACTION DETAILS");
            List<Transaction> allTransactions = new List<Transaction>(); // List to store all transactions
            allTransactions.AddRange(incomeLedger.GetAll()); // Add income transactions
            allTransactions.AddRange(expenseLedger.GetAll()); // Add expense transactions
            foreach (Transaction t in allTransactions) // Print summary of each transaction
            {
                Console.WriteLine(t.GetSummary());
            }
        }
    }
}
