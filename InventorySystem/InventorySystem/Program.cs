using InventorySystem.Models;
using InventorySystem.Services;

//  Entry Point of CLI-BASED INVENTORY MANAGEMENT SYSTEM
class Program
{
    private static readonly InventoryManager Manager = new InventoryManager();

    static void Main(string[] args)
    {
        Console.Title = "CLI Inventory Management System\n";
        ShowBanner();

        bool running = true;
        while (running)
        {
            if (Manager.CurrentUser == null)
                running = ShowLoginScreen();
            else
                ShowMainMenu();
        }

        Clr(ConsoleColor.Cyan);
        Console.WriteLine("Thank you for using Inventory Management System. Goodbye!\n");
        Console.ResetColor();
        Console.ReadKey(true);
    }

    //  DISPLAY & INPUT HELPERS
    static void ShowBanner()
    {
        Console.Clear();
        Clr(ConsoleColor.Cyan);
        Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
        Console.WriteLine("║       CLI-BASED INVENTORY MANAGEMENT SYSTEM  v1.0        ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
        Console.ResetColor();
    }

    static void Header(string title)
    {
        Console.WriteLine();
        Clr(ConsoleColor.Yellow);
        Console.WriteLine($"  ╔═══ {title.ToUpper()} ");
        Console.ResetColor();
    }

    static void Sep() =>
        Console.WriteLine("  " + new string('─', 62));

    static void Ok(string msg)
    {
        Clr(ConsoleColor.Green);
        Console.WriteLine($"\n  ✔  {msg}");
        Console.ResetColor();
    }

    static void Err(string msg)
    {
        Clr(ConsoleColor.Red);
        Console.WriteLine($"\n  ✘  ERROR: {msg}");
        Console.ResetColor();
    }

    static void Warn(string msg)
    {
        Clr(ConsoleColor.Yellow);
        Console.WriteLine($"\n  ⚠  {msg}");
        Console.ResetColor();
    }

    static void Pause()
    {
        Console.WriteLine("\n  Press any key to continue...");
        Console.ReadKey(true);
    }

    static void Clr(ConsoleColor c) => Console.ForegroundColor = c;

    static string Ask(string prompt)
    {
        Console.Write($"  {prompt}: ");
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    static int AskInt(string prompt)
    {
        while (true)
        {
            string raw = Ask(prompt);
            if (int.TryParse(raw, out int val))
                return val;
            Err("Please enter a valid whole number.");
        }
    }

    static decimal AskDecimal(string prompt)
    {
        while (true)
        {
            string raw = Ask(prompt);
            if (decimal.TryParse(raw, out decimal val) && val >= 0)
                return val;
            Err("Please enter a valid non-negative number (e.g. 149.99).");
        }
    }

    //  LOGIN & USER AUTHENTICATION
    static bool ShowLoginScreen()
    {
        ShowBanner();
        Header("User Login");
        Console.WriteLine("  Default Admin → username: admin  |  password: admin123");
        Console.WriteLine("  Type 'exit' as username to quit.\n");

        try
        {
            string username = Ask("Username");
            if (username.Equals("exit", StringComparison.OrdinalIgnoreCase))
                return false;

            Console.Write("  Password: ");
            string password = ReadMasked();

            if (Manager.Login(username, password))
            {
                Ok($"Welcome, {Manager.CurrentUser!.Username}! Role: {Manager.CurrentUser.Role}");
                Pause();
            }
            else
            {
                Err("Invalid username or password.");
                Pause();
            }
        }
        catch (Exception ex) { Err(ex.Message); Pause(); }

        return true; // keep the app running
    }

    static string ReadMasked()
    {
        var pwd = string.Empty;
        ConsoleKey key;
        do
        {
            var ki = Console.ReadKey(intercept: true);
            key = ki.Key;
            if (key == ConsoleKey.Backspace && pwd.Length > 0)
            {
                Console.Write("\b \b");
                pwd = pwd[..^1];
            }
            else if (!char.IsControl(ki.KeyChar))
            {
                Console.Write('*');
                pwd += ki.KeyChar;
            }
        } while (key != ConsoleKey.Enter);
        Console.WriteLine();
        return pwd;
    }

    //  MAIN MENU & NAVIGATION
    static void ShowMainMenu()
    {
        Console.Clear();
        ShowBanner();
        Clr(ConsoleColor.DarkCyan);
        Console.WriteLine($"  Logged in as: {Manager.CurrentUser!.Username}  |  Role: {Manager.CurrentUser.Role}");
        Console.ResetColor();
        Sep();
        Console.WriteLine("  MAIN MENU");
        Sep();
        Console.WriteLine("  [1]  Category Management");
        Console.WriteLine("  [2]  Supplier Management");
        Console.WriteLine("  [3]  Product Management");
        Console.WriteLine("  [4]  Stock Management  (Restock / Deduct)");
        Console.WriteLine("  [5]  Reports & Analytics");
        Console.WriteLine("  [0]  Logout");
        Sep();

        switch (Ask("Choice").Trim())
        {
            case "1": CategoryMenu(); break;
            case "2": SupplierMenu(); break;
            case "3": ProductMenu();  break;
            case "4": StockMenu();    break;
            case "5": ReportsMenu();  break;
            case "0":
                Manager.Logout();
                Ok("Logged out successfully.");
                Pause();
                break;
            default:
                Err("Invalid option. Please enter a number from the menu.");
                Pause();
                break;
        }
    }

    //  CATEGORY MANAGEMENT 
    static void CategoryMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.Clear();
            ShowBanner();
            Header("Category Management");
            Sep();
            Console.WriteLine("  [1]  Add Category");
            Console.WriteLine("  [2]  View All Categories");
            Console.WriteLine("  [0]  Back");
            Sep();

            switch (Ask("Choice"))
            {
                case "1": AddCategory(); break;
                case "2": ViewCategories(); break;
                case "0": back = true; break;
                default: Err("Invalid option."); Pause(); break;
            }
        }
    }

    static void AddCategory()
    {
        Header("Add New Category");
        try
        {
            string name = Ask("Category Name");
            if (string.IsNullOrWhiteSpace(name)) { Err("Name cannot be empty."); Pause(); return; }

            string desc = Ask("Description (optional)");
            Manager.AddCategory(name, desc);
            Ok($"Category '{name}' added successfully!");
        }
        catch (Exception ex) { Err(ex.Message); }
        Pause();
    }

    static void ViewCategories()
    {
        Header("All Categories");
        var list = Manager.GetAllCategories();
        if (list.Count == 0) { Console.WriteLine("\n  No categories found."); }
        else
        {
            Sep();
            Console.WriteLine($"  {"ID",-6} {"Name",-25} {"Description"}");
            Sep();
            foreach (var c in list)
                Console.WriteLine($"  {c.Id,-6} {c.Name,-25} {c.Description}");
            Sep();
            Console.WriteLine($"  Total: {list.Count} category/ies");
        }
        Pause();
    }

    //  SUPPLIER MANAGEMENT  
    static void SupplierMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.Clear();
            ShowBanner();
            Header("Supplier Management");
            Sep();
            Console.WriteLine("  [1]  Add Supplier");
            Console.WriteLine("  [2]  View All Suppliers");
            Console.WriteLine("  [0]  Back");
            Sep();

            switch (Ask("Choice"))
            {
                case "1": AddSupplier(); break;
                case "2": ViewSuppliers(); break;
                case "0": back = true; break;
                default: Err("Invalid option."); Pause(); break;
            }
        }
    }

    static void AddSupplier()
    {
        Header("Add New Supplier");
        try
        {
            string name    = Ask("Supplier Name");
            if (string.IsNullOrWhiteSpace(name)) { Err("Name cannot be empty."); Pause(); return; }
            string contact = Ask("Contact Person");
            string phone   = Ask("Phone Number");
            string email   = Ask("Email Address");

            Manager.AddSupplier(name, contact, phone, email);
            Ok($"Supplier '{name}' added successfully!");
        }
        catch (Exception ex) { Err(ex.Message); }
        Pause();
    }

    static void ViewSuppliers()
    {
        Header("All Suppliers");
        var list = Manager.GetAllSuppliers();
        if (list.Count == 0) { Console.WriteLine("\n  No suppliers found."); }
        else
        {
            Sep();
            Console.WriteLine($"  {"ID",-6} {"Name",-22} {"Contact Person",-20} {"Phone",-15} {"Email"}");
            Sep();
            foreach (var s in list)
                Console.WriteLine($"  {s.Id,-6} {s.Name,-22} {s.ContactPerson,-20} {s.Phone,-15} {s.Email}");
            Sep();
            Console.WriteLine($"  Total: {list.Count} supplier(s)");
        }
        Pause();
    }

    //  PRODUCT MANAGEMENT
    static void ProductMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.Clear();
            ShowBanner();
            Header("Product Management");
            Sep();
            Console.WriteLine("  [1]  Add Product");
            Console.WriteLine("  [2]  View All Products");
            Console.WriteLine("  [3]  Search Product");
            Console.WriteLine("  [4]  Update Product");
            Console.WriteLine("  [5]  Delete Product");
            Console.WriteLine("  [0]  Back");
            Sep();

            switch (Ask("Choice"))
            {
                case "1": AddProduct();    break;
                case "2": ViewProducts();  break;
                case "3": SearchProduct(); break;
                case "4": UpdateProduct(); break;
                case "5": DeleteProduct(); break;
                case "0": back = true; break;
                default: Err("Invalid option."); Pause(); break;
            }
        }
    }

    static void AddProduct()
    {
        Header("Add New Product");
        try
        {
            var cats = Manager.GetAllCategories();
            var sups = Manager.GetAllSuppliers();

            if (cats.Count == 0) { Err("No categories found. Please add a category first."); Pause(); return; }
            if (sups.Count == 0) { Err("No suppliers found. Please add a supplier first."); Pause(); return; }

            Console.WriteLine("\n  Available Categories:");
            foreach (var c in cats)
                Console.WriteLine($"    [{c.Id}] {c.Name}");

            Console.WriteLine("\n  Available Suppliers:");
            foreach (var s in sups)
                Console.WriteLine($"    [{s.Id}] {s.Name}");

            Console.WriteLine();
            string  name      = Ask("Product Name");
            if (string.IsNullOrWhiteSpace(name)) { Err("Product name cannot be empty."); Pause(); return; }
            int     catId     = AskInt("Category ID");
            int     supId     = AskInt("Supplier ID");
            decimal price     = AskDecimal("Unit Price");
            int     qty       = AskInt("Initial Quantity");
            int     threshold = AskInt("Low Stock Threshold");

            Manager.AddProduct(name, catId, supId, price, qty, threshold);
            Ok($"Product '{name}' added successfully!");
        }
        catch (Exception ex) { Err(ex.Message); }
        Pause();
    }

    static void ViewProducts()
    {
        Header("All Products");
        var list = Manager.GetAllProducts();
        if (list.Count == 0) { Console.WriteLine("\n  No products found."); }
        else
        {
            Sep();
            Console.WriteLine($"  {"ID",-5} {"Name",-24} {"Category",-16} {"Supplier",-16} {"Price",9} {"Qty",6} {"Total Value",13} {"Status"}");
            Sep();
            foreach (var p in list)
            {
                var cat = Manager.GetCategoryById(p.CategoryId);
                var sup = Manager.GetSupplierById(p.SupplierId);
                Console.ForegroundColor = p.IsLowStock ? ConsoleColor.Red : ConsoleColor.White;
                Console.WriteLine(
                    $"  {p.Id,-5} {p.Name,-24} {(cat?.Name ?? "N/A"),-16} {(sup?.Name ?? "N/A"),-16}" +
                    $" {p.Price,9:N2} {p.Quantity,6} {p.TotalValue,13:N2} {(p.IsLowStock ? "⚠ LOW" : "OK")}");
                Console.ResetColor();
            }
            Sep();
            Console.WriteLine($"  Total: {list.Count} product(s)  |  Grand Total Value: {Manager.GetTotalInventoryValue():N2}");
        }
        Pause();
    }

    static void SearchProduct()
    {
        Header("Search Product");
        string kw = Ask("Enter product name or ID");
        if (string.IsNullOrWhiteSpace(kw)) { Err("Search keyword cannot be empty."); Pause(); return; }

        var results = Manager.SearchProducts(kw);
        Console.WriteLine();
        if (results.Count == 0)
        {
            Console.WriteLine($"  No products found matching \"{kw}\".");
        }
        else
        {
            Console.WriteLine($"  Found {results.Count} result(s) for \"{kw}\":");
            Sep();
            Console.WriteLine($"  {"ID",-5} {"Name",-24} {"Category",-16} {"Price",9} {"Qty",6} {"Status"}");
            Sep();
            foreach (var p in results)
            {
                var cat = Manager.GetCategoryById(p.CategoryId);
                Console.ForegroundColor = p.IsLowStock ? ConsoleColor.Red : ConsoleColor.White;
                Console.WriteLine($"  {p.Id,-5} {p.Name,-24} {(cat?.Name ?? "N/A"),-16} {p.Price,9:N2} {p.Quantity,6} {(p.IsLowStock ? "⚠ LOW" : "OK")}");
                Console.ResetColor();
            }
            Sep();
        }
        Pause();
    }

    static void UpdateProduct()
    {
        Header("Update Product");
        try
        {
            int id = AskInt("Enter Product ID to update");
            var p  = Manager.GetProductById(id);
            if (p == null) { Err($"Product ID {id} not found."); Pause(); return; }

            Console.WriteLine($"\n  Current → Name: {p.Name} | CatID: {p.CategoryId} | SupID: {p.SupplierId}" +
                              $" | Price: {p.Price:N2} | Threshold: {p.LowStockThreshold}");
            Console.WriteLine("  (Press Enter to keep current value)\n");

            var cats = Manager.GetAllCategories();
            var sups = Manager.GetAllSuppliers();
            Console.WriteLine("  Available Categories:");
            foreach (var c in cats) Console.WriteLine($"    [{c.Id}] {c.Name}");
            Console.WriteLine("  Available Suppliers:");
            foreach (var s in sups) Console.WriteLine($"    [{s.Id}] {s.Name}");
            Console.WriteLine();

            string nameIn  = Ask($"Name      [{p.Name}]");
            string catIn   = Ask($"Cat ID    [{p.CategoryId}]");
            string supIn   = Ask($"Sup ID    [{p.SupplierId}]");
            string priceIn = Ask($"Price     [{p.Price:N2}]");
            string thrIn   = Ask($"Threshold [{p.LowStockThreshold}]");

            string  newName  = string.IsNullOrWhiteSpace(nameIn)  ? p.Name               : nameIn;
            int     newCat   = string.IsNullOrWhiteSpace(catIn)   ? p.CategoryId         : int.Parse(catIn);
            int     newSup   = string.IsNullOrWhiteSpace(supIn)   ? p.SupplierId         : int.Parse(supIn);
            decimal newPrice = string.IsNullOrWhiteSpace(priceIn) ? p.Price              : decimal.Parse(priceIn);
            int     newThr   = string.IsNullOrWhiteSpace(thrIn)   ? p.LowStockThreshold  : int.Parse(thrIn);

            Manager.UpdateProduct(id, newName, newCat, newSup, newPrice, newThr);
            Ok($"Product ID {id} updated successfully!");
        }
        catch (FormatException) { Err("Invalid number format entered."); }
        catch (Exception ex)   { Err(ex.Message); }
        Pause();
    }

    static void DeleteProduct()
    {
        Header("Delete Product");
        try
        {
            int id = AskInt("Enter Product ID to delete");
            var p  = Manager.GetProductById(id);
            if (p == null) { Err($"Product ID {id} not found."); Pause(); return; }

            Warn($"You are about to delete: [{p.Id}] {p.Name}  (Current Qty: {p.Quantity})");
            string confirm = Ask("Type 'yes' to confirm");

            if (confirm.Equals("yes", StringComparison.OrdinalIgnoreCase))
            {
                Manager.DeleteProduct(id);
                Ok($"Product '{p.Name}' deleted successfully.");
            }
            else
            {
                Console.WriteLine("\n  Deletion cancelled.");
            }
        }
        catch (Exception ex) { Err(ex.Message); }
        Pause();
    }

    //  STOCK MANAGEMENT
    static void StockMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.Clear();
            ShowBanner();
            Header("Stock Management");
            Sep();
            Console.WriteLine("  [1]  Restock Product  (+add units)");
            Console.WriteLine("  [2]  Deduct Stock     (-remove units)");
            Console.WriteLine("  [0]  Back");
            Sep();

            switch (Ask("Choice"))
            {
                case "1": RestockProduct(); break;
                case "2": DeductStock();    break;
                case "0": back = true; break;
                default: Err("Invalid option."); Pause(); break;
            }
        }
    }

    static void RestockProduct()
    {
        Header("Restock Product");
        try
        {
            int id = AskInt("Enter Product ID");
            var p  = Manager.GetProductById(id);
            if (p == null) { Err($"Product ID {id} not found."); Pause(); return; }

            Console.WriteLine($"\n  Product: {p.Name}  |  Current Stock: {p.Quantity}");
            int qty = AskInt("Quantity to add");
            Manager.RestockProduct(id, qty);
            Ok($"'{p.Name}' restocked by {qty}. New quantity: {Manager.GetProductById(id)!.Quantity}");
        }
        catch (Exception ex) { Err(ex.Message); }
        Pause();
    }

    static void DeductStock()
    {
        Header("Deduct Stock");
        try
        {
            int id = AskInt("Enter Product ID");
            var p  = Manager.GetProductById(id);
            if (p == null) { Err($"Product ID {id} not found."); Pause(); return; }

            Console.WriteLine($"\n  Product: {p.Name}  |  Current Stock: {p.Quantity}");
            int qty = AskInt("Quantity to deduct");
            Manager.DeductStock(id, qty);
            Ok($"Deducted {qty} from '{p.Name}'. New quantity: {Manager.GetProductById(id)!.Quantity}");
        }
        catch (Exception ex) { Err(ex.Message); }
        Pause();
    }

    //  REPORTS & ANALYTICS
    static void ReportsMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.Clear();
            ShowBanner();
            Header("Reports & Analytics");
            Sep();
            Console.WriteLine("  [1]  Transaction History");
            Console.WriteLine("  [2]  Low Stock Items");
            Console.WriteLine("  [3]  Total Inventory Value");
            Console.WriteLine("  [0]  Back");
            Sep();

            switch (Ask("Choice"))
            {
                case "1": TransactionHistory(); break;
                case "2": LowStockReport();     break;
                case "3": InventoryValue();     break;
                case "0": back = true; break;
                default: Err("Invalid option."); Pause(); break;
            }
        }
    }

    static void TransactionHistory()
    {
        Header("Transaction History");
        var list = Manager.GetAllTransactions();
        if (list.Count == 0) { Console.WriteLine("\n  No transactions recorded yet."); }
        else
        {
            Sep();
            Console.WriteLine($"  {"ID",-5} {"Timestamp",-21} {"Type",-16} {"Product",-22} {"Qty",6}  {"By",-12} Notes");
            Sep();
            foreach (var t in list)
            {
                Console.ForegroundColor = t.Type switch
                {
                    TransactionType.Restock       => ConsoleColor.Green,
                    TransactionType.Deduct        => ConsoleColor.Yellow,
                    TransactionType.DeleteProduct => ConsoleColor.Red,
                    TransactionType.AddProduct    => ConsoleColor.Cyan,
                    _                             => ConsoleColor.White
                };
                Console.WriteLine(
                    $"  {t.Id,-5} {t.Timestamp:MM/dd/yy HH:mm:ss,-21} {t.Type,-16} " +
                    $"{t.ProductName,-22} {t.Quantity,6}  {t.PerformedBy,-12} {t.Notes}");
                Console.ResetColor();
            }
            Sep();
            Console.WriteLine($"  Total transactions: {list.Count}");
        }
        Pause();
    }

    static void LowStockReport()
    {
        Header("Low Stock Items");
        var list = Manager.GetLowStockProducts();
        if (list.Count == 0)
        {
            Ok("All products have sufficient stock!");
        }
        else
        {
            Warn($"{list.Count} product(s) are at or below their low-stock threshold!\n");
            Sep();
            Console.WriteLine($"  {"ID",-5} {"Name",-24} {"Qty",8} {"Threshold",10} {"Deficit",9}");
            Sep();
            foreach (var p in list)
            {
                Clr(ConsoleColor.Red);
                Console.WriteLine($"  {p.Id,-5} {p.Name,-24} {p.Quantity,8} {p.LowStockThreshold,10} {p.LowStockThreshold - p.Quantity,9}");
                Console.ResetColor();
            }
            Sep();
        }
        Pause();
    }

    static void InventoryValue()
    {
        Header("Total Inventory Value");
        var list = Manager.GetAllProducts();
        if (list.Count == 0) { Console.WriteLine("\n  No products in inventory."); }
        else
        {
            Sep();
            Console.WriteLine($"  {"Product",-26} {"Qty",7} {"Unit Price",11} {"Total Value",13}");
            Sep();
            foreach (var p in list)
                Console.WriteLine($"  {p.Name,-26} {p.Quantity,7} {p.Price,11:N2} {p.TotalValue,13:N2}");
            Sep();
            Clr(ConsoleColor.Cyan);
            Console.WriteLine($"  {"GRAND TOTAL INVENTORY VALUE",-26} {"",7} {"",11} {Manager.GetTotalInventoryValue(),13:N2}");
            Console.ResetColor();
            Sep();
        }
        Pause();
    }
}
