namespace PettyCash
{ 
    public class IncomeTransaction : Transaction // Derived class for income transactions
    {
        public string? Source { get; set; }
        public override string? GetSummary() // Override to provide summary for income transactions
        {
            return $"INCOME: {Date.ToShortDateString()} | {Source} | +${Amount} | {Description}";
        }
    }
}