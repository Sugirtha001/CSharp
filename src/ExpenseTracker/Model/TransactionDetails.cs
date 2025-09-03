namespace ExpenseTracker.Model
{
    /// <summary>
    /// Represents Base class.
    /// It contains Methods to Add , View, Edit Delete income and expense details.
    /// </summary>
    public class TransactionDetails
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionDetails"/> class.
        /// </summary>
        /// <param name="amount">A double representing the amount of income or expense.</param>
        /// <param name="date">The date and time the amount is spent or received.</param>
        /// <param name="category">A string representing the source of income or type of expense.</param>
        public TransactionDetails(double amount, DateTime date, string category)
        {
            this.Amount = amount;
            this.Date = date;
            this.Category = category;
        }

        /// <summary>
        /// Gets or Sets the amount that the user earns or spends.
        /// </summary>
        /// <value> A double that represents the amount.</value>
        public double Amount { get; set; }

        /// <summary>
        /// Gets or Sets the date that the user's spends or receives the amount.
        /// </summary>
        /// <value> Date and time represented in DateTime format.</value>
        public DateTime Date { get; set; }

        /// <summary>
        /// Gets or Sets the source of income or type of expense.
        /// </summary>
        /// <value> category </value>
        public string? Category { get; set; }
    }
}
