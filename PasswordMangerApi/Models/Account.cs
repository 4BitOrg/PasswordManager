namespace PasswordMangerApi.Models
{
    public class Account
    {
        public int Id { get; set; }
        public string Service { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public byte[] Password { get; set; } // Encrypted
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
