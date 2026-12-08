using Domain.Models;
using Service.Helpers.Extension;
using Service.Services;
using Service.Services.IServices;

namespace ShopApplication.Controllers
{
    public class CategoryController : ConsoleOperation
    {
        private readonly ICategoryService _categoryService;

        public CategoryController()
        {
            _categoryService = new CategoryService();
        }

        // operations
        public void GetAllCategories()
        {
            ExecuteWithErrorHandling(() =>
            {
                var categories = _categoryService.GetAll();

                if (categories.Count == 0)
                {
                    Console.WriteLine("No categories.");
                    return;
                }
                foreach (var category in categories)
                {
                    Console.WriteLine($"{category.Id} - {category.Name} - {category.CreatedDate}");
                }
            });
        }
        public void GetCategoryById()
        {
            while (true)
            {
                Console.Write("Enter category id (type exit for quit): ");
                string? input = Console.ReadLine()?.Trim();

                if (input is null ||
                    string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                if (!int.TryParse(input, out int id) || id <= 0)
                {
                    Console.WriteLine("Please enter correct number.");
                    continue;
                }

                bool found = false;

                ExecuteWithErrorHandling(() =>
                {
                    var category = _categoryService.GetById(id);
                    Console.WriteLine($"{category.Id} - {category.Name} - {category.CreatedDate}");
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
                Console.Write("Enter category name (type exit for quit): ");
                string? categoryName = Console.ReadLine()?.Trim();

                if (categoryName is null || string.Equals(categoryName, "exit", StringComparison.OrdinalIgnoreCase)) return;

                var category = _categoryService.SearchByName(categoryName)
                        .FirstOrDefault(item => string.Equals(
                            item.Name?.Trim(),
                            categoryName,
                            StringComparison.OrdinalIgnoreCase));

                if (category is not null)
                {
                    Console.WriteLine("Category already exists.");
                    continue;
                }

                bool created = false;

                ExecuteWithErrorHandling(() =>
                {
                    _categoryService.Create(new Category { Name = categoryName });
                    created = true;
                });

                if (created)
                {
                    Console.WriteLine("Category created.");
                    return;
                }
            }
        }
        public void UpdateCategory()
        {
            bool loop = true;
            ExecuteWithErrorHandling(() =>
            {
                var categories = _categoryService.GetAll();

                if (categories.Count == 0)
                {
                    Console.WriteLine("No categories.");
                    loop = false;
                    return;
                }
                foreach (var category in categories)
                {
                    Console.WriteLine($"{category.Id} - {category.Name} - {category.CreatedDate}");
                }
            });
            while (loop)
            {
                Console.Write("Enter category name (type exit for quit): ");
                string? categoryName = Console.ReadLine()?.Trim();

                if (categoryName is null || string.Equals(categoryName, "exit", StringComparison.OrdinalIgnoreCase)) return;

                Category? selectedCategory = null;

                ExecuteWithErrorHandling(() =>
                {
                    selectedCategory = _categoryService.SearchByName(categoryName)
                        .FirstOrDefault(category => string.Equals(
                            category.Name?.Trim(),
                            categoryName,
                            StringComparison.OrdinalIgnoreCase));

                    if (selectedCategory is null)
                    {
                        Console.WriteLine("Category not found.");
                    }
                });

                if (selectedCategory is null) continue;

                int categoryId = selectedCategory.Id;

                while (true)
                {
                    Console.Write("Enter new category name (type exit for quit): ");
                    string? newName = Console.ReadLine()?.Trim();

                    if (string.IsNullOrWhiteSpace(newName) || string.Equals(newName, "exit", StringComparison.OrdinalIgnoreCase)) return;

                    bool updated = false;

                    ExecuteWithErrorHandling(() =>
                    {
                        bool nameExists = _categoryService.SearchByName(newName)
                            .Any(category => string.Equals(
                                category.Name?.Trim(),
                                newName,
                                StringComparison.OrdinalIgnoreCase));

                        if (nameExists)
                        {
                            Console.WriteLine("Category name already exists.");
                            return;
                        }

                        _categoryService.Update(categoryId, new Category { Name = newName });
                        updated = true;
                    });

                    if (updated)
                    {
                        Console.WriteLine("Category updated.");
                        return;
                    }
                }
            }
        }
        public void DeleteCategory()
        {
            bool loop = true;
            ExecuteWithErrorHandling(() =>
            {
                var categories = _categoryService.GetAll();

                if (categories.Count == 0)
                {
                    Console.WriteLine("No categories.");
                    loop = false;
                    return;
                }
                foreach (var category in categories)
                {
                    Console.WriteLine($"{category.Id} - {category.Name} - {category.CreatedDate}");
                }
            });
            while (loop)
            {
                Console.Write("Enter category id (type exit for quit): ");
                string? categoryId = Console.ReadLine()?.Trim();

                if (categoryId is null || string.Equals(categoryId, "exit", StringComparison.OrdinalIgnoreCase)) return;
                if (!int.TryParse(categoryId, out int id) || id <= 0)
                {
                    Console.WriteLine("Enter correct id number.");
                    continue;
                }

                bool deleted = false;
                var category = _categoryService.GetById(id);

                if (category is null)
                {
                    Console.WriteLine("Category not found.");
                    continue;
                }
                if (category.Products.Count > 0)
                {
                    Console.WriteLine("Category's has products.");
                    continue;
                }
                ExecuteWithErrorHandling(() =>
                {
                    _categoryService.Delete(category.Id);
                    deleted = true;
                });

                if (deleted)
                {
                    Console.WriteLine("Category deleted.");
                    return;
                }
            }
        }
        public void SearchCategoriesByName()
        {
            while (true)
            {
                Console.Write("Enter category name (type exit for quit): ");
                string? categoryName = Console.ReadLine()?.Trim();

                if (categoryName is null || string.Equals(categoryName, "exit", StringComparison.OrdinalIgnoreCase)) return;

                bool found = false;

                ExecuteWithErrorHandling(() =>
                {
                    var categories = _categoryService.SearchByName(categoryName);

                    if (categories.Count == 0)
                    {
                        Console.WriteLine("No categories.");
                        return;
                    }

                    foreach (var category in categories)
                    {
                        Console.WriteLine($"{category.Id} - {category.Name} - {category.CreatedDate}");
                    }

                    found = true;
                });

                if (found) return;
            }
        }
        public void SortCategoriesByName()
        {
            ExecuteWithErrorHandling(() =>
            {
                var categories = _categoryService.SortCategoriesByName();

                if (categories.Count == 0)
                {
                    Console.WriteLine("No categories.");
                    return;
                }
                foreach (var category in categories)
                {
                    Console.WriteLine($"{category.Id} - {category.Name} - {category.CreatedDate}");
                }
            });
        }
        public void FilterProductsByCategoryName()
        {
            while (true)
            {
                Console.Write("Enter category name (type exit for quit): ");
                string? categoryName = Console.ReadLine()?.Trim();

                if (categoryName is null || string.Equals(categoryName, "exit", StringComparison.OrdinalIgnoreCase)) return;

                bool found = false;

                ExecuteWithErrorHandling(() =>
                {
                    var products = _categoryService.FilterProductsByCategoryName(categoryName);

                    if (products.Count == 0)
                    {
                        Console.WriteLine("No products.");
                        return;
                    }

                    foreach (var product in products)
                    {
                        Console.WriteLine(
                            $"{product.Id} - {product.Name} - Count: {product.Count} - Price: {product.Price} - CreatedDate: {product.CreatedDate} - CategoryName: {product.Category.Name}");
                    }

                    found = true;
                });

                if (found) return;
            }
        }
    }
}
