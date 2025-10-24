namespace ConsoleApp1
{
    internal class PremiumCard : Card
    {

        public PremiumCard(int cardNumber, string overName, double balance, double annualFee) : base(cardNumber, overName, balance, annualFee) { }
        public override void Withdraw(double amount)
        {
            double MonthlyLimit = 5000;
            double TotalWithdraw = 0;

            if (TotalWithdraw + amount > MonthlyLimit)
            {
                Console.WriteLine("Aylıq 5000 AZN  limiti kecildi.");
                return;
            }


            if (Balance >= amount)
            {
                Balance -= amount;
                double cashBack = amount * 3 / 100;
                Balance += cashBack;
                TotalWithdraw += amount;
                Console.WriteLine($"cashback:{cashBack}AZN   New balans: {Balance}AZN");
            }
            else Console.WriteLine("Insufficient balance");
        }

    }
}
