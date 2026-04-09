namespace InventorySystem.Models
{
    public enum TransactionType
    {
        AddProduct,
        UpdateProduct,
        DeleteProduct,
        Restock,
        Deduct
    }

    public class TransactionRecord
    {
        //  All properties are read-only after construction 
        public int             Id          { get; private set; }
        public int             ProductId   { get; private set; }
        public string          ProductName { get; private set; }
        public TransactionType Type        { get; private set; }
        public int             Quantity    { get; private set; }
        public DateTime        Timestamp   { get; private set; }
        public string          Notes       { get; private set; }
        public string          PerformedBy { get; private set; }

        //  Constructor 
        public TransactionRecord(int id, int productId, string productName,
                                 TransactionType type, int quantity,
                                 string notes = "", string performedBy = "System")
        {
            Id          = id;
            ProductId   = productId;
            ProductName = productName ?? throw new ArgumentNullException(nameof(productName));
            Type        = type;
            Quantity    = quantity;
            Timestamp   = DateTime.Now;
            Notes       = notes?.Trim() ?? string.Empty;
            PerformedBy = performedBy?.Trim() ?? "System";
        }

        public override string ToString() =>
            $"[ID:{Id}] {Timestamp:yyyy-MM-dd HH:mm:ss} | {Type,-15} | " +
            $"Product: {ProductName} | Qty: {Quantity} | By: {PerformedBy} | {Notes}";
    }
}
