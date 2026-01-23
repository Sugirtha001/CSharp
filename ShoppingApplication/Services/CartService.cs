using Newtonsoft.Json;
using ShoppingApplication.Model;
using ShoppingApplication.ViewModel;

namespace ShoppingApplication.Services
{
    /// <summary>
    /// Provides methods to create, save, and load user shopping carts.
    /// </summary>
    internal class CartService
    {
        /// <summary>
        /// Creates a JSON file for a user's cart based on their phone number.
        /// If the file or directory does not exist, they will be created.
        /// </summary>
        /// <param name="userPhoneNumber">
        /// The phone number of the user, used to generate a unique cart file name.
        /// </param>
        public void CreateUserCartFile(string userPhoneNumber)
        {
            try
            {
                string safeFileName = userPhoneNumber + "_cart.json";
                string filePath = Path.Combine("UserCarts", safeFileName);
                Directory.CreateDirectory("UserCarts");

                List<Cart> emptyCart = new List<Cart>();
                string jsonData = JsonConvert.SerializeObject(emptyCart, Formatting.Indented);

                File.WriteAllText(filePath, jsonData);
            }
            catch (Exception exeption)
            {
                Console.WriteLine($"Error creating cart file: {exeption.Message}");
            }
        }

        /// <summary>
        /// Saves the current product cart to a specified JSON file.
        /// </summary>
        /// <param name="cartFilePath">
        /// The full path of the JSON file where the cart will be saved.
        /// </param>
        public void SaveCartToJson(string cartFilePath)
        {
            try
            {
                string jsonData = JsonConvert.SerializeObject(CartManager.ProductCart, Formatting.Indented);
                File.WriteAllText(cartFilePath, jsonData);
            }
            catch (Exception exeption)
            {
                Console.WriteLine($"{exeption.Message}");
            }
        }

        /// <summary>
        /// Loads a user's cart from a specified JSON file into memory.
        /// </summary>
        /// <param name="cartFilePath">
        /// The full path of the JSON file from which to load the cart.
        /// </param>
        public void LoadCartFromJson(string cartFilePath)
        {
            if (File.Exists(cartFilePath))
            {
                string jsonData = File.ReadAllText(cartFilePath);
                List<Cart> cartItems = JsonConvert.DeserializeObject<List<Cart>>(jsonData);
                if (cartItems != null)
                {
                    CartManager.ProductCart = cartItems;
                }
            }
            else
            {
                Console.WriteLine("File dosent exists");
            }
        }
    }
}
