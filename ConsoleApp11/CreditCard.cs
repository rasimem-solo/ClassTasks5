using System;

namespace CardApp
{
    class CreditCard : Card
    {
        private decimal limit;

        public decimal Limit
        {
            get { return limit; }
            set
            {
                if (value > 0)
                    limit = value;
                else
                    Console.WriteLine("Limit must be positive");
            }
        }

        public CreditCard(int id, string cardNumber, decimal balance, string bank, decimal limit)
            : base(id, cardNumber, balance, bank)
        {
            Limit = limit;
        }

        public override bool WithDraw(decimal amount)
        {
            if (amount <= 0)
                return false;

            if (amount <= Balance)
            {
                Balance -= amount;
                return true;
            }

            decimal missing = amount - Balance;

            if (missing > limit)
                return false;

            Balance = 0;
            limit -= missing;
            return true;
        }

        public override string ToString()
        {
            return $"Credit Card | Id: {Id} | Bank: {Bank} | Number: {this.MaskCardNumber()} | Balance: {Balance} | Limit: {Limit} | Bonus: {Bonus}";
        }
    }
}