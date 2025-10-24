namespace ConsoleApp1
{
    internal class BusinessCard : Card
    {
        public BusinessCard(int cardNumber, string overName, double balance, double annualFee) : base(cardNumber, overName, balance, annualFee) { }
        public override void Withdraw(double amount)
        {
            double ServiceFee = 2;
            if (Balance >= amount + ServiceFee)
            {
                Balance -= (amount + ServiceFee);
                double cashBack = amount * 5 / 100;
                Balance += cashBack;
                Console.WriteLine($"Service Fee: {ServiceFee}AZN  Cashback: {cashBack}AZN   New Balance: {Balance}AZN");
            }
            else Console.WriteLine("Insufficient balance");
        }
    }
}
