using c_entity04.Services;

namespace entity04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankService service = new BankService();

            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.WriteLine("====================================");
                Console.WriteLine("     National Bank - Management");
                Console.WriteLine("====================================");

                Console.WriteLine("1) Add a new Customer");
                Console.WriteLine("2) Open a new Account for a Customer");
                Console.WriteLine("3) Update Account Status (Active / Closed)");
                Console.WriteLine("4) Remove an Account from a Customer");
                Console.WriteLine("5) List all Customers (with accounts)");
                Console.WriteLine("0) Exit");

                Console.WriteLine("------------------------------------");
                Console.Write("Enter choice: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            service.AddCustomer();
                            break;

                        case "2":
                            service.OpenAccount();
                            break;

                        case "3":
                            service.UpdateAccountStatus();
                            break;

                        case "4":
                            service.RemoveAccountFromCustomer();
                            break;

                        case "5":
                            service.ListAllCustomers();
                            break;

                        case "0":
                            running = false;
                            Console.WriteLine("Goodbye!");
                            continue;

                        default:
                            Console.WriteLine(
                                "Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"An error occurred: {ex.Message}");
                }

                Console.WriteLine(
                    "\nPress any key to return to the menu...");

                Console.ReadKey();
            }
        }
    }
}
    

