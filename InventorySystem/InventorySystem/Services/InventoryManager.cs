using InventorySystem.Models;

namespace InventorySystem.Services
{
 
    /// Central service that manages all inventory data and operations.
    public class InventoryManager
    {
        // ── In-memory storage (List<T> only) ────────────────────
        private readonly List<Category>        _categories   = new();
        private readonly List<Supplier>        _suppliers    = new();
        private readonly List<Product>         _products     = new();
        private readonly List<User>            _users        = new();
        private readonly List<TransactionRecord> _transactions = new();

        // ── Auto-increment counters ──────────────────────────────
        private int _categoryIdCounter   = 1;
        private int _supplierIdCounter   = 1;
        private int _productIdCounter    = 1;
        private int _userIdCounter       = 1;
        private int _transactionIdCounter = 1;

        // ── Session ──────────────────────────────────────────────
        public User? CurrentUser { get; private set; }

        // ── Constructor ─────────────────────────────────────────
        public InventoryManager()
        {
            SeedDefaultData();
        }

        // ════════════════════════════════════════════════════════
        //  SEED DATA
        // ════════════════════════════════════════════════════════
        private void SeedDefaultData()
        {
            // Default admin account
            _users.Add(new User(_userIdCounter++, "admin", "admin123", UserRole.Admin));
            _users.Add(new User(_userIdCounter++, "staff1", "staff123", UserRole.Staff));

            // Sample categories
            _categories.Add(new Category(_categoryIdCounter++, "Electronics",     "Devices and accessories"));
            _categories.Add(new Category(_categoryIdCounter++, "Office Supplies", "Stationery and office items"));
            _categories.Add(new Category(_categoryIdCounter++, "Food & Beverage", "Consumable food products"));

            // Sample suppliers
            _suppliers.Add(new Supplier(_supplierIdCounter++, "TechWorld Inc.",  "Juan Santos",  "09171234567", "juan@techworld.com"));
            _suppliers.Add(new Supplier(_supplierIdCounter++, "OfficeHub PH",    "Maria Reyes",  "09281234567", "maria@officehub.ph"));
            _suppliers.Add(new Supplier(_supplierIdCounter++, "FreshGoods Co.",  "Pedro Cruz",   "09391234567", "pedro@freshgoods.ph"));

            // Sample products (quantity set low on one to demo low-stock)
            _products.Add(new Product(_productIdCounter++, "USB Flash Drive 32GB", 1, 1, 299.00m,  50, 10));
            _products.Add(new Product(_productIdCounter++, "Wireless Mouse",       1, 1, 599.00m,  15,  5));
            _products.Add(new Product(_productIdCounter++, "Ballpen Box (Black)",  2, 2,  85.00m,   4, 10)); // low stock
            _products.Add(new Product(_productIdCounter++, "A4 Bond Paper (ream)", 2, 2, 175.00m,  20, 10));
            _products.Add(new Product(_productIdCounter++, "Instant Coffee 3-in-1",3, 3,  12.50m, 100, 20));

            // Log initial stock as AddProduct transactions
            foreach (var p in _products)
                LogTransaction(p.Id, p.Name, TransactionType.AddProduct, p.Quantity, "Initial stock (seeded)");
        }

        //  AUTHENTICATION
        public bool Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Username and password are required.");

            var user = _users.Find(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

            if (user != null && user.VerifyPassword(password))
            {
                CurrentUser = user;
                return true;
            }
            return false;
        }

        public void Logout() => CurrentUser = null;

        //  CATEGORIES
        public void AddCategory(string name, string description)
        {
            if (_categories.Exists(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Category '{name}' already exists.");

            _categories.Add(new Category(_categoryIdCounter++, name, description));
        }

        public List<Category> GetAllCategories() => new List<Category>(_categories);

        public Category? GetCategoryById(int id) =>
            _categories.Find(c => c.Id == id);

        //  SUPPLIERS
        public void AddSupplier(string name, string contactPerson, string phone, string email)
        {
            if (_suppliers.Exists(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Supplier '{name}' already exists.");

            _suppliers.Add(new Supplier(_supplierIdCounter++, name, contactPerson, phone, email));
        }

        public List<Supplier> GetAllSuppliers() => new List<Supplier>(_suppliers);

        public Supplier? GetSupplierById(int id) =>
            _suppliers.Find(s => s.Id == id);

        //  PRODUCTS
        public void AddProduct(string name, int categoryId, int supplierId,
                               decimal price, int quantity, int lowStockThreshold)
        {
            if (GetCategoryById(categoryId) == null)
                throw new ArgumentException($"Category ID {categoryId} does not exist.");
            if (GetSupplierById(supplierId) == null)
                throw new ArgumentException($"Supplier ID {supplierId} does not exist.");
            if (_products.Exists(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Product '{name}' already exists.");

            var product = new Product(_productIdCounter++, name, categoryId,
                                      supplierId, price, quantity, lowStockThreshold);
            _products.Add(product);
            LogTransaction(product.Id, product.Name, TransactionType.AddProduct,
                           quantity, "New product added to inventory");
        }

        public List<Product> GetAllProducts() => new List<Product>(_products);

        public Product? GetProductById(int id) =>
            _products.Find(p => p.Id == id);

        public List<Product> SearchProducts(string keyword)
        {
            keyword = keyword.ToLower().Trim();
            return _products.FindAll(p =>
                p.Name.ToLower().Contains(keyword) ||
                p.Id.ToString() == keyword);
        }

        public void UpdateProduct(int id, string name, int categoryId, int supplierId,
                                  decimal price, int lowStockThreshold)
        {
            var product = GetProductById(id)
                ?? throw new KeyNotFoundException($"Product ID {id} not found.");

            if (GetCategoryById(categoryId) == null)
                throw new ArgumentException($"Category ID {categoryId} does not exist.");
            if (GetSupplierById(supplierId) == null)
                throw new ArgumentException($"Supplier ID {supplierId} does not exist.");

            // Check for duplicate name (excluding self)
            if (_products.Exists(p => p.Id != id &&
                p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Another product named '{name}' already exists.");

            product.Name              = name;
            product.CategoryId        = categoryId;
            product.SupplierId        = supplierId;
            product.Price             = price;
            product.LowStockThreshold = lowStockThreshold;

            LogTransaction(product.Id, product.Name, TransactionType.UpdateProduct,
                           0, "Product details updated");
        }

        public void DeleteProduct(int id)
        {
            var product = GetProductById(id)
                ?? throw new KeyNotFoundException($"Product ID {id} not found.");

            string name = product.Name;
            _products.Remove(product);
            LogTransaction(id, name, TransactionType.DeleteProduct,
                           0, "Product removed from inventory");
        }

        //  STOCK OPERATIONS
        public void RestockProduct(int id, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Restock quantity must be greater than zero.");

            var product = GetProductById(id)
                ?? throw new KeyNotFoundException($"Product ID {id} not found.");

            product.Quantity += quantity;
            LogTransaction(product.Id, product.Name, TransactionType.Restock,
                           quantity, $"Restocked +{quantity} units");
        }

        public void DeductStock(int id, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Deduction quantity must be greater than zero.");

            var product = GetProductById(id)
                ?? throw new KeyNotFoundException($"Product ID {id} not found.");

            if (quantity > product.Quantity)
                throw new InvalidOperationException(
                    $"Insufficient stock. Available: {product.Quantity}, Requested: {quantity}.");

            product.Quantity -= quantity;
            LogTransaction(product.Id, product.Name, TransactionType.Deduct,
                           quantity, $"Deducted -{quantity} units");
        }

        //  INVENTORY REPORTS
        public List<Product> GetLowStockProducts() =>
            _products.FindAll(p => p.IsLowStock);

        public decimal GetTotalInventoryValue() =>
            _products.Sum(p => p.TotalValue);

        //  TRANSACTIONS
        public List<TransactionRecord> GetAllTransactions() =>
            new List<TransactionRecord>(_transactions);

        public List<TransactionRecord> GetTransactionsByProductId(int productId) =>
            _transactions.FindAll(t => t.ProductId == productId);

        // Private helper 
        private void LogTransaction(int productId, string productName,
                                    TransactionType type, int quantity, string notes)
        {
            string by = CurrentUser?.Username ?? "System";
            _transactions.Add(new TransactionRecord(
                _transactionIdCounter++, productId, productName,
                type, quantity, notes, by));
        }
    }
}
