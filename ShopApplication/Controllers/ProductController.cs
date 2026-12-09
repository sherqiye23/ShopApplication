using Domain.Models;
using Service.Services;
using Service.Services.IServices;
using System.Globalization;
using System.Text.RegularExpressions;
using ShopApplication.UI;

namespace ShopApplication.Controllers
{
    public class ProductController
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
            ConsoleUi.RunOperation(() =>
            {
                var products = _productService.GetAll();

                if (products.Count == 0)
                {
                    ConsoleUi.Info("No products.");
                    return;
                }

                ConsoleUi.ProductTable(products);
            });
        }

        public void GetProductById()
        {
            while (true)
            {
                ConsoleUi.Prompt($"Enter product id ({ConsoleUi.BackHint}): ");
                string? input = ConsoleUi.ReadInput();

                if (input is null || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase)) return;

                if (!int.TryParse(input, out int id) || id <= 0)
                {
                    ConsoleUi.Error("Please enter correct id.");
                    continue;
                }

                bool found = false;

                ConsoleUi.RunOperation(() =>
                {
                    var product = _productService.GetById(id);

                    ConsoleUi.ProductTable([product]);

                    found = true;
                });

                if (found) return;
            }
        }

        public void CreateProduct()
        {
            while (true)
            {
                ConsoleUi.Prompt($"Enter product name ({ConsoleUi.BackHint}): ");
                string? name = ConsoleUi.ReadInput();

                if (name is null || string.Equals(name, "exit", StringComparison.OrdinalIgnoreCase)) return;

                if (string.IsNullOrWhiteSpace(name))
                {
                    ConsoleUi.Error("Product name cannot be empty.");
                    continue;
                }

                if (Regex.IsMatch(name, @"\d"))
                {
                    ConsoleUi.Error("Product name cannot contain digits.");
                    continue;
                }

                if (_productService.NameExists(name))
                {
                    ConsoleUi.Error("Product name already exists.");
                    continue;
                }

                int count;

                while (true)
                {
                    ConsoleUi.Prompt($"Enter product count ({ConsoleUi.BackHint}): ");
                    string? input = ConsoleUi.ReadInput();

                    if (input is null || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase)) return;

                    if (int.TryParse(input, out count) && count >= 0) break;

                    ConsoleUi.Error("Enter correct count.");
                }

                decimal price;

                while (true)
                {
                    ConsoleUi.Prompt($"Enter product price ({ConsoleUi.BackHint}): ");
                    string? input = ConsoleUi.ReadInput();

                    if (input is null || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase)) return;

                    if (TryParsePrice(input, out price)) break;

                    ConsoleUi.Error("Enter correct price.");
                }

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
                while (true)
                {
                    ConsoleUi.Prompt($"Enter category name ({ConsoleUi.BackHint}): ");
                    string? categoryName = ConsoleUi.ReadInput();

                    if (categoryName is null || string.Equals(categoryName, "exit", StringComparison.OrdinalIgnoreCase)) return;

                    bool created = false;

                    ConsoleUi.RunOperation(() =>
                    {
                        var category = _categoryService.SearchByName(categoryName)
                            .FirstOrDefault(item => string.Equals(
                                item.Name?.Trim(),
                                categoryName,
                                StringComparison.OrdinalIgnoreCase));

                        if (category is null)
                        {
                            ConsoleUi.Error("Category not found.");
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
                        ConsoleUi.Success("Product created.");
                        return;
                    }
                }
            }
        }

        public void UpdateProduct()
        {
            bool loop = true;
            ConsoleUi.RunOperation(() =>
            {
                var products = _productService.GetAll();

                if (products.Count == 0)
                {
                    ConsoleUi.Info("No products.");
                    loop = false;
                    return;
                }

                ConsoleUi.ProductTable(products);
            });
            while (loop)
            {
                ConsoleUi.Prompt($"Enter the product id ({ConsoleUi.BackHint}): ");
                string? productId = ConsoleUi.ReadInput();

                if (productId is null || string.Equals(productId, "exit", StringComparison.OrdinalIgnoreCase)) return;
                if (!int.TryParse(productId, out int id) || id <= 0)
                {
                    ConsoleUi.Error("Please enter number greater than 0.");
                    continue;
                }
                Product? selectedProduct = null;

                ConsoleUi.RunOperation(() =>
                {
                    selectedProduct = _productService.GetById(id);

                    if (selectedProduct is null)
                    {
                        ConsoleUi.Error("Product not found.");
                    }
                });

                if (selectedProduct is null) continue;

                string? newName;

                while (true)
                {
                    ConsoleUi.Prompt($"Enter new product name (Enter keeps {selectedProduct.Name}, {ConsoleUi.BackHint}): ");
                    newName = ConsoleUi.ReadInput();

                    if (newName is null || string.Equals(newName, "exit", StringComparison.OrdinalIgnoreCase)) return;
                    if (string.IsNullOrWhiteSpace(newName))
                    {
                        newName = selectedProduct.Name;
                    }

                    if (Regex.IsMatch(newName, @"\d"))
                    {
                        ConsoleUi.Error("Product name cannot contain digits.");
                        continue;
                    }

                    if (_productService.NameExists(newName, id))
                    {
                        ConsoleUi.Error("Product name already exists.");
                        continue;
                    }

                    break;
                }

                int newCount;

                while (true)
                {
                    ConsoleUi.Prompt($"Enter new count (Enter keeps {selectedProduct.Count}, {ConsoleUi.BackHint}): ");
                    string? input = ConsoleUi.ReadInput();

                    if (input is null || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase)) return;

                    if (string.IsNullOrWhiteSpace(input))
                    {
                        newCount = selectedProduct.Count;
                        break;
                    }

                    if (int.TryParse(input, out newCount) && newCount >= 0)
                    {
                        break;
                    }

                    ConsoleUi.Error("Enter correct count.");
                }

                decimal newPrice;

                while (true)
                {
                    ConsoleUi.Prompt($"Enter new price (Enter keeps {selectedProduct.Price}, {ConsoleUi.BackHint}): ");
                    string? input = ConsoleUi.ReadInput();

                    if (input is null || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(input))
                    {
                        newPrice = selectedProduct.Price;
                        break;
                    }

                    if (TryParsePrice(input, out newPrice))
                    {
                        break;
                    }

                    ConsoleUi.Error("Enter correct price.");
                }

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
                while (true)
                {
                    ConsoleUi.Prompt($"Enter category name (Enter keeps {selectedProduct.Category.Name}, {ConsoleUi.BackHint}): ");
                    string? categoryName = ConsoleUi.ReadInput();

                    if (categoryName is null || string.Equals(categoryName, "exit", StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(categoryName))
                    {
                        categoryName = selectedProduct.Category.Name;
                    }

                    bool updated = false;

                    ConsoleUi.RunOperation(() =>
                    {
                        var category = _categoryService.SearchByName(categoryName)
                            .FirstOrDefault(item => string.Equals(
                                item.Name?.Trim(),
                                categoryName,
                                StringComparison.OrdinalIgnoreCase));

                        if (category is null)
                        {
                            ConsoleUi.Error("Category not found.");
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
                        ConsoleUi.Success("Product updated.");
                        return;
                    }
                }
            }
        }

        public void DeleteProduct()
        {
            bool loop = true;
            ConsoleUi.RunOperation(() =>
            {
                var products = _productService.GetAll();

                if (products.Count == 0)
                {
                    ConsoleUi.Info("No products.");
                    loop = false;
                    return;
                }

                ConsoleUi.ProductTable(products);
            });
            while (loop)
            {
                ConsoleUi.Prompt($"Enter the product id ({ConsoleUi.BackHint}): ");
                string? input = ConsoleUi.ReadInput();

                if (input is null ||
                    string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                if (!int.TryParse(input, out int id) || id <= 0)
                {
                    ConsoleUi.Error("Enter correct id number.");
                    continue;
                }

                bool deleted = false;
                ConsoleUi.RunOperation(() =>
                {
                    var product = _productService.GetById(id);
                    _productService.Delete(id);
                    product.Category.Products.RemoveAll(item => item.Id == id);
                    deleted = true;
                });

                if (deleted)
                {
                    ConsoleUi.Success("Product deleted.");
                    return;
                }
            }
        }

        public void SearchProductsByName()
        {
            while (true)
            {
                ConsoleUi.Prompt($"Enter product name ({ConsoleUi.BackHint}): ");
                string? name = ConsoleUi.ReadInput();

                if (name is null || string.Equals(name, "exit", StringComparison.OrdinalIgnoreCase)) return;

                bool found = false;

                ConsoleUi.RunOperation(() =>
                {
                    var products = _productService.SearchByName(name);

                    if (products.Count == 0)
                    {
                        ConsoleUi.Info("No products found.");
                        return;
                    }

                    ConsoleUi.ProductTable(products);

                    found = true;
                });

                if (found)
                {
                    return;
                }
            }
        }

        private static bool TryParsePrice(string input, out decimal price)
        {
            const NumberStyles style = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            return decimal.TryParse(input.Replace(',', '.'), style, CultureInfo.InvariantCulture, out price)
                && price >= 0;
        }

        public void SortProductsByPrice()
        {
            ConsoleUi.RunOperation(() =>
            {
                var products = _productService.SortProductsByPrice();

                if (products.Count == 0)
                {
                    ConsoleUi.Info("No products.");
                    return;
                }

                ConsoleUi.ProductTable(products);
            });
        }
    }
}