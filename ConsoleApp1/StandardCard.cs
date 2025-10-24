namespace ConsoleApp1
{
    internal class StandardCard: Card
    {
        public StandardCard(int cardNumber, string overName, double balance, double annualFee) : base(cardNumber, overName, balance, annualFee) { }


        public override void Withdraw (double amount)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
                double cashBack = amount * 1 / 100;
                Balance += cashBack;
                Console.WriteLine($"cashback:{cashBack}AZN   New balans: {Balance}AZN");
            }
            else Console.WriteLine("Insufficient balance");
        }

    }
}
