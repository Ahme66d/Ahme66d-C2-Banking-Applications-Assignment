using System.ComponentModel.Design;

int successPIN = 1234;
int attemptNumber = 3;
bool userAuthed = false;

decimal balance = 15000m;
bool isOk = true;

Console.Write("Enter PIN: ");
string input = Console.ReadLine() ?? "";

for (int i = 0; i < attemptNumber; i++)
{

    if (int.TryParse(input, out int userPin) && userPin == successPIN)
    {
        userAuthed = true;
        break;
    }
    else
    {
        Console.WriteLine("Wrong PIN. Attempts left: " + (attemptNumber - i - 1 == 0 ? "Last attempt " : attemptNumber - i));
        Console.Write("Enter PIN: ");
        input = Console.ReadLine() ?? "";
    }
}

if (!userAuthed)
{
    Console.WriteLine("Access blocked...");
    return;
}

Console.WriteLine("Welcome to Your Account...");

if (isOk)
{
    for (int i = 0; i < 5; i++)
    {
        Console.WriteLine();
        Console.Write("1. Check Balance         ");
        Console.Write("2. Withdraw Cash         ");
        Console.Write("3. Deposit Cash          ");
        Console.Write("4. Exit              ");
        Console.WriteLine();
        Console.Write("Choose:  ");

        string choiceInput = Console.ReadLine() ?? "";
        if (!int.TryParse(choiceInput, out int choice) || choice < 1 || choice > 4)
        {
            Console.WriteLine();
            Console.WriteLine("Invalid choice. Please enter a number from 1 to 4.");
            continue;
        }
        else if (choice == 1)
        {
            Console.WriteLine("Your balance is: " + balance);
            continue;
        }
        else if (choice == 2)
        {
            Console.Write("Enter amount to withdraw: ");
            string withdrawInput = Console.ReadLine() ?? "";
            if (decimal.TryParse(withdrawInput, out decimal withdrawAmount) && withdrawAmount > 0 && withdrawAmount <= balance)
            {
                int notes300 = (int)(withdrawAmount / 300);
                int notes100 = (int)(withdrawAmount % 300) / 100;
                int notes50 = (int)(withdrawAmount % 100) / 50;
                int notes20 = (int)(withdrawAmount % 50) / 20;
                int notes10 = (int)(withdrawAmount % 20) / 10;

                if (notes300 != 0 || notes100 != 0 || notes50 != 0)
                {
                    Console.WriteLine("Take : " + notes300 + " x 300,   " + notes100 + " x 100, " + notes50 + " x 50");
                    continue;
                }
                else
                {
                    Console.WriteLine("Cannot dispense the requested amount with available denominations.");
                    continue;
                }
            }
            else
            {
                Console.WriteLine("Invalid withdrawal amount.");
                continue;
            }
        }
        else if (choice == 3)
        {
            Console.Write("Enter amount to deposit: ");
            string depositInput = Console.ReadLine() ?? "";
            if (decimal.TryParse(depositInput, out decimal depositAmount) && depositAmount > 0)
            {
                balance += depositAmount;
                Console.WriteLine("Deposit successful. New balance: " + balance);
            }
            else
            {
                Console.WriteLine("Invalid deposit amount.");
                continue;
            }
        }
        else if (choice == 4)
        {
            Console.WriteLine("Exiting...");
            isOk = false;
            break;
        }
    }
}
else
{
    Console.WriteLine("Thank you for using our ATM Services...");
}


/*



Console.WriteLine("============ SESSION SUMMARY ============");
Console.WriteLine(" Opening balance : " + balance + "EGP");
Console.WriteLine(" Total withdrawn : " + withdrawInput + "EGP");
Console.WriteLine(" Total deposited : " + depositInput);
Console.WriteLine( " Balance Status : " );


*/