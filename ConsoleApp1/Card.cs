namespace ConsoleApp1
{
    internal class Card
    {
        private int _cardNumber;
        private string _ownerName;
        private double _balance;
        private double _annualFee;

        public Card(int cardNumber,string overName,double balance,double annualFee)
        {
            this._cardNumber = cardNumber;   
            this._ownerName = overName;
            this._balance = balance;
            this._annualFee = annualFee;
        }
        public int CardNumber { get { return _cardNumber; } }
        public string OwnerName { get { return _ownerName; } set { _ownerName = value; } }
        public double Balance { get { return _balance; } set { _balance = value; } }
        public double AnnualFee { get {return _annualFee;} set { _annualFee = value; } }
       public void Deposit(double amount)
        {
            if(amount > 0)
            {
                Balance += amount;
                Console.WriteLine($"Deposited: {amount}  Balance: {Balance}");
            }
            else
            {
                Console.WriteLine("Deposit amount must be greater than 0.");
            }
        }
        public virtual void Withdraw(double amount)
        {
            if(amount > 0 &&  Balance>=amount)
            {
                Balance -= amount;
                Console.WriteLine($"Withdrew: {amount}  Balance: {Balance}");
            }
           else
            {
                Console.WriteLine("Insufficient balance.");
            }
        }
    }
}
