
using Data;
using Models;

namespace Business
{  

    public class UserService
    {
         UserRepository _repository = new UserRepository();
        Validations validations = new Validations();
        /// <summary>
        /// which handles user registration by collecting user details, 
        /// validating inputs, encrypting the password, and storing the user information.
        /// </summary>
        public void Register()
        {
            int choice;
            Console.WriteLine("\n--- USER REGISTRATION ---");
            Console.Write("Enter Name: ");
            string? name = Console.ReadLine();

            Console.Write("Enter Username: ");
            string username = Console.ReadLine();

            Console.Write("Enter Email: ");
            string email;
            while (true)
            {
                email = Console.ReadLine();
                if (validations.IsValidEmail(email))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid Email.Try again: ");

                }
            }

            string password;
            while (true)
            {
                Console.Write("Enter Password: ");
                password = validations.ReadMaskedPassword();
                if (validations.IsValidPassword(password))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("\nPassword must be at least 8 characters long and include uppercase, lowercase, digit, and special character.");
                }
            }

            User user = validations.VerifyEmail(email);
            if (user != null)
            {
                Console.WriteLine("Email already registered.");
                return;
            }

            string encryptedPassword = validations.EncryptPassword(password);
            var newUser = new User(name, username, email, encryptedPassword);
            _repository.AddUser(newUser);

            Console.WriteLine("\nRegistration successful!");
            Console.WriteLine("\n Choose the below options: ");
            Console.WriteLine("\n1. Login");
            Console.WriteLine("2. Forgot Password");
            Console.WriteLine("3. Exit");
            if (!int.TryParse(Console.ReadLine(), out choice))
            {
               
                Console.WriteLine("Invalid input. Try again.");
               

            }
            switch (choice)
            {
                case 1:
                    Login();
                    break;
                case 2:
                    ForgotPassword();
                    break;
                case 3:
                    Console.WriteLine("Thank you 😊");
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }

        /// <summary>
        /// which manages user login by verifying the provided email and password against stored user data.
        /// </summary>
        public void Login()
        {
            Console.WriteLine("\n--- USER LOGIN ---");
            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            Console.Write("Enter Password: ");
            string password = validations.ReadMaskedPassword();

            User user = validations.VerifyEmail(email);

            if (user == null)
            {
                Console.WriteLine("No account found for this email");
                return;
            }

            string encrypted = validations.EncryptPassword(password);
            if (user.EncryptedPassword == encrypted)
                Console.WriteLine($"\nWelcome back, {user.Name}!");
            else
                Console.WriteLine("\nInvalid password. Try again.");
        }

        /// <summary>
        /// which used to reset the user's password by verifying the email and updating the password in the system.
        /// </summary>
        public void ForgotPassword()
        {
            Console.WriteLine("\n--- FORGOT PASSWORD ---");
            Console.Write("Enter registered Email: ");
            string email = Console.ReadLine();

            User user = validations.VerifyEmail(email);

            if (user == null)
            {
                Console.WriteLine("Email not registered.");
                return;
            }
            string newPassword;
            while (true)
            {
                Console.Write("Enter new password: ");
                newPassword = validations.ReadMaskedPassword();
                if (validations.IsValidPassword(newPassword))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Password must be at least 8 characters long and include uppercase, lowercase, digit, and special character.");
                }
            }
            user.EncryptedPassword = validations.EncryptPassword(newPassword);
            _repository.UpdateUser(user);

            Console.WriteLine("\nPassword updated successfully.");
        }

    }
}