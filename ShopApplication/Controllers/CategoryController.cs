using Domain.Models;
using Service.Services;
using Service.Services.IServices;
using System.Text.RegularExpressions;
using ShopApplication.UI;

namespace ShopApplication.Controllers
{
    public class CategoryController
    {
        private readonly ICategoryService _categoryService;

        public CategoryController()
        {
            _categoryService = new CategoryService();
        }

        // operations
        public void GetAllCategories()
        {
            ConsoleUi.RunOperation(() =>
            {
                var categories = _categoryService.GetAll();

                if (categories.Count == 0)
                {
                    ConsoleUi.Info("No categories.");
                    return;
                }
                ConsoleUi.CategoryTable(categories);
            });
        }
        public void GetCategoryById()
        {
            bool loop = true;
            ConsoleUi.RunOperation(() =>
            {
                var categories = _categoryService.GetAll();

                if (categories.Count == 0)
                {
                    ConsoleUi.Info("No categories.");
                    loop = false;
                    return;
                }
                ConsoleUi.CategoryTable(categories);
            });
            while (loop)
            {
                ConsoleUi.Prompt($"Enter category id ({ConsoleUi.BackHint}): ");
                string? input = ConsoleUi.ReadInput();

                if (input is null ||
                    string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                if (!int.TryParse(input, out int id) || id <= 0)
                {
                    ConsoleUi.Error("Please enter correct number.");
                    continue;
                }

                bool found = false;

                ConsoleUi.RunOperation(() =>
                {
                    var category = _categoryService.GetById(id);
                    ConsoleUi.CategoryTable([category]);
                    found = true;
                });

                if (found)
                {
                    return;
                }
            }
        }
        public void CreateCategory()
        {
            while (true)
            {
                ConsoleUi.Prompt($"Enter category name ({ConsoleUi.BackHint}): ");
                string? categoryName = ConsoleUi.ReadInput();

                if (categoryName is null || string.Equals(categoryName, "exit", StringComparison.OrdinalIgnoreCase)) return;

                if (string.IsNullOrWhiteSpace(categoryName))
                {
                    ConsoleUi.Error("Category name cannot be empty.");
                    continue;
                }

                if (Regex.IsMatch(categoryName, @"\d"))
                {
                    ConsoleUi.Error("Category name cannot contain digits.");
                    continue;
                }

                bool created = false;

                ConsoleUi.RunOperation(() =>
                {
                    _categoryService.Create(new Category { Name = categoryName });
                    created = true;
                });

                if (created)
                {
                    ConsoleUi.Success("Category created.");
                    return;
                }
            }
        }
        public void UpdateCategory()
        {
            bool loop = true;
            ConsoleUi.RunOperation(() =>
            {
                var categories = _categoryService.GetAll();

                if (categories.Count == 0)
                {
                    ConsoleUi.Info("No categories.");
                    loop = false;
                    return;
                }
                ConsoleUi.CategoryTable(categories);
            });
            while (loop)
            {
                ConsoleUi.Prompt($"Enter category id ({ConsoleUi.BackHint}): ");
                string? categoryId = ConsoleUi.ReadInput();

                if (categoryId is null || string.Equals(categoryId, "exit", StringComparison.OrdinalIgnoreCase)) return;
                if (!int.TryParse(categoryId, out int id) || id <= 0)
                {
                    ConsoleUi.Error("Please enter number greater than 0.");
                    continue;
                }
                Category? selectedCategory = null;

                ConsoleUi.RunOperation(() =>
                {
                    selectedCategory = _categoryService.GetById(id);

                    if (selectedCategory is null)
                    {
                        ConsoleUi.Error("Category not found.");
                    }
                });

                if (selectedCategory is null) continue;

                while (true)
                {
                    ConsoleUi.Prompt($"Enter new category name ({ConsoleUi.BackHint}): ");
                    string? newName = ConsoleUi.ReadInput();

                    if (string.IsNullOrWhiteSpace(newName) || string.Equals(newName, "exit", StringComparison.OrdinalIgnoreCase)) return;

                    if (Regex.IsMatch(newName, @"\d"))
                    {
                        ConsoleUi.Error("Category name cannot contain digits.");
                        continue;
                    }

                    bool updated = false;

                    ConsoleUi.RunOperation(() =>
                    {
                        _categoryService.Update(id, new Category { Name = newName });
                        updated = true;
                    });

                    if (updated)
                    {
                        ConsoleUi.Success("Category updated.");
                        return;
                    }
                }
            }
        }
        public void DeleteCategory()
        {
            bool loop = true;
            ConsoleUi.RunOperation(() =>
            {
                var categories = _categoryService.GetAll();

                if (categories.Count == 0)
                {
                    ConsoleUi.Info("No categories.");
                    loop = false;
                    return;
                }
                ConsoleUi.CategoryTable(categories);
            });
            while (loop)
            {
                ConsoleUi.Prompt($"Enter category id ({ConsoleUi.BackHint}): ");
                string? categoryId = ConsoleUi.ReadInput();

                if (categoryId is null || string.Equals(categoryId, "exit", StringComparison.OrdinalIgnoreCase)) return;
                if (!int.TryParse(categoryId, out int id) || id <= 0)
                {
                    ConsoleUi.Error("Enter correct id number.");
                    continue;
                }

                bool deleted = false;
                ConsoleUi.RunOperation(() =>
                {
                    _categoryService.Delete(id);
                    deleted = true;
                });

                if (deleted)
                {
                    ConsoleUi.Success("Category deleted.");
                    return;
                }
            }
        }
        public void SearchCategoriesByName()
        {
            bool loop = true;
            ConsoleUi.RunOperation(() =>
            {
                var categories = _categoryService.GetAll();

                if (categories.Count == 0)
                {
                    ConsoleUi.Info("No categories.");
                    loop = false;
                    return;
                }
                ConsoleUi.CategoryTable(categories);
            });
            while (loop)
            {
                ConsoleUi.Prompt($"Enter category name ({ConsoleUi.BackHint}): ");
                string? categoryName = ConsoleUi.ReadInput();

                if (categoryName is null || string.Equals(categoryName, "exit", StringComparison.OrdinalIgnoreCase)) return;

                bool found = false;

                ConsoleUi.RunOperation(() =>
                {
                    var categories = _categoryService.SearchByName(categoryName);

                    if (categories.Count == 0)
                    {
                        ConsoleUi.Info("No categories.");
                        return;
                    }

                    ConsoleUi.CategoryTable(categories);

                    found = true;
                });

                if (found) return;
            }
        }
        public void SortCategoriesByName()
        {
            ConsoleUi.RunOperation(() =>
            {
                var categories = _categoryService.SortCategoriesByName();

                if (categories.Count == 0)
                {
                    ConsoleUi.Info("No categories.");
                    return;
                }
                ConsoleUi.CategoryTable(categories);
            });
        }
        public void FilterProductsByCategoryName()
        {
            bool loop = true;
            ConsoleUi.RunOperation(() =>
            {
                var categories = _categoryService.GetAll();

                if (categories.Count == 0)
                {
                    ConsoleUi.Info("No categories.");
                    loop = false;
                    return;
                }
                ConsoleUi.CategoryTable(categories);
            });
            while (loop)
            {
                ConsoleUi.Prompt($"Enter category name ({ConsoleUi.BackHint}): ");
                string? categoryName = ConsoleUi.ReadInput();

                if (categoryName is null || string.Equals(categoryName, "exit", StringComparison.OrdinalIgnoreCase)) return;

                bool found = false;

                ConsoleUi.RunOperation(() =>
                {
                    var products = _categoryService.FilterProductsByCategoryName(categoryName);

                    if (products.Count == 0)
                    {
                        ConsoleUi.Info("No products.");
                        return;
                    }

                    ConsoleUi.ProductTable(products);

                    found = true;
                });

                if (found) return;
            }
        }
    }
}