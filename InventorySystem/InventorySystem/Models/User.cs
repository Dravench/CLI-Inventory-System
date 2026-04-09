namespace InventorySystem.Models
{
    public enum UserRole { Admin, Staff }

    public class User
    {
        //  Private backing fields (Encapsulation) 
        private string _username;
        private string _password;   // stored as plain text (school project scope)

        //  Properties 
        public int      Id       { get; private set; }
        public UserRole Role     { get; set; }

        public string Username
        {
            get => _username;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Username cannot be empty.");
                _username = value.Trim();
            }
        }

        // Password is write-accessible only through SetPassword()
        public string Password
        {
            get => _password;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Password cannot be empty.");
                _password = value;
            }
        }

        // Constructor 
        public User(int id, string username, string password,
                    UserRole role = UserRole.Staff)
        {
            Id       = id;
            Username = username;
            Password = password;
            Role     = role;
        }

        //  Methods 
        public bool VerifyPassword(string password) =>
            _password == password;

        public void SetPassword(string oldPassword, string newPassword)
        {
            if (!VerifyPassword(oldPassword))
                throw new UnauthorizedAccessException("Incorrect current password.");
            Password = newPassword;
        }

        public override string ToString() =>
            $"[ID:{Id}] {Username} | Role: {Role}";
    }
}
