# INVENTORY MANAGEMENT

## CLASS DIAGRAM

![app menu](./Images/ClassDiagram.png)

## FUNNCTIONALITIES

### CLASS
- ProductMenu
-- It contains the Main function  which contais the users choice to Add , view , delete , edit or sreach products.
- ProductDetails
-- It contains all the parameters to store the product details
- ProductManager
-- It contains the methods to add, view , delete or edit product details.
- Validations
--It contains the method to validate the users inputs.

### Methods
- AddProduct 
--Prompts the user to enter product details including ID, name, price, and quantity. Validates inputs before adding the product to the list. 
- ViewProduct
--Displays all products in a formatted table. If no products are available, it shows a notification message. 
- SearchProduct
--Lets users search for products by ID or name. Displays matching products in a readable format. 
- DeleteProduct
--Removes a product from the list based on its ID. Ensures the product exists before deletion. 
- EditProduct
-- Updates existing product details such as name, price, or quantity using the product ID as a reference.
- IsProductEmpty
--Checks whether the product list is empty. 
- IsValidID
--Verifies the ID is valid or not 
- IsValidPrice
--Checks  whether the price is greater than 0 or not
- IsValidQuantity
--Checks  whether the quantity of product is greater than 0 or not.
