using ShopApplication.Controllers;
using ShopApplication.UI;

namespace ShopApplication.Menus;

public static class CategoryMenu
{
    public static void Run(CategoryController controller)
    {
        MenuOption[] options =
        [
            new(1, "Get all categories", controller.GetAllCategories),
            new(2, "Get category by ID", controller.GetCategoryById),
            new(3, "Create category", controller.CreateCategory),
            new(4, "Update category", controller.UpdateCategory),
            new(5, "Delete category", controller.DeleteCategory),
            new(6, "Sort categories by name", controller.SortCategoriesByName),
            new(7, "Search categories by name", controller.SearchCategoriesByName),
            new(8, "Filter products by category name", controller.FilterProductsByCategoryName),
            new(0, "Back")
        ];

        MenuScreen.Run("Home / Categories", "Browse and manage categories", options, back: 0);
    }
}