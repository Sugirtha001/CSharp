using ExpenseTracker.Controller;
using ExpenseTracker.Model;

namespace ExpenseTracker.View
{
    /// <summary>
    /// Gets the main entry point of the program, which handles user choices.
    /// It contains the Main function which displays the content on main page.
    /// </summary>
    public static class MenuHandler
    {
        private static List<TransactionDetails> incomeTransaction = new List<TransactionDetails>();
        private static List<TransactionDetails> expenseTransaction = new List<TransactionDetails>();

        /// <summary>
        /// Gets the main entry point of the Expense Tracker application, displays content on the main page.
        /// </summary>
        public static void Main()
        {
            bool isExitSelected = false;
            while (!isExitSelected)
            {
                Console.WriteLine("\nExpense Tracker");
                Console.WriteLine("---------------");
                Console.WriteLine("    [1]-Add Income Details.");
                Console.WriteLine("    [2]-Add Expense Details.");
                Console.WriteLine("    [3]-Delete Income Details.");
                Console.WriteLine("    [4]-Delete Expense Details.");
                Console.WriteLine("    [5]-Edit Income Details.");
                Console.WriteLine("    [6]-Edit Expense Details.");
                Console.WriteLine("    [7]-View Finance Records.");
                Console.WriteLine("    [8]-View Financial Summary.");
                Console.WriteLine("    [0]-Exit.\n");
                Console.WriteLine("You can enter a number between 1-6 to select a operation.\n");
                Console.WriteLine("Enter your choice:");
                Console.WriteLine("------------------");
                int userChoice;
                if (int.TryParse(Console.ReadLine(), out userChoice))
                {
                    switch (userChoice)
                    {
                        case 1:
                            TransactionManager.AddTransactionDetails(incomeTransaction, "Income");
                            break;
                        case 2:
                            TransactionManager.AddTransactionDetails(expenseTransaction, "Expense");
                            break;
                        case 3:
                            TransactionManager.DeleteTransactionDetail(incomeTransaction, "Income");
                            break;
                        case 4:
                            TransactionManager.DeleteTransactionDetail(expenseTransaction, "Expense");
                            break;
                        case 5:
                            TransactionManager.EditTransactionDetail(incomeTransaction, "Income");
                            break;
                        case 6:
                            TransactionManager.EditTransactionDetail(expenseTransaction, "Expense");
                            break;
                        case 7:
                            TransactionManager.ViewTransactionHistory(incomeTransaction, "Income");
                            TransactionManager.ViewTransactionHistory(expenseTransaction, "Expense");
                            break;
                        case 8:
                            TransactionManager.ViewFinancialSummary(incomeTransaction, expenseTransaction);
                            break;
                        case 0:
                            Console.WriteLine("Thank You.");
                            isExitSelected = true;
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Please select a valid option between 1-7 or Zero to exit.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input.Please select a valid option between 1-7 or Zero to exit.");
                }
            }
        }
    }
}
