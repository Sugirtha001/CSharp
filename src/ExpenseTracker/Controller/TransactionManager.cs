using ConsoleTables;
using ExpenseTracker.Model;

namespace ExpenseTracker.Controller
{
    /// <summary>
    /// Provides functionality to add, delete, edit, view the expense and income details.
    /// </summary>
    public class TransactionManager
    {
        /// <summary>
        /// It is used to read the key from the user.
        /// Escape key is used to exit or go back.
        /// </summary>
        private static ConsoleKeyInfo _readKey;

        /// <summary>
        /// This method gets the amount ,source of income and add it to the list.
        /// This method gets the amount ,type of expense and add it to the list.
        /// Income or Expense is selected and called based on user choice.
        /// </summary>
        /// <param name="transactions">It represents the list of income or expense details based on users choice.</param>
        /// <param name="typeOfTransaction">It represents the type of transaction -inv come or expense details based on users choice.</param>
        public static void AddTransactionDetails(List<TransactionDetails> transactions, string typeOfTransaction)
        {
            Console.WriteLine("Do you want to exit this screen (Esc) or carry on (Enter)?");
            Console.WriteLine("Press escape to exit, Enter to continue.");
            _readKey = Console.ReadKey(true);
            if (_readKey.Key == ConsoleKey.Escape)
            {
                return;
            }

            Console.WriteLine("\nEnter the " + typeOfTransaction + " Details:");
            Console.WriteLine("------------------");
            double transactionAmount = GetAmountOfTransaction();
            DateTime date = DateTime.Now;
            string category = GetCategoryOfTransaction();
            TransactionDetails transactionDetails = new TransactionDetails(transactionAmount, date, category);
            transactions.Add(transactionDetails);
        }

        /// <summary>
        /// This Method is used to select a specific transaction detail and delete it.
        /// </summary>
        /// <param name="transactions">It represents the list of income or expense details based on users choice.</param>
        /// <param name="typeOfTransaction">It represents the type of transaction -income or expense details based on users choice.</param>
        public static void DeleteTransactionDetail(List<TransactionDetails> transactions, string typeOfTransaction)
        {
            if (!TransactionDetailsValidator.IsTransactionDetailsEmpty(transactions, typeOfTransaction))
            {
                ViewTransactionHistory(transactions, typeOfTransaction);
                bool isSelectedTransactionDetailDeleted = false;
                do
                {
                    Console.WriteLine("Do you want to exit this screen (Esc) or carry on (Enter)?");
                    Console.WriteLine("Press escape to exit, Enter to continue.");
                    _readKey = Console.ReadKey(true);
                    if (_readKey.Key == ConsoleKey.Escape)
                    {
                        break;
                    }

                    Console.WriteLine("\nSelect the serial number of the " + typeOfTransaction + " details to be deleted:");
                    int serialNumberSelectedToEdit;
                    if (int.TryParse(Console.ReadLine(), out serialNumberSelectedToEdit) && serialNumberSelectedToEdit <= transactions.Count && serialNumberSelectedToEdit > 0)
                    {
                        transactions.RemoveAt(serialNumberSelectedToEdit - 1);
                        isSelectedTransactionDetailDeleted = true;
                        Console.WriteLine("\n" + typeOfTransaction + " detail deleted successfully.");
                    }
                    else
                    {
                        Console.WriteLine("\nPlease Select only the serial number mentioned above.");
                    }
                }
                while (!isSelectedTransactionDetailDeleted);
            }
        }

        /// <summary>
        /// This method is used to edit the income details-income amount,category.
        /// </summary>
        /// <param name="transactions">It represents the list of income or expense details based on users choice.</param>
        /// <param name="typeOfTransaction">It represents the type of transaction -income or expense details based on users choice.</param>
        public static void EditTransactionDetail(List<TransactionDetails> transactions, string typeOfTransaction)
        {
            if (!TransactionDetailsValidator.IsTransactionDetailsEmpty(transactions, typeOfTransaction))
            {
                ViewTransactionHistory(transactions, typeOfTransaction);
                bool isSpecificSerialNumberSelectedToEdit = false;
                while (!isSpecificSerialNumberSelectedToEdit)
                {
                    Console.WriteLine("Do you want to exit this screen (Esc) or carry on (Enter)?");
                    Console.WriteLine("Press escape to exit, Enter to continue.");
                    _readKey = Console.ReadKey(true);
                    if (_readKey.Key == ConsoleKey.Escape)
                    {
                        break;
                    }

                    Console.WriteLine("Enter the serial number of " + typeOfTransaction + " to be edited:");
                    int serialNumberSelectedToEdit;
                    if (int.TryParse(Console.ReadLine(), out serialNumberSelectedToEdit) && serialNumberSelectedToEdit <= transactions.Count && serialNumberSelectedToEdit > 0)
                    {
                        Console.WriteLine("\n1- edit amount of " + typeOfTransaction);
                        Console.WriteLine("2- edit source of " + typeOfTransaction);
                        int choice;
                        if (int.TryParse(Console.ReadLine(), out choice))
                        {
                            switch (choice)
                            {
                                case 1:
                                    EditTheAmountOfTransaction(serialNumberSelectedToEdit, transactions);
                                    isSpecificSerialNumberSelectedToEdit = true;
                                    Console.WriteLine("Amount of " + typeOfTransaction + " updated successfully.");
                                    break;
                                case 2:
                                    EditTheCategoryOfTransaction(serialNumberSelectedToEdit, transactions);
                                    isSpecificSerialNumberSelectedToEdit = true;
                                    Console.WriteLine("Category updated successfully");
                                    break;
                                default:
                                    Console.WriteLine("Invalid choice.Please select the number only between 1-2.\n");
                                    break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice.Please select the number only between 1-2.\n");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid number.Please enter only the serial number displayed above.\n");
                    }
                }
            }
        }

        /// <summary>
        /// This method is used to display all the income and expense details - amount,date,source.
        /// </summary>
        /// <param name="transactions">It represents the list of income or expense details based on users choice.</param>
        /// <param name="typeOfTransaction">It represents the type of transaction -income or expense details based on users choice.</param>
        public static void ViewTransactionHistory(List<TransactionDetails> transactions, string typeOfTransaction)
        {
            if (!TransactionDetailsValidator.IsTransactionDetailsEmpty(transactions, typeOfTransaction))
            {
                Console.WriteLine(typeOfTransaction + " Details:");
                Console.WriteLine("--------------\n");
                var table = new ConsoleTable("S.NO", "Amount", "Date and time", "Category");
                int serialNumber = 1;
                foreach (var transaction in transactions)
                {
                    table.AddRow(serialNumber++, transaction.Amount, transaction.Date, transaction.Category);
                }

                table.Write();
            }
        }

        /// <summary>
        /// This method is used to view the financial summary which displays the total income amount , total expense amount and balance.
        /// </summary>
        /// <param name="incomeTransactions">It represents the list of income details.</param>
        /// <param name="expenseTransactions">It represents the list expense details.</param>
        public static void ViewFinancialSummary(List<TransactionDetails> incomeTransactions, List<TransactionDetails> expenseTransactions)
        {
            double totalSalary = 0;
            double totalExpense = 0;
            foreach (var item in incomeTransactions)
            {
                totalSalary += item.Amount;
            }

            foreach (var item in expenseTransactions)
            {
                totalExpense += item.Amount;
            }

            Console.WriteLine("\nFinancial Summary:");
            Console.WriteLine("------------------");
            Console.WriteLine($"Salary: {totalSalary}\nExpense: {totalExpense}\nBalance: {totalSalary - totalExpense}");
        }

        /// <summary>
        /// This method checks whether the amount entered by user is valid or not.
        /// </summary>
        /// <returns>The valid amount entered by the user.</returns>
        private static double GetAmountOfTransaction()
        {
            double amount;
            bool isAmountAdded = false;
            do
            {
                Console.Write("\nEnter the amount:");
                if (double.TryParse(Console.ReadLine(), out amount))
                {
                    isAmountAdded = true;
                }
                else
                {
                    Console.WriteLine("\nInvalid amount.Please enter a valid amount.");
                }
            }
            while (!isAmountAdded);
            return amount;
        }

        /// <summary>
        /// This method checks whether the category -[source of income or type of expense] entered by user is valid or not.
        /// </summary>
        /// <returns>The source of income or type of expense.</returns>
        private static string GetCategoryOfTransaction()
        {
            string? category;
            bool isCategoryAdded = false;
            do
            {
                Console.Write("\nEnter the type of financial stream:");
                category = Console.ReadLine();
                if (!string.IsNullOrEmpty(category) && !string.IsNullOrWhiteSpace(category))
                {
                    isCategoryAdded = true;
                }
                else
                {
                    Console.WriteLine("\nInvalid financial stream.The financial stream must not be blank.\n");
                }
            }
            while (!isCategoryAdded);
            return category;
        }

        /// <summary>
        /// This method is used to edit the amount of income or expense by users selection.
        /// </summary>
        /// <param name="serialNumberSelectedToEdit">It is the serial number of the income details to be edited.</param>
        /// <param name="transactions">It represents the list of income or expense details based on users choice.</param>
        private static void EditTheAmountOfTransaction(int serialNumberSelectedToEdit, List<TransactionDetails> transactions)
        {
            double newAmount = GetAmountOfTransaction();
            transactions[serialNumberSelectedToEdit - 1].Amount = newAmount;
        }

        /// <summary>
        /// This method is used to edit the source of income or type of expense by users selection.
        /// </summary>
        /// <param name="serialNumberSelectedToEdit">It is the serial number of the income details to be edited.</param>
        /// <param name="transactions">It represents the list of income or expense details based on users choice.</param>
        private static void EditTheCategoryOfTransaction(int serialNumberSelectedToEdit, List<TransactionDetails> transactions)
        {
            string? newCategory = GetCategoryOfTransaction();
            transactions[serialNumberSelectedToEdit - 1].Category = newCategory;
        }
    }
}
