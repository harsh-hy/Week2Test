namespace PettyCash
{
    public class Ledger<T> where T : Transaction // Generic ledger class for transactions
    {
        private List<T> transactions = new List<T>(); // List to store transactions
        public void AddEntry(T entry) // Method to add a transaction entry
        {
            transactions.Add(entry);
        }
        public List<T> GetTransactionsByDate(DateTime date) // Method to get transactions by date
        {
            List<T> result = new List<T>();  // List to store matching transactions
            foreach (T t in transactions)
            {
                if (t.Date.Date == date.Date)
                    result.Add(t);
            }
            return result;
        }
        public decimal CalculateTotal() // Method to calculate total amount of transactions
        {
            decimal total = 0;
            foreach (T t in transactions)
            {
                total += t.Amount;
            }
            return total;
        }
        public List<T> GetAll() // Method to get all transactions
        {
            return transactions;
        }
    }
}