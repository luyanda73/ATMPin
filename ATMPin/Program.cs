using System;

class ATMTransaction
{
    static void Main()
    {
        int correctPin = 1234;
        double balance = 5000.00;

        Console.Write("Enter PIN: ");
        int enteredPin = int.Parse(Console.ReadLine());

        // First Layer: Security Verification
        if (enteredPin == correctPin)
        {
            Console.Write("Enter amount to withdraw: ");
            double amount = double.Parse(Console.ReadLine());

            // Second Layer: Balance Verification
            if (amount <= balance)
            {
                balance -= amount;
                Console.WriteLine("Withdrawal successful!");
                Console.WriteLine($"Remaining Balance: {balance}");
            }
            else
            {
                Console.WriteLine("Error: Insufficient funds.");
            }
        }
        else
        {
            Console.WriteLine("Error: Incorrect PIN. Access Denied.");
        }
    }
}
