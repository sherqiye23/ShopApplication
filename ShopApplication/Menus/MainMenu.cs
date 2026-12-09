using ShopApplication.Controllers;
using ShopApplication.UI;

namespace ShopApplication.Menus;

public static class MainMenu
{
    public static void Run()
    {
        var categories = new CategoryController();
        var products = new ProductController();

        int exitNumber = ConsoleUi.Interactive ? 0 : 3;
        var options = new List<MenuOption>
        {
            new(1, "Categories", () => CategoryMenu.Run(categories)),
            new(2, "Products", () => ProductMenu.Run(products)),
            new(exitNumber, "Exit")
        };

        if (ConsoleUi.Interactive)
            options.Insert(2, new(3, "Settings", MenuScreen.AudioSettings));

        MenuScreen.Run("Home", "Manage your shop inventory", options, back: exitNumber, pauseAfterAction: false);

        if (ConsoleUi.Interactive)
        {
            Console.Clear();
            ConsoleUi.Heading("Home");
            ConsoleUi.Info("See you next time.");
        }
    }
}