using Service.Helpers.Enums;
using ShopApplication.Controllers;

namespace ShopApplication.Menus
{
    public static class ProductMenu
    {
        public static void Run(ProductController controller)
        {
            while (true)
            {
                GetProductMenu();

                switch (MainMenu.ReadMenuOption())
                {
                    case (int)ProductOperations.GetAllProducts:
                        controller.GetAllProducts();
                        break;

                    case (int)ProductOperations.GetByIdProduct:
                        controller.GetProductById();
                        break;

                    case (int)ProductOperations.CreateProduct:
                        controller.CreateProduct();
                        break;

                    case (int)ProductOperations.UpdateProduct:
                        controller.UpdateProduct();
                        break;

                    case (int)ProductOperations.DeleteByIdProduct:
                        controller.DeleteProduct();
                        break;

                    case (int)ProductOperations.SortProductByPrice:
                        controller.SortProductsByPrice();
                        break;

                    case (int)ProductOperations.SearchProductByName:
                        controller.SearchProductsByName();
                        break;

                    case 0:
                    case null:
                        return;

                    default:
                        Console.WriteLine("Choose option.");
                        break;
                }
            }
        }

        private static void GetProductMenu()
        {
            Console.WriteLine("\n----------PRODUCTS----------\n" +
               "1. Get all products " +
               "2. Get by id product " +
               "3. Create product \n" +
               "4. Update product " +
               "5. Delete product " +
               "6. Sort products by price \n" +
               "7. Search products by name " +
               "0. Back");

        }
    }
}
