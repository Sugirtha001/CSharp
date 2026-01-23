using ShoppingApplication.Model;
using ShoppingApplication.Services;

/// <summary>
/// Handles administrative operations such as adding or editing products.
/// </summary>
public class AdminManager
{
    /// <summary>
    /// Adds a new product to the product catalog.
    /// </summary>
    public void AddNewProduct()
    {
        ProductInputHandler productInputHandler = new ProductInputHandler();
        ProductService productService = new ProductService();
        Product product = productInputHandler.GetProductInput();

        if (!productService.AddProduct(product, out string message))
        {
            Console.WriteLine(message);
        }
        else
        {
            Console.WriteLine(message);
        }
    }

    /// <summary>
    /// Edits an existing product in the product catalog.
    /// </summary>
    public void EditExistingProduct()
    {
        ProductInputHandler productInputHandler = new ProductInputHandler();
        ProductService productService = new ProductService();
        Product product = productInputHandler.GetProductInput(includeId: true);

        if (!productService.EditProduct(product, out string message))
        {
            Console.WriteLine(message);
        }
        else
        {
            Console.WriteLine(message);
        }
    }
}
