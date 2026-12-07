using Service.Helpers.Enums;
using ShopApplication.Controllers;

namespace ShopApplication.Menus;

public static class MainMenu
{
    public static void Run()
    {
        var categoryController = new CategoryController();
        var productController = new ProductController();

        Console.WriteLine("Welcome to Shop Application");

        while (true)
        {
            GetMenu();

            switch (ReadMenuOption())
            {
                case (int)SelectOperations.GoToWithCategories:
                    CategoryMenu.Run(categoryController);
                    break;

                //case (int)SelectOperations.GoToWithProducts:
                //    ProductMenu.Run(productController);
                //    break;

                case 3:
                case null:
                    return;

                default:
                    Console.WriteLine("Please choose 1, 2, or 3.");
                    break;
            }
        }
    }

    private static void GetMenu()
    {
        Console.WriteLine("\nMain menu");
        Console.WriteLine("1. Categories");
        Console.WriteLine("2. Products");
        Console.WriteLine("3. Exit");
    }

    internal static int? ReadMenuOption()
    {
        while (true)
        {
            Console.Write("SELECT OPTION: ");
            string? input = Console.ReadLine()?.Trim();

            if (input is null ||
                string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            if (int.TryParse(input, out int option))
            {
                return option;
            }

            Console.WriteLine("Please enter correct number.");
        }
    }
}