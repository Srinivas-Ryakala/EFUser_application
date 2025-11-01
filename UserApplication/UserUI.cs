
using Business;

namespace UserApplication
{
    internal class UserUI
    {

        UserService service = new UserService();
        public void Start()
        {
            int choice;

            Console.WriteLine("===== WELCOME TO COGNINE =====");
            do
            {
                Console.WriteLine("\n1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Forgot Password");
                Console.WriteLine("4. Exit");
                Console.Write("Choose an option: ");
                string? input = Console.ReadLine();

                if (!int.TryParse(input, out choice))
                {
                    Console.WriteLine("Invalid input. Try again.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        service.Register();
                        break;

                    case 2:
                        service.Login();
                        break;

                    case 3:
                        service.ForgotPassword();
                        break;

                    case 4:
                        Console.WriteLine("Thank you.....");
                        Environment.Exit(0);
                        break;

                    default:
                        Console.WriteLine("Invalid choice.Please Try again");
                        break;
                }



            } while (choice != 4);
        }
    }
}
