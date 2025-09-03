using ExpenseTracker.Model;

namespace ExpenseTracker.Controller
{
    /// <summary>
    /// This method is used to validate the Expense tracker application.
    /// It checks whether the transaction history is empty or not to perform delete and edit and view methods.
    /// </summary>
    public static class TransactionDetailsValidator
    {
        /// <summary>
        /// This method checks whether the transaction history is empty or not to perform delete and edit and view methods.
        /// </summary>
        /// <param name="transactionDetails">It represents the list of income or expense details based on users choice.</param>
        /// <param name="typeOfTransaction">It represents the type of transaction -income or expense details based on users choice.</param>
        /// <returns>True, when the transaction list is empty, otherwise False.</returns>
        public static bool IsTransactionDetailsEmpty(List<TransactionDetails> transactionDetails, string typeOfTransaction)
        {
            bool isTransactionDetailsEmpty = true;
            if (transactionDetails.Count > 0)
            {
                isTransactionDetailsEmpty = false;
            }
            else
            {
                Console.WriteLine("Your " + typeOfTransaction + " transaction details are empty");
            }

            return isTransactionDetailsEmpty;
        }
    }
}
