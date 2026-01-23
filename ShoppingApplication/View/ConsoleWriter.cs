using ConsoleTables;
using ShoppingApplication.Model;
using ShoppingApplication.ViewModel;

namespace ShoppingApplication.View
{
    /// <summary>
    /// Provides utility to handle console-based output and presentation logic.
    /// </summary>
    internal class ConsoleWriter
    {
        private const int NameWidth = 15;
        private const int DescWidth = 20;
        private const int TypeWidth = 12;
        private const int PriceWidth = 10;

        /// <summary>
        /// Displays menu options about the roles available to use the application
        /// </summary>
        public void ShowRoleSelectionMenu()
        {
            Console.WriteLine("Select: ");
            Console.WriteLine("       [1] - Admin ");
            Console.WriteLine("       [2] - User ");
        }

        /// <summary>
        /// Display admin menu in the console.
        /// </summary>
        public void ShowAdminMenu()
        {
            Console.WriteLine("\nMartify");
            Console.WriteLine("=============");
            Console.WriteLine("Select: ");
            Console.WriteLine("       [1] - Add new product ");
            Console.WriteLine("       [2] - Edit existing product ");
            Console.WriteLine("       [3] - Display all products ");
            Console.WriteLine("       [0] - Exit ");
        }

        /// <summary>
        /// Display users the options to login or sign up.
        /// </summary>
        public void ShowUserAuthMenu()
        {
            Console.WriteLine("\nMartify");
            Console.WriteLine("=============");
            Console.WriteLine("Select: ");
            Console.WriteLine("       [1] - Login ");
            Console.WriteLine("       [2] - Sign-up ");
            Console.WriteLine("       [3] - Reset Password ");
            Console.WriteLine("       [0] - Exit ");
        }

        /// <summary>
        /// Displays main menu options available to the user.
        /// </summary>
        public void ShowShoppingMenu()
        {
            Console.WriteLine("Select: ");
            Console.WriteLine("       [1] - Add product to cart ");
            Console.WriteLine("       [2] - Remove product from cart ");
            Console.WriteLine("       [3] - Edit quantity of product selected");
            Console.WriteLine("       [4] - Display cart details ");
            Console.WriteLine("       [5] - Checkout");
            Console.WriteLine("       [6] - Check product stock");
            Console.WriteLine("       [0] - Logout ");
        }

        /// <summary>
        /// Displays the list of available products in a tabular format.
        /// </summary>
        public void ShowProductCatalog()
        {
            Validator validator = new Validator();
            Console.Clear();

            Console.WriteLine("\nSHOPPING APP");
            Console.WriteLine("=============");

            if (!validator.IsProductsEmpty())
            {
                int serialNumber = 1;
                ConsoleTable table = new ConsoleTable("S.NO", "Product name", "Description", "Product type", "Price");

                foreach (Product product in Products.ProductsCatalog)
                {
                    table.AddRow(serialNumber, product.Name, product.Description, product.Type, product.Price);
                    serialNumber++;
                }

                table.Write();
            }
        }

        /// <summary>
        /// Displays all items currently added to the shopping cart along with quantities and calculated totals.
        /// </summary>
        /// <param name="centerAlignment">The flag of position where the cart items must be aligned.</param>
        public void DisplayCartItems(bool centerAlignment = false)
        {
            Validator validator = new Validator();
            CartManager cartManager = new CartManager();

            if (!validator.IsCartEmpty())
            {
                int serialNumber = 1;

                ConsoleTable table = new ConsoleTable("S.NO", "Product name", "Price", "Quantity selected", "Total price");

                foreach (Cart cartItem in CartManager.ProductCart)
                {
                    double lineTotal = cartItem.ProductPrice * cartItem.ProductQuantity;

                    table.AddRow(serialNumber, cartItem.ProductName, Math.Round(cartItem.ProductPrice, 2), cartItem.ProductQuantity, Math.Round(lineTotal, 2));

                    serialNumber++;
                }

                if (centerAlignment)
                {
                    this.WriteCenteredBlock(table.ToString());
                }
                else
                {
                    Console.WriteLine("Your cart :");
                    table.Write();
                }
            }
        }

        /// <summary>
        /// Displays the invoice for the current shopping session, including cart details, totals, and invoice metadata.
        /// </summary>
        public void ShowInvoice()
        {
            Validator validator = new Validator();
            CartManager cartManager = new CartManager();

            if (!validator.IsCartEmpty())
            {
                Guid invoiceId = Guid.NewGuid();
                Console.Clear();

                this.WriteCentered("==================================================================");
                Console.ForegroundColor = ConsoleColor.Blue;
                this.WriteCentered("INVOICE");
                Console.ResetColor();
                this.WriteCentered("==================================================================");

                this.WriteCentered($"Invoice No : {invoiceId}");
                this.WriteCentered($"Date Time  : {DateTime.Now}");

                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.Blue;
                this.WriteCentered($"Total : INR {cartManager.CalculateTotalPrice()}");
                Console.ResetColor();

                Console.WriteLine();

                this.DisplayCartItems(centerAlignment: true);

                Console.WriteLine();
                this.WriteCentered($"Sub Total : INR {cartManager.CalculateTotalPrice()}");
                this.WriteCentered($"Tax       : INR 0.00");
                this.WriteCentered($"Total     : INR {cartManager.CalculateTotalPrice()}");

                this.WriteCentered("==================================================================");
                Console.ReadKey();
            }
        }

        private void WriteCentered(string text)
        {
            int consoleWidth = Console.WindowWidth;
            int leftPadding = Math.Max((consoleWidth - text.Length) / 2, 0);
            Console.WriteLine(new string(' ', leftPadding) + text);
        }

        private void WriteCenteredBlock(string text)
        {
            int consoleWidth = Console.WindowWidth;

            foreach (string line in text.Split(Environment.NewLine))
            {
                int padding = Math.Max((consoleWidth - line.Length) / 2, 0);
                Console.WriteLine(new string(' ', padding) + line);
            }
        }
    }
}
