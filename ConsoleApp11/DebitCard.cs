using System;
using System.Collections.Generic;
using System.Text;
namespace CardApp
{
    class DebitCard : Card
    {
        public DebitCard(int id, string cardNumber, decimal balance)
            : base(id, cardNumber, balance) { }

        public override bool WithDraw(decimal amount)
        {
            if (amount <= 0 || amount > Balance)
                return false;

            Balance -= amount;
            return true;
        }

        public override string ToString()
        {
            return $"Debit Card | Id: {Id} | Number: {this.MaskCardNumber()} | Balance: {Balance} | Bonus: {Bonus}";
        }
    }
}
