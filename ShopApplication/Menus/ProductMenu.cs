//using Service.Helpers.Enums;
//using ShopApplication.Controllers;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ShopApplication.Menus
//{
//    public static class ProductMenu
//    {
//        public static void Run(ProductController controller)
//        {
//            while (true)
//            {
//                GetProductMenu();

//                switch (MainMenu.ReadMenuOption())
//                {
//                    case (int)ProductOperations.GetAllProducts:
//                        controller.GetAllProducts();
//                        break;

//                    case (int)ProductOperations.GetByIdProduct:
//                        controller.GetProductById();
//                        break;

//                    case (int)ProductOperations.CreateProduct:
//                        controller.CreateProduct();
//                        break;

//                    case (int)ProductOperations.UpdateProduct:
//                        controller.UpdateProduct();
//                        break;

//                    case (int)ProductOperations.DeleteProduct:
//                        controller.DeleteProduct();
//                        break;

//                    case (int)ProductOperations.SortProduct:
//                        controller.SortProductsByPrice();
//                        break;

//                    case (int)ProductOperations.SearchProduct:
//                        controller.SearchProductsByName();
//                        break;

//                    case 0:
//                    case null:
//                        return;

//                    default:
//                        Console.WriteLine("Choose option.");
//                        break;
//                }
//            }
//        }

//        private static void GetProductMenu()
//        {
//            Console.WriteLine("\nProduct menu");
//            Console.WriteLine("1. Get all products");
//            Console.WriteLine("2. Get by id product");
//            Console.WriteLine("3. Create product");
//            Console.WriteLine("4. Update product");
//            Console.WriteLine("5. Delete product");
//            Console.WriteLine("6. Sort products by price");
//            Console.WriteLine("7. Search products by name");
//            Console.WriteLine("0. Back");

//        }
//    }
//}
