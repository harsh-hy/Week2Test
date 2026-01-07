using System;
using System.Collections.Generic;
namespace PettyCash 
{
    public interface IReportable // New interface for reportable transactions
    {
        string? GetSummary();
    }
    public abstract class Transaction : IReportable // Base class for all transactions
    {
        public int Id { get; set; } // Unique identifier for the transaction
        public DateTime Date { get; set; } // Date of the transaction
        public decimal Amount { get; set; } // Amount of money involved in the transaction
        public string? Description { get; set; } // Description of the transaction
        public abstract string? GetSummary(); // Abstract method to get a summary of the transaction
    }
}