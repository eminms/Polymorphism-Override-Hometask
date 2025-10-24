namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Card standardCard = new StandardCard(513674232, "John Doe", 1000, 50);
            Card premiumCard = new PremiumCard(613232, "Jane Smith", 2000, 100);
            Card businessCard = new BusinessCard(713232, "Acme Corp", 5000, 200);
            standardCard.Deposit(500);
            standardCard.Withdraw(200);
            businessCard.Withdraw(500);
            premiumCard.Withdraw(500);
        }
    }
}
