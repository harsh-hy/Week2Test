namespace PettyCash
{
    public class ExpenseTransaction : Transaction // Derived class for expense transactions
    {
        public string? Category { get; set; }
        public override string? GetSummary() // Override to provide summary for expense transactions
        {
            return $"EXPENSE: {Date.ToShortDateString()} | {Category} | -${Amount} | {Description}";
        }
    }
}