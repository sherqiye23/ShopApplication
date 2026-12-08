using Domain.Models;
using Service.Helpers.Extension;
using Service.Services;
using Service.Services.IServices;
using System.Text.RegularExpressions;

namespace ShopApplication.Controllers
{
    public class ProductController : ConsoleOperation
    {
        private readonly ProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController()
        {
            _productService = new ProductService();
            _categoryService = new CategoryService();
        }

        public void GetAllProducts()
        {
            ExecuteWithErrorHandling(() =>
            {
                var products = _productService.GetAll();

                if (products.Count == 0)
                {
                    Console.WriteLine("No products.");
                    return;
                }

                foreach (var product in products)
                {
                    Console.WriteLine(
                        $"{product.Id} - Name: {product.Name} - Count: {product.Count} - " +
                        $"Price: {product.Price} - Category: {product.Category.Name} - {product.CreatedDate}");
                }
            });
        }

        public void GetProductById()
        {
            while (true)
            {
                Console.Write("Enter product id (type exit for quit): ");
                string? input = Console.ReadLine()?.Trim();

                if (input is null || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase)) return;

                if (!int.TryParse(input, out int id) || id <= 0)
                {
                    Console.WriteLine("Please enter correct id.");
                    continue;
                }

                bool found = false;

                ExecuteWithErrorHandling(() =>
                {
                    var product = _productService.GetById(id);

                    Console.WriteLine(
                        $"{product.Id} - {product.Name} - Count: {product.Count} - " +
                        $"Price: {product.Price} - Category: {product.Category.Name} - " +
                        $"Created: {product.CreatedDate}");

                    found = true;
                });

                if (found) return;
            }
        }

        public void CreateProduct()
        {
            while (true)
            {
                Console.Write("Enter product name (type exit for quit): ");
                string? name = Console.ReadLine()?.Trim();

                if (name is null || string.Equals(name, "exit", StringComparison.OrdinalIgnoreCase)) return;

                if (Regex.IsMatch(name, @"\d"))
                {
                    Console.WriteLine("Product name cannot contain digits.");
                    continue;
                }

                if (_productService.NameExists(name))
                {
                    Console.WriteLine("Product name already exists.");
                    continue;
                }

                int count;

                while (true)
                {
                    Console.Write("Enter product count (type exit for quit): ");
                    string? input = Console.ReadLine()?.Trim();

                    if (input is null || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase)) return;

                    if (int.TryParse(input, out count) && count >= 0) break;

                    Console.WriteLine("Enter correct count.");
                }

                decimal price;

                while (true)
                {
                    Console.Write("Enter product price (type exit for quit): ");
                    string? input = Console.ReadLine()?.Trim();

                    if (input is null || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase)) return;

                    if (decimal.TryParse(input, out price) && price >= 0) break;

                    Console.WriteLine("Enter correct price.");
                }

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
                while (true)
                {
                    Console.Write("Enter category name (type exit for quit): ");
                    string? categoryName = Console.ReadLine()?.Trim();

                    if (categoryName is null || string.Equals(categoryName, "exit", StringComparison.OrdinalIgnoreCase)) return;

                    bool created = false;

                    ExecuteWithErrorHandling(() =>
                    {
                        var category = _categoryService.SearchByName(categoryName)
                            .FirstOrDefault(item => string.Equals(
                                item.Name?.Trim(),
                                categoryName,
                                StringComparison.OrdinalIgnoreCase));

                        if (category is null)
                        {
                            Console.WriteLine("Category not found.");
                            return;
                        }

                        _productService.Create(new Product
                        {
                            Name = name,
                            Count = count,
                            Price = price,
                            Category = category
                        });

                        created = true;
                    });

                    if (created)
                    {
                        Console.WriteLine("Product created.");
                        return;
                    }
                }
            }
        }

        public void UpdateProduct()
        {
            bool loop = true;
            ExecuteWithErrorHandling(() =>
            {
                var products = _productService.GetAll();

                if (products.Count == 0)
                {
                    Console.WriteLine("No products.");
                    loop = false;
                    return;
                }

                foreach (var product in products)
                {
                    Console.WriteLine(
                        $"{product.Id} - Name: {product.Name} - Count: {product.Count} - " +
                        $"Price: {product.Price} - Category: {product.Category.Name} - {product.CreatedDate}");
                }
            });
            while (loop)
            {
                Console.Write("Enter the product id (type exit for quit): ");
                string? productId = Console.ReadLine()?.Trim();

                if (productId is null || string.Equals(productId, "exit", StringComparison.OrdinalIgnoreCase)) return;
                if (!int.TryParse(productId, out int id) || id <= 0)
                {
                    Console.WriteLine("Please enter number greater than 0.");
                    continue;
                }
                Product? selectedProduct = null;

                ExecuteWithErrorHandling(() =>
                {
                    selectedProduct = _productService.GetById(id);

                    if (selectedProduct is null)
                    {
                        Console.WriteLine("Product not found.");
                    }
                });

                if (selectedProduct is null) continue;

                string? newName;

                while (true)
                {
                    Console.Write($"Enter new product name (Enter keeps {selectedProduct.Name}, exit for quit): ");
                    newName = Console.ReadLine()?.Trim();

                    if (newName is null || string.Equals(newName, "exit", StringComparison.OrdinalIgnoreCase)) return;
                    if (string.IsNullOrWhiteSpace(newName))
                    {
                        newName = selectedProduct.Name;
                    }

                    if (Regex.IsMatch(newName, @"\d"))
                    {
                        Console.WriteLine("Product name cannot contain digits.");
                        continue;
                    }

                    if (_productService.NameExists(newName, id))
                    {
                        Console.WriteLine("Product name already exists.");
                        continue;
                    }

                    break;
                }

                int newCount;

                while (true)
                {
                    Console.Write($"Enter new count (Enter keeps {selectedProduct.Count}, exit for quit): ");
                    string? input = Console.ReadLine()?.Trim();

                    if (string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase)) return;

                    if (string.IsNullOrWhiteSpace(input))
                    {
                        newCount = selectedProduct.Count;
                        break;
                    }

                    if (int.TryParse(input, out newCount) && newCount >= 0)
                    {
                        break;
                    }

                    Console.WriteLine("Enter correct count.");
                }

                decimal newPrice;

                while (true)
                {
                    Console.Write($"Enter new price (Enter keeps {selectedProduct.Price}, exit for quit): ");
                    string? input = Console.ReadLine()?.Trim();

                    if (string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(input))
                    {
                        newPrice = selectedProduct.Price;
                        break;
                    }

                    if (decimal.TryParse(input, out newPrice) && newPrice >= 0)
                    {
                        break;
                    }

                    Console.WriteLine("Enter correct price.");
                }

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
                while (true)
                {
                    Console.Write($"Enter category name (Enter keeps {selectedProduct.Category.Name}, exit for quit): ");
                    string? categoryName = Console.ReadLine()?.Trim();

                    if (categoryName is null || string.Equals(categoryName, "exit", StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(categoryName))
                    {
                        categoryName = selectedProduct.Category.Name;
                    }

                    bool updated = false;

                    ExecuteWithErrorHandling(() =>
                    {
                        var category = _categoryService.SearchByName(categoryName)
                            .FirstOrDefault(item => string.Equals(
                                item.Name?.Trim(),
                                categoryName,
                                StringComparison.OrdinalIgnoreCase));

                        if (category is null)
                        {
                            Console.WriteLine("Category not found.");
                            return;
                        }

                        _productService.Update(id, new Product
                        {
                            Name = newName,
                            Count = newCount,
                            Price = newPrice,
                            Category = category
                        });

                        updated = true;
                    });

                    if (updated)
                    {
                        Console.WriteLine("Product updated.");
                        return;
                    }
                }
            }
        }

        public void DeleteProduct()
        {
            bool loop = true;
            ExecuteWithErrorHandling(() =>
            {
                var products = _productService.GetAll();

                if (products.Count == 0)
                {
                    Console.WriteLine("No products.");
                    loop = false;
                    return;
                }

                foreach (var product in products)
                {
                    Console.WriteLine(
                        $"{product.Id} - Name: {product.Name} - Count: {product.Count} - " +
                        $"Price: {product.Price} - Category: {product.Category.Name} - {product.CreatedDate}");
                }
            });
            while (loop)
            {
                Console.Write("Enter the product id (type exit for quit): ");
                string? input = Console.ReadLine()?.Trim();

                if (input is null ||
                    string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                if (!int.TryParse(input, out int id) || id <= 0)
                {
                    Console.WriteLine("Enter correct id number.");
                    continue;
                }

                bool deleted = false;
                ExecuteWithErrorHandling(() =>
                {
                    var product = _productService.GetById(id);
                    _productService.Delete(id);
                    product.Category.Products.RemoveAll(item => item.Id == id);
                    deleted = true;
                });

                if (deleted)
                {
                    Console.WriteLine("Product deleted.");
                    return;
                }
            }
        }

        public void SearchProductsByName()
        {
            while (true)
            {
                Console.Write("Enter product name (type exit for quit): ");
                string? name = Console.ReadLine()?.Trim();

                if (name is null || string.Equals(name, "exit", StringComparison.OrdinalIgnoreCase)) return;

                bool found = false;

                ExecuteWithErrorHandling(() =>
                {
                    var products = _productService.SearchByName(name);

                    if (products.Count == 0)
                    {
                        Console.WriteLine("No products found.");
                        return;
                    }

                    foreach (var product in products)
                    {
                        Console.WriteLine(
                            $"{product.Id} - {product.Name} - Count: {product.Count} - " +
                            $"Price: {product.Price} - Category: {product.Category.Name} - {product.CreatedDate}");
                    }

                    found = true;
                });

                if (found)
                {
                    return;
                }
            }
        }

        public void SortProductsByPrice()
        {
            ExecuteWithErrorHandling(() =>
            {
                var products = _productService.SortProductsByPrice();

                if (products.Count == 0)
                {
                    Console.WriteLine("No products.");
                    return;
                }

                foreach (var product in products)
                {
                    Console.WriteLine(
                        $"{product.Id} - {product.Name} - Count: {product.Count} - " +
                        $"Price: {product.Price} - Category: {product.Category.Name} - {product.CreatedDate}");
                }
            });
        }
    }
}
