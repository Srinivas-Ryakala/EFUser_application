using Data;
using Models;
using System.Text;
using System.Security.Cryptography;

namespace Business
{
    /// <summary>
    /// which contains various methods for validating user inputs such as email and password
    /// </summary>
    public class Validations
    {
        private readonly UserRepository _repository = new UserRepository();
        /// <summary>
        /// which turns the password input into a masked format
        /// </summary>
        /// <returns></returns>
        public string ReadMaskedPassword()
        {
            StringBuilder password = new StringBuilder();
            ConsoleKeyInfo key;

            while (true)
            {
                key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    if (password.Length == 0)
                    {
                        Console.WriteLine("\nPassword cannot be empty. Try again:");
                        continue;
                    }
                    Console.WriteLine();
                    break;
                }

                if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password.Remove(password.Length - 1, 1);
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(key.KeyChar) && !char.IsWhiteSpace(key.KeyChar))
                {
                    password.Append(key.KeyChar);
                    Console.Write("*");
                }
            }

            return password.ToString();
        }

        public string EncryptPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                return string.Empty;

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        public User? VerifyEmail(string email)
        {
            return _repository.GetUserByEmail(email); 
        }

    
        public bool IsValidPassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
                return false;

            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSpecial = password.Any(ch => !char.IsLetterOrDigit(ch));

            return hasUpper && hasLower && hasDigit && hasSpecial;
        }

        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            email = email.Trim().ToLower();
            return email.Contains("@") && email.EndsWith(".com");
        }
    }
}
