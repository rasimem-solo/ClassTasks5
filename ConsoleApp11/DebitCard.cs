using System;
using System.Collections.Generic;
using System.Text;
namespace CardApp
{
    class DebitCard : Card
    {
        public DebitCard(int id, string cardNumber, decimal balance, string bank)
            : base(id, cardNumber, balance, bank) { }

        public override bool WithDraw(decimal amount)
        {
            if (amount <= 0 || amount > Balance)
                return false;

            Balance -= amount;
            return true;
        }

        public override string ToString()
        {
            return $"Debit Card | Id: {Id} | Bank: {Bank} | Number: {this.MaskCardNumber()} | Balance: {Balance} | Bonus: {Bonus}";
        }
    }
}
