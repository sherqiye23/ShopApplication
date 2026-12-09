using ShopApplication.Controllers;
using ShopApplication.UI;

namespace ShopApplication.Menus;

public static class ProductMenu
{
    public static void Run(ProductController controller)
    {
        MenuOption[] options =
        [
            new(1, "Get all products", controller.GetAllProducts),
            new(2, "Get product by ID", controller.GetProductById),
            new(3, "Create product", controller.CreateProduct),
            new(4, "Update product", controller.UpdateProduct),
            new(5, "Delete product", controller.DeleteProduct),
            new(6, "Sort products by price", controller.SortProductsByPrice),
            new(7, "Search products by name", controller.SearchProductsByName),
            new(0, "Back")
        ];

        MenuScreen.Run("Home / Products", "Browse and manage products", options, back: 0);
    }
}