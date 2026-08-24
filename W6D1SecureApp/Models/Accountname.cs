using SecureApp.Services;
using SecureApp.Views;

namespace SecureApp.Models
{
    public class AccountName
    {
        public int Id { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string UsernameOrReference { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
