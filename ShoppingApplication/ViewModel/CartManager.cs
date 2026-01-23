using ShoppingApplication.Model;
using ShoppingApplication.Services;
using ShoppingApplication.View;

namespace ShoppingApplication.ViewModel
{
    /// <summary>
    /// Provides utility to perform cart operations - add , remove, edit products to and from cart.
    /// </summary>
    internal class CartManager
    {
        /// <summary>
        /// Gets or Sets the products details to the cart.
        /// </summary>
        /// <value>List of product details added to the cart. </value>
        public static List<Cart> ProductCart { get; set; } = new List<Cart>();

        /// <summary>
        /// Gets or Sets the total price of the products added to the cart.
        /// </summary>
        /// <value>Double representing the total price of the products added in the cart. </value>
        public static double TotalCartPrice { get; set; }

        /// <summary>
        /// Adds a selected product to the cart.
        /// </summary>
        /// <param name="productSelected">The serial number of the product to be added in the cart.</param>
        public void AddProductToCart(int productSelected)
        {
            InputHandler inputHandler = new InputHandler();
            Cart cart = new Cart();

            var product = Products.ProductsCatalog[productSelected - 1];

            cart.ProductName = product.Name;
            cart.ProductPrice = product.Price;
            cart.ProductQuantity = inputHandler.GetValidProductQuantity(productSelected - 1);

            ProductCart.Add(cart);

            product.Quantity -= cart.ProductQuantity;

            Console.WriteLine($"{cart.ProductName} added to cart successfully");
        }

        /// <summary>
        /// Checkss particular product is in stock or not.
        /// </summary>
        public void CheckProductStock()
        {
            Console.Write("Enter product name or serial number: ");
            string input = Console.ReadLine() !.Trim();

            int productIndex = -1;
            if (int.TryParse(input, out int serialNumber))
            {
                if (serialNumber > 0 && serialNumber <= Products.ProductsCatalog.Count)
                {
                    productIndex = serialNumber - 1;
                }
            }
            else
            {
                productIndex = Products.ProductsCatalog
                    .FindIndex(p => p.Name.Equals(input, StringComparison.OrdinalIgnoreCase));
            }

            if (productIndex == -1)
            {
                Console.WriteLine("Invalid product");
                return;
            }

            var product = Products.ProductsCatalog[productIndex];
            if (product.Quantity > 0)
            {
                Console.WriteLine(
                    $"{product.Name} is IN STOCK (Available: {product.Quantity})"
                ) ;
            }
            else
            {
                Console.WriteLine($"{product.Name} is OUT OF STOCK");
            }
        }

        /// <summary>
        /// Calculates the total price of the cart.
        /// </summary>
        /// <returns>Double representing the total price value of the products in the cart.</returns>
        public double CalculateTotalPrice()
        {
            double totalPrice = 0;
            foreach (Cart product in ProductCart)
            {
                totalPrice += product.ProductQuantity * product.ProductPrice;
            }

            totalPrice = Math.Round(totalPrice, 2);
            return totalPrice;
        }

        /// <summary>
        /// Removes selected product from the cart.
        /// </summary>
        public void RemoveItemFromCart()
        {
            Validator validator = new Validator();
            ConsoleWriter consoleWriter = new ConsoleWriter();

            if (!validator.IsCartEmpty())
            {
                consoleWriter.DisplayCartItems();
                Console.Write("Select the serial number of the product to be removed from the cart:");

                int productSelected;
                if (int.TryParse(Console.ReadLine(), out productSelected) && productSelected > 0 && productSelected <= ProductCart.Count)
                {
                    int quantity = ProductCart[productSelected - 1].ProductQuantity;
                    string name = ProductCart[productSelected - 1].ProductName!;

                    ProductCart.RemoveAt(productSelected - 1);

                    Products.ProductsCatalog.FirstOrDefault(product => product.Name == name) !.Quantity += quantity;
                    Console.WriteLine("Selected product is removed from the cart.");
                    consoleWriter.DisplayCartItems();
                }
                else
                {
                    Console.WriteLine("Invalid product selected");
                }
            }
        }

        /// <summary>
        /// Edits the quantity of a product in the cart.
        /// </summary>
        public void EditQuantityOfProduct()
        {
            Validator validator = new Validator();
            InputHandler inputHandler = new InputHandler();
            ConsoleWriter consoleWriter = new ConsoleWriter();

            if (!validator.IsCartEmpty())
            {
                consoleWriter.DisplayCartItems();
                int productSelected;
                Console.Write("Select the serial number of the product to edit its quantity selected:");

                if (int.TryParse(Console.ReadLine(), out productSelected) && productSelected > 0 && productSelected <= ProductCart.Count)
                {
                    string productName = ProductCart[productSelected - 1].ProductName!;
                    int oldQuantity = ProductCart[productSelected - 1].ProductQuantity!;
                    int index = ProductService.Products!.FindIndex(p => p.Name == productName);
                    int newQuantity = inputHandler.GetValidProductQuantity(index);

                    ProductCart[productSelected - 1].ProductQuantity = newQuantity;

                    Products.ProductsCatalog.FirstOrDefault(product => product.Name == productName) !.Quantity -= newQuantity;
                    Products.ProductsCatalog.FirstOrDefault(product => product.Name == productName) !.Quantity += oldQuantity;
                    Console.WriteLine($"The quantity of {productName} is updated successfully");

                    consoleWriter.DisplayCartItems();
                }
                else
                {
                    Console.WriteLine("Invalid product selected");
                }
            }
        }
    }
}
