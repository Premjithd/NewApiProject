using NewApiProject.Models;

namespace NewApiProject.Repositories
{
    /// <summary>
    /// User repository implementation with specific business logic
    /// </summary>
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository()
        {
            // Seed with sample data
            SeedData();
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            var count = await CountAsync(u => u.Email.ToLower() == email.ToLower());
            return count > 0;
        }

        public async Task<IEnumerable<User>> GetActiveUsersAsync()
        {
            return await FindAsync(u => u.IsActive);
        }

        private void SeedData()
        {
            var users = new[]
            {
                new User { FirstName = "John", LastName = "Doe", Email = "john.doe@example.com", IsActive = true },
                new User { FirstName = "Jane", LastName = "Smith", Email = "jane.smith@example.com", IsActive = true },
                new User { FirstName = "Bob", LastName = "Johnson", Email = "bob.johnson@example.com", IsActive = false }
            };

            foreach (var user in users)
            {
                AddAsync(user);
            }

            SetNextId(4);
        }
    }
}
