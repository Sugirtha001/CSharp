using System.Text.RegularExpressions;
using ShoppingApplication.Model;
using ShoppingApplication.ViewModel;

/// <summary>
/// Handles input and validation of product details from the console.
/// </summary>
public class ProductInputHandler
{
    /// <summary>
    /// Gets validated product input from console.
    /// </summary>
    /// <param name="includeId">Indicates whether Product ID is required.</param>
    /// <returns>Validated ProductDetails object.</returns>
    public Product GetProductInput(bool includeId = false)
    {
        Product product = new Product();

        if (includeId)
        {
            product.Id = this.ReadProductId();
        }

        product.Name = this.ReadText("Enter Product Name: ");
        product.Description = this.ReadText("Enter Description: ");
        product.Type = this.ReadProductType();

        Console.Write("Enter Price: ");
        product.Price = this.ReadPrice("Enter poduct price:");

        Console.Write("Enter Quantity: ");
        product.Quantity = this.ReadProductQuantity("Enter product quantity:");

        return product;
    }

    private string ReadProductId()
    {
        string? productId;
        bool isValid = false;
        Validator validator = new Validator();
        do
        {
            Console.Write("Enter Product ID (Format: S123): ");
            productId = Console.ReadLine();

            isValid = validator.IsValidProductId(productId);

            if (!isValid)
            {
                Console.WriteLine("Invalid Product ID. Must start with 'S' followed by 3 digits.");
            }
        }
        while (!isValid);

        return productId!.ToUpper();
    }

    private string ReadText(string prompt)
    {
        Validator validator = new Validator();
        string? productDetail;
        bool isValid;

        do
        {
            Console.Write(prompt);
            productDetail = Console.ReadLine();

            isValid = validator.IsValidText(productDetail);

            if (!isValid)
            {
                Console.WriteLine("Value cannot be empty or numeric.");
            }
        }
        while (!isValid);

        return productDetail!.Trim();
    }

    private string ReadProductType()
    {
        string? roductType;
        bool isValid;
        Validator validator = new Validator();

        do
        {
            Console.Write("Enter Product Type: ");
            roductType = Console.ReadLine();

            isValid = validator.IsValidProductType(roductType);

            if (!isValid)
            {
                Console.WriteLine("Product type cannot be empty or numeric.");
            }
        }
        while (!isValid);

        return roductType!.Trim();
    }

    private double ReadPrice(string prompt)
    {
        double productPrice;
        bool isValid;

        do
        {
            Console.Write(prompt);
            isValid = double.TryParse(Console.ReadLine(), out productPrice) && productPrice > 0;

            if (!isValid)
            {
                Console.WriteLine("Invalid price. Enter a positive number.");
            }
        }
        while (!isValid);

        return productPrice;
    }

    private int ReadProductQuantity(string prompt)
    {
        int productQuantity;
        bool isValid;

        do
        {
            Console.Write(prompt);
            isValid = int.TryParse(Console.ReadLine(), out productQuantity) && productQuantity >= 0;

            if (!isValid)
            {
                Console.WriteLine("Invalid quantity. Enter a non-negative number.");
            }
        }
        while (!isValid);

        return productQuantity;
    }
}
