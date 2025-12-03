namespace MaterialInventoryApp
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // "admin", "manager"
        public string FullName { get; set; }
        public string BirthDate { get; set; }
        public string Passport { get; set; }
        public string BankDetails { get; set; }
        public string MaritalStatus { get; set; }
        public string HealthStatus { get; set; }
        public string Position { get; set; }
    }
}