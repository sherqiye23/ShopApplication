using Service.Helpers.Enums;
using ShopApplication.Controllers;

namespace ShopApplication.Menus
{
    public static class CategoryMenu
    {
        public static void Run(CategoryController categoryController)
        {
            while (true)
            {
                GetCategoryMenu();
                switch (MainMenu.ReadMenuOption())
                {
                    case (int)CategoryOperations.GetAllCategories:
                        categoryController.GetAllCategories();
                        break;
                    case (int)CategoryOperations.GetByIdCategory:
                        categoryController.GetCategoryById();
                        break;
                    case (int)CategoryOperations.CreateCategory:
                        categoryController.CreateCategory();
                        break;
                    case (int)CategoryOperations.UpdateCategory:
                        categoryController.UpdateCategory();
                        break;
                    case (int)CategoryOperations.DeleteByIdCategory:
                        categoryController.DeleteCategory();
                        break;
                    case (int)CategoryOperations.SortCategoryByName:
                        categoryController.SortCategoriesByName();
                        break;
                    case (int)CategoryOperations.SearchCategoryByName:
                        categoryController.SearchCategoriesByName();
                        break;
                    case (int)CategoryOperations.FilterProductsByCategoryName:
                        categoryController.FilterProductsByCategoryName();
                        break;
                    case 0:
                    case null:
                        return;
                    default:
                        Console.WriteLine("Enter option's number.");
                        break;
                }
            }
        }
        private static void GetCategoryMenu()
        {
            Console.WriteLine("\n----------CATEGORIES----------\n" +
                "1. Get all categories " +
                "2. GetByIdCategory " +
                "3. CreateCategory \n" +
                "4. UpdateCategory " +
                "5. DeleteCategory " +
                "6. SortCategory \n" +
                "7. SearchCategory " +
                "8. FilterProductsByCategoryName " +
                "0. Back");
        }
    }
}
