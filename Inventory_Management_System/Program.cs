using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace InventorySystem
{
    // MODELS

    class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Category(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }

    class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Supplier(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }

    class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Category Category { get; set; }
        public Supplier Supplier { get; set; }
        public int Stock { get; set; }
        public double Price { get; set; }

        public Product(int id, string name, Category category, Supplier supplier, int stock, double price)
        {
            Id = id;
            Name = name;
            Category = category;
            Supplier = supplier;
            Stock = stock;
            Price = price;
        }
    }

    class User
    {
        public string Username { get; set; }

        public User(string username)
        {
            Username = username;
        }
    }

    class TransactionRecord
    {
        public string ProductName { get; set; }
        public string Type { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; }

        public TransactionRecord(string productName, string type, int quantity)
        {
            ProductName = productName;
            Type = type;
            Quantity = quantity;
            Date = DateTime.Now;
        }
    }

    // MAIN PROGRAM

    class Program
    {
        static List<Category> categories = new List<Category>();
        static List<Supplier> suppliers = new List<Supplier>();
        static List<Product> products = new List<Product>();
        static List<TransactionRecord> transactions = new List<TransactionRecord>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n=== INVENTORY SYSTEM ===");
                Console.WriteLine("1. Add Category");
                Console.WriteLine("2. Add Supplier");
                Console.WriteLine("3. Add Product");
                Console.WriteLine("4. View Products");
                Console.WriteLine("5. Search Product");
                Console.WriteLine("6. Update Product");
                Console.WriteLine("7. Delete Product");
                Console.WriteLine("8. Restock Product");
                Console.WriteLine("9. Deduct Stock");
                Console.WriteLine("10. View Transactions");
                Console.WriteLine("11. Low Stock Items");
                Console.WriteLine("12. Total Inventory Value");
                Console.WriteLine("0. Exit");

                int choice = GetValidInt("Choose: ");

                switch (choice)
                {
                    case 1: AddCategory(); break;
                    case 2: AddSupplier(); break;
                    case 3: AddProduct(); break;
                    case 4: ViewProducts(); break;
                    case 5: SearchProduct(); break;
                    case 6: UpdateProduct(); break;
                    case 7: DeleteProduct(); break;
                    case 8: Restock(); break;
                    case 9: Deduct(); break;
                    case 10: ViewTransactions(); break;
                    case 11: LowStock(); break;
                    case 12: TotalValue(); break;
                    case 0: return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }

        // Validates integer input

        static int GetValidInt(string message)
        {
            int value;
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out value) && value >= 0)
                    return value;

                Console.WriteLine("Invalid number. Enter a valid positive integer.");
            }
        }

        // Validates decimal input
        static double GetValidDouble(string message)
        {
            double value;
            while (true)
            {
                Console.Write(message);
                if (double.TryParse(Console.ReadLine(), out value) && value >= 0)
                    return value;

                Console.WriteLine("Invalid input. Enter a valid positive number.");
            }
        }

        // Validates string input
        static string GetValidString(string message)
        {
            string input;
            while (true)
            {
                Console.Write(message);
                input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("[ERROR] Input cannot be empty.");
                    continue;
                }

                if (Regex.IsMatch(input, @"^\d+$")){
                    Console.WriteLine("[ERROR] Input cannot be numbers.");
                    continue;
                }
                return input;
            }
        }

        // FEATURES

        static void AddCategory()
        {
            string name = GetValidString("Category Name: ");

            if (categories.Any(c => c.Name.ToLower() == name.ToLower()))
            {
                Console.WriteLine("Category already exists.");
                return;
            }

            categories.Add(new Category(categories.Count + 1, name));
            Console.WriteLine("Category added!");

            if (categories.Count == 0)
            {
                Console.WriteLine("[ERROR] No categories available.");
                return;
            }
        }

        static void AddSupplier()
        {
            string name = GetValidString("Supplier Name: ");

            if (suppliers.Any(s => s.Name.ToLower() == name.ToLower()))
            {
                Console.WriteLine("Supplier already exists.");
                return;
            }

            suppliers.Add(new Supplier(suppliers.Count + 1, name));
            Console.WriteLine("Supplier added!");
        }

        static void AddProduct()
        {
            try
            {
                if (categories.Count == 0 || suppliers.Count == 0)
                {
                    Console.WriteLine("Add category and supplier first.");
                    return;
                }

                string name = GetValidString("Product Name: ");

                if (products.Any(p => p.Name.ToLower() == name.ToLower()))
                {
                    Console.WriteLine("Product already exists.");
                    return;
                }

                Console.WriteLine("\nCategories:");
                ViewCategories();
                int catId = GetValidInt("Select Category ID: ");
                var category = categories.FirstOrDefault(c => c.Id == catId);

                if (category == null)
                {
                    Console.WriteLine("Invalid category.");
                    return;
                }

                Console.WriteLine("\nSuppliers:");
                ViewSuppliers();
                int supId = GetValidInt("Select Supplier ID: ");
                var supplier = suppliers.FirstOrDefault(s => s.Id == supId);

                if (supplier == null)
                {
                    Console.WriteLine("Invalid supplier.");
                    return;
                }

                int stock = GetValidInt("Stock: ");
                double price = GetValidDouble("Price: ");

                products.Add(new Product(products.Count + 1, name, category, supplier, stock, price));

                Console.WriteLine("Product added successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static void ViewProducts()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("No products available.");
                return;
            }

            foreach (var p in products)
            {
                Console.WriteLine($"{p.Id} | {p.Name} | {p.Category?.Name} | {p.Supplier?.Name} | Stock: {p.Stock} | Price: {p.Price}");
            }
        }

        static void SearchProduct()
        {
            string name = GetValidString("Search product name: ");

            var results = products
                .Where(p => p.Name.ToLower().Contains(name.ToLower()))
                .ToList();

            if (results.Count == 0)
            {
                Console.WriteLine("No products found.");
                return;
            }

            foreach (var p in results)
            {
                Console.WriteLine($"{p.Name} | Stock: {p.Stock} | Price: {p.Price}");
            }
        }

        static void UpdateProduct()
        {
            int id = GetValidInt("Product ID: ");
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                Console.WriteLine(" [ERROR] Product not found.");
                return;
            }

            string newName = GetValidString("New Name: ");
            
            if(products.Any(p => p.Name.ToLower() == newName.ToLower() && p.Id != id))
            {
                Console.WriteLine("[ERROR] Product name already exists.");
                return;
            }

            double newPrice = GetValidDouble("New Price: ");

            product.Name = newName;
            product.Price = newPrice;

            Console.WriteLine("Product updated!");
        }

        static void DeleteProduct()
        {
            int id = GetValidInt("Product ID: ");
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }

            products.Remove(product);
            Console.WriteLine("Product deleted!");
        }

        static void Restock()
        {
            int id = GetValidInt("Product ID: ");
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }

            int qty;
            while (true)
            {
                qty = GetValidInt("Quantity to add: ");

                if (qty == 0)
                {
                    Console.WriteLine("[ERROR] Quantity must be greater than 0.");
                    continue;
                }
                break;
            }

            product.Stock += qty;
            transactions.Add(new TransactionRecord(product.Name, "Restock", qty));

            Console.WriteLine("Stock increased!");
        }

        static void Deduct()
        {
            int id = GetValidInt("Product ID: ");
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }

            int qty;
            while (true)
            {
                qty = GetValidInt("Quantity to deduct: ");
                if (qty == 0)
                {
                    Console.WriteLine("[ERROR] Quantity must be greater than 0.");
                    continue;
                }
                break;
            }

            if (qty > product.Stock)
            {
                Console.WriteLine("Not enough stock.");
                return;
            }

            product.Stock -= qty;
            transactions.Add(new TransactionRecord(product.Name, "Deduct", qty));

            Console.WriteLine("Stock deducted!");
        }

        static void ViewTransactions()
        {
            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions yet.");
                return;
            }

            foreach (var t in transactions)
            {
                Console.WriteLine($"{t.ProductName} | {t.Type} | {t.Quantity} | {t.Date}");
            }
        }

        static void LowStock()
        {
            var low = products.Where(p => p.Stock < 5).ToList();

            if (low.Count == 0)
            {
                Console.WriteLine("No low stock items.");
                return;
            }

            foreach (var p in low)
            {
                Console.WriteLine($"{p.Name} LOW STOCK: {p.Stock}");
            }
        }

        static void TotalValue()
        {
            double total = products.Sum(p => p.Stock * p.Price);
            Console.WriteLine($"Total Inventory Value: {total}");
        }

        // HELPERS

        static void ViewCategories()
        {
            foreach (var c in categories)
            {
                Console.WriteLine($"{c.Id} - {c.Name}");
            }
        }

        static void ViewSuppliers()
        {
            foreach (var s in suppliers)
            {
                Console.WriteLine($"{s.Id} - {s.Name}");
            }
        }
    }
}