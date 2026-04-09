namespace InventorySystem.Models
{
    public class Product
    {
        //  Private backing fields (Encapsulation) 
        private string  _name;
        private decimal _price;
        private int     _quantity;
        private int     _lowStockThreshold;

        //  Properties 
        public int Id { get; private set; }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Product name cannot be empty.");
                _name = value.Trim();
            }
        }

        public int CategoryId { get; set; }
        public int SupplierId { get; set; }

        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Price cannot be negative.");
                _price = value;
            }
        }

        public int Quantity
        {
            get => _quantity;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Quantity cannot be negative.");
                _quantity = value;
            }
        }

        public int LowStockThreshold
        {
            get => _lowStockThreshold;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Low stock threshold cannot be negative.");
                _lowStockThreshold = value;
            }
        }

        //  Computed read-only properties 
        public bool    IsLowStock  => Quantity <= LowStockThreshold;
        public decimal TotalValue  => Price * Quantity;

        //  Constructor 
        public Product(int id, string name, int categoryId, int supplierId,
                       decimal price, int quantity, int lowStockThreshold = 10)
        {
            Id                 = id;
            Name               = name;
            CategoryId         = categoryId;
            SupplierId         = supplierId;
            Price              = price;
            Quantity           = quantity;
            LowStockThreshold  = lowStockThreshold;
        }

        public override string ToString() =>
            $"[ID:{Id}] {Name} | Price: {Price:C} | Qty: {Quantity} | Value: {TotalValue:C}";
    }
}
