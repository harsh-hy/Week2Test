namespace PettyCash
{
    /// <summary>
    /// This  Project is a Petty Cash Management System that tracks income and expenses.
    /// It uses a generic ledger to store transactions and generates a final report.
    /// The system is designed with extensibility in mind, allowing for future enhancements.
    /// It demonstrates the use of generics, inheritance, and interfaces in C#.  
    /// The main program initializes ledgers, adds transactions, and generates a report.
    /// Main program class for Petty Cash Management System
    /// </summary>
    class Program
    {
        static void Main()
        {
            Ledger<IncomeTransaction> incomeLedger = new Ledger<IncomeTransaction>(); // Create income ledger
            incomeLedger.AddEntry(new IncomeTransaction
            {
                Id = 1,
                Date = new DateTime(2026, 1, 7),
                Amount = 500,
                Source = "Deposit!!",
                Description = "Petty Cash Replenishment"
            });
            Ledger<ExpenseTransaction> expenseLedger = new Ledger<ExpenseTransaction>(); // Create expense ledger
            expenseLedger.AddEntry(new ExpenseTransaction           // Add first expense entry
            {
                Id = 2,
                Date = new DateTime(2026, 1, 8),
                Amount = 20,
                Category = "Stationery",
                Description = "Pens Pencil ntbk book etc"
            });
            expenseLedger.AddEntry(new ExpenseTransaction          // Add second expense entry
            {
                Id = 3,
                Date = new DateTime(2026, 1, 8),
                Amount = 15,
                Category = "Food",
                Description = "Team snacks"
            });
            PettyCashService.Calculations(incomeLedger, expenseLedger); 
        }
    }
}