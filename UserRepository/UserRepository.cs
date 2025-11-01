
using Models;

namespace Data
{
    public class UserRepository
    {
        public void AddUser(User user)
        {
            using (var context = new AppDbContext())
            {
                context.Users.Add(user);
                context.SaveChanges();
            }
        }

        public void UpdateUser(User user)
        {
            using (var context = new AppDbContext())
            {
                var existingUser = GetUserByEmail(user.Email);
                if (existingUser != null)
                {
                    existingUser.EncryptedPassword = user.EncryptedPassword;
                    context.SaveChanges();
                }
            }
        }

        public User GetUserByEmail(string email)
        {
            using (var context = new AppDbContext())
            {
                return context.Users.FirstOrDefault(u => u.Email == email);
            }
        }

        public bool EmailExists(string email)
        {
            using (var context = new AppDbContext())
            {
                return context.Users.Any(u => u.Email == email);
            }
        }
    }
}
