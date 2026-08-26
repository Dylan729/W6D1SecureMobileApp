using SQLite;
using W6D1SecureApp.Views;
using W6D1SecureApp.Services;


namespace W6D1SecureApp.Models
{
    public class AccountName
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string UsernameOrReference { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}