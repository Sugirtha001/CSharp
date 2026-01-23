using Newtonsoft.Json;
using ShoppingApplication.Model;

namespace ShoppingApplication.Services
{
    /// <summary>
    /// Provides utility for loading product information from a JSON file into memory.
    /// </summary>
    public class ProductService
    {
        private static string basePath = AppContext.BaseDirectory;
        private static string projectRoot = Directory.GetParent(basePath) !.Parent!.Parent!.Parent!.FullName;
        private static string productFilePath = Path.Combine(projectRoot, "DataBase","ProductDetails.json");

        /// <summary>
        /// Gets or sets the collection of products loaded into the application.
        /// </summary>
        /// <value>List of product details.</value>
        public static List<Product>? Products { get; set; }

        /// <summary>
        /// Provides utility to load product details from the specified JSON file and deserializes them into a list of products.
        /// </summary>
        /// <param name="filePath">The path to the JSON file containing product data.</param>
        /// <returns>A list of products loaded from the JSON file.</returns>
        public List<Product> LoadProductDetails(string filePath)
        {
            try
            {
                string jsonData = File.ReadAllText(productFilePath);
                Products = JsonConvert.DeserializeObject<List<Product>>(jsonData);
                return Products!;
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception.Message);
                return null;
            }
        }

        /// <summary>
        /// Saves the current product cart to a JSON file at the specified path.
        /// </summary>
        /// <param name="filePath">
        /// The full file path where the JSON file will be created or overwritten.
        /// </param>
        public void SaveProductToJson(string filePath)
        {
            string jsonData = JsonConvert.SerializeObject(Model.Products.ProductsCatalog, Formatting.Indented);
            File.WriteAllText(productFilePath, jsonData);
        }

        /// <summary>
        /// Adds a new product to the product list after validation.
        /// </summary>
        /// <param name="product">The product details to be added.</param>
        /// <param name="message">Output message indicating the result of the operation.</param>
        /// <returns>True after successful product addition</returns>
        public bool AddProduct(Product product, out string message)
        {
            if (!this.ValidateProduct(product, out message))
            {
                return false;
            }

            if (Model.Products.ProductsCatalog.Any(p =>
                p.Name!.Equals(product.Name, StringComparison.OrdinalIgnoreCase)))
            {
                message = "Product already exists.";
                return false;
            }

            product.Id = Guid.NewGuid().ToString();
            Model.Products.ProductsCatalog.Add(product);
            message = "Product added successfully.";
            this.SaveProductToJson("ProductDetails.json");

            return true;
        }

        /// <summary>
        /// Updates an existing product in the product list.
        /// </summary>
        /// <param name="product">
        /// The product details containing updated information.
        /// </param>
        /// <param name="message">
        /// Output message indicating the result of the operation.
        /// </param>
        /// <returns>
        /// <c>true</c> if the product was updated successfully; otherwise, <c>false</c>.
        /// </returns>
        public bool EditProduct(Product product, out string message)
        {
            if (!this.ValidateProduct(product, out message))
            {
                return false;
            }

            var existing = Model.Products.ProductsCatalog.FirstOrDefault(p => p.Id == product.Id);
            if (existing == null)
            {
                message = "Product not found.";
                return false;
            }

            existing.Name = product.Name;
            existing.Description = product.Description;
            existing.Type = product.Type;
            existing.Price = product.Price;
            existing.Quantity = product.Quantity;

            message = "Product updated successfully.";
            this.SaveProductToJson("ProductDetails.json");
            return true;
        }

        private bool ValidateProduct(Product product, out string message)
        {
            if (product == null)
            {
                message = "Product cannot be null.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(product.Name))
            {
                message = "Product name is required.";
                return false;
            }

            if (product.Price <= 0)
            {
                message = "Price must be greater than zero.";
                return false;
            }

            if (product.Quantity < 0)
            {
                message = "Quantity cannot be negative.";
                return false;
            }

            message = string.Empty;
            return true;
        }
    }
}
