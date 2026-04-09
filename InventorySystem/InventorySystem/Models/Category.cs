namespace InventorySystem.Models
{
    public class Category
    {
        //  Private backing fields (Encapsulation) 
        private string _name;
        private string _description;

        //  Properties 
        public int Id { get; private set; }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Category name cannot be empty.");
                _name = value.Trim();
            }
        }

        public string Description
        {
            get => _description;
            set => _description = value?.Trim() ?? string.Empty;
        }

        //  Constructor 
        public Category(int id, string name, string description = "")
        {
            Id = id;
            Name = name;
            Description = description;
        }

        public override string ToString() =>
            $"[ID:{Id}] {Name} — {Description}";
    }
}
