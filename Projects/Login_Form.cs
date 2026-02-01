using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projects
{
    public class Login_Form
    {
        static void Main()
        {
            //Display Title
            Console.WriteLine("************ Harsha Bank **************");
            Console.WriteLine(":: Login Page ::");

            //Declare variables to store username and passwod 
            string username = "";
            string password = "";

            //Read username from the keyboard
            Console.Write("Enter Username : ");
            username = Console.ReadLine();

            //Read password from the keyboard only if username is entered
            if(username != "")
            {
                Console.Write("Enter Password : ");
                password = Console.ReadLine();
            }

            //check the username and password credentials 
            if(username == "admin" && password == "admin123")
            {
                int MainMenuChoice = -1;
                
                do
                {
                    //Show Main Menu
                    Console.WriteLine("\n ::: Main Menu :::");
                    Console.WriteLine("1. Customers");
                    Console.WriteLine("2. Accounts");
                    Console.WriteLine("3. Funds Transfer");
                    Console.WriteLine("4. Funds Transfer Statement");
                    Console.WriteLine("5. Account Statement");
                    Console.WriteLine("0. Exit");

                    //accept Main Menu choice from the keyboard
                    Console.Write("Enter choice : ");
                    MainMenuChoice = Convert.ToInt32(Console.ReadLine()); 
                    
                    //switch case to check menu choice
                    switch(MainMenuChoice)
                    {
                        case 1: CustomersMenu();
                            break;
                        case 2: AccountsMenu();
                            break;
                        case 3: FundsTransferMenu();
                            break;
                        case 4: FundsTransferStatementMenu();
                            break;
                        case 5: AccountStatementMenu();
                            break;
                    }
                }while(MainMenuChoice != 0);
            }
            else
            {
                Console.WriteLine("Invalid username or password");
            }

            //About to exit
            Console.WriteLine("Thank you! visit again");
            Console.ReadLine();
        }

        static void CustomersMenu()
        {
            //Variable to store menu choice
            int CustomersMenuChoice = -1;

            do
            {
                Console.WriteLine("\n ::: Customers Menu :::");
                Console.WriteLine("1. Add Customer");
                Console.WriteLine("2. Delete Customer");
                Console.WriteLine("3. Update Customer");
                Console.WriteLine("4. View Customer");
                Console.WriteLine("0. Back to Main Menu");

                //accept Customers Menu choice from the keyboard
                Console.Write("Enter choice : ");
                CustomersMenuChoice = Convert.ToInt32(Console.ReadLine());
            } while (CustomersMenuChoice != 0);
        }

        static void AccountsMenu()
        {
            //Variable to store menu choice
            int AccountsMenuChoice = -1;

            //do-while loop starts
            do
            {
                Console.WriteLine("\n ::: Accounts Menu :::");
                Console.WriteLine("1. Add Account");
                Console.WriteLine("2. Delete Account");
                Console.WriteLine("3. Update Account");
                Console.WriteLine("4. View Account");
                Console.WriteLine("0. Back to Main Menu");

                //Accept Accounts Menu choice
                Console.Write("Enter choice : ");
                AccountsMenuChoice = Convert.ToInt32(Console.ReadLine());


            } while (AccountsMenuChoice != 0);
        }

        static void FundsTransferMenu()
        {
            //variable to store menu choice
            int FundsTransferMenuChoice = -1;

            do
            {
                Console.WriteLine("\n ::: Funds Transfer Menu :::");
                Console.WriteLine("1. Transfer Funds");
                Console.WriteLine("2. Add Beneficiary");
                Console.WriteLine("3. View Beneficiary List");
                Console.WriteLine("4. Cancel Transfer");
                Console.WriteLine("0. Back to Main Menu");

                //Accept Accounts Menu Choice
                Console.Write("Enter choice : ");
                FundsTransferMenuChoice = Convert.ToInt32(Console.ReadLine());

            } while (FundsTransferMenuChoice != 0);
        }

        static void FundsTransferStatementMenu()
        {
            //Variable to store menu choice
            int FundsTransferStatementMenuChoice = -1;

            do
            {
                Console.WriteLine("\n ::: Funds Transfer Statement Menu");
                Console.WriteLine("1. View All Fund Transfers");
                Console.WriteLine("2. View Transfers by Account Number");
                Console.WriteLine("3. View Failed Transfers");
                Console.WriteLine("4. Download / Print Transfer Statement");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("Enter choice : ");
                FundsTransferStatementMenuChoice = Convert.ToInt32(Console.ReadLine());

            } while (FundsTransferStatementMenuChoice != 0);
        }

        static void AccountStatementMenu()
        {
            int AccountStatementMenuChoice = -1;

            do
            {
                Console.WriteLine("1. Account Statement Menu");
                Console.WriteLine("2. View Mini Statement");
                Console.WriteLine("3. View Detailed Statement");
                Console.WriteLine("4. View Statement by Date Range");
                Console.WriteLine("5. View Credit Transactions");
                Console.WriteLine("6. View Debit Transactions");
                Console.WriteLine("7. Download / Print Statement");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("Enter choice");
                AccountStatementMenuChoice = Convert.ToInt32(Console.ReadLine());
            } while (AccountStatementMenuChoice != 0);

        }
    }
}
