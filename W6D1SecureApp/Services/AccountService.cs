using SQLite;
using SecureApp.Models;
using SecureApp.Views;

namespace SecureApp.Services
{
    public class AccountService
    {
        // Single, clear database connection field
        private readonly SQLiteAsyncConnection _db;

        public AccountService()
        {
            // Initialize the connection using the path from SQLiteSetup
            var dbPath = SQLiteSetup.GetDatabasePath();
            _db = new SQLiteAsyncConnection(dbPath);

            // Ensure the table exists
            _db.CreateTableAsync<AccountName>().Wait();
        }

        // Retrieve all saved accounts
        public Task<List<AccountName>> GetAccountsAsync()
        {
            return _db.Table<AccountName>()
                      .OrderByDescending(a => a.CreatedDate)
                      .ToListAsync();
        }

        // Retrieve a single account by ID
        public Task<AccountName?> GetAccountAsync(int id)
        {
            return _db.Table<AccountName>()
                      .Where(a => a.Id == id)
                      .FirstOrDefaultAsync();
        }

        // Save or update an account
        public Task<int> SaveAccountAsync(AccountName item)
        {
            if (item.Id != 0)
                return _db.UpdateAsync(item);

            return _db.InsertAsync(item);
        }

        // Delete an account
        public Task<int> DeleteAccountAsync(AccountName item)
        {
            return _db.DeleteAsync(item);
        }
    }
}
