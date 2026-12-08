using Domain.Models;
using Service.Helpers.Extension;
using Service.Services;
using Service.Services.IServices;

namespace ShopApplication.Controllers
{
    public class ProductController : ConsoleOperation
    {
        private readonly IProductService _productService;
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

                while (true)
                {
                    Console.Write("Enter category name (type exit for quit): ");
                    string? categoryName = Console.ReadLine()?.Trim();

                    if (categoryName is null || string.Equals(categoryName, "exit", StringComparison.OrdinalIgnoreCase)) return;

                    //if (string.IsNullOrWhiteSpace(categoryName))
                    //{
                    //    Console.WriteLine("Category name cannot be empty.");
                    //    continue;
                    //}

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
                Console.Write("Enter the product name (type exit for quit): ");
                string? productName = Console.ReadLine()?.Trim();

                if (productName is null || string.Equals(productName, "exit", StringComparison.OrdinalIgnoreCase)) return;

                Product? selectedProduct = null;

                ExecuteWithErrorHandling(() =>
                {
                    selectedProduct = _productService.SearchByName(productName)
                        .FirstOrDefault(product => string.Equals(
                            product.Name?.Trim(),
                            productName,
                            StringComparison.OrdinalIgnoreCase));

                    if (selectedProduct is null)
                    {
                        Console.WriteLine("Product not found.");
                    }
                });

                if (selectedProduct is null) continue;

                int productId = selectedProduct.Id;

                string? newName;

                while (true)
                {
                    Console.Write("Enter the new product name (type exit for quit): ");
                    newName = Console.ReadLine()?.Trim();

                    if (newName is null || string.Equals(newName, "exit", StringComparison.OrdinalIgnoreCase)) return;

                    if (!string.IsNullOrWhiteSpace(newName))
                    {
                        break;
                    }

                    Console.WriteLine("Product name cannot be empty.");
                }

                int newCount;

                while (true)
                {
                    Console.Write("Enter the new count (type exit for quit): ");
                    string? input = Console.ReadLine()?.Trim();

                    if (input is null || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase)) return;

                    if (int.TryParse(input, out newCount) && newCount >= 0)
                    {
                        break;
                    }

                    Console.WriteLine("Enter correct count.");
                }

                decimal newPrice;

                while (true)
                {
                    Console.Write("Enter the new price (type exit for quit): ");
                    string? input = Console.ReadLine()?.Trim();

                    if (input is null ||
                        string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }

                    if (decimal.TryParse(input, out newPrice) && newPrice >= 0)
                    {
                        break;
                    }

                    Console.WriteLine("Enter correct price.");
                }

                while (true)
                {
                    Console.Write("Enter the category name (type exit for quit): ");
                    string? categoryName = Console.ReadLine()?.Trim();

                    if (categoryName is null ||
                        string.Equals(categoryName, "exit", StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(categoryName))
                    {
                        Console.WriteLine("Category name cannot be empty.");
                        continue;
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

                        _productService.Update(productId, new Product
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
                var product = _productService.GetById(id);
                if (product is null)
                {
                    throw new InvalidOperationException("Product not found.");
                }

                int categoryId = product.Category.Id;
                var category = _categoryService.GetById(categoryId) ?? product.Category;

                category.Products.RemoveAll(item => item.Id == id);

                ExecuteWithErrorHandling(() =>
                {
                    _productService.Delete(id);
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

                if (name is null ||
                    string.Equals(name, "exit", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Product name cannot be empty.");
                    continue;
                }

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