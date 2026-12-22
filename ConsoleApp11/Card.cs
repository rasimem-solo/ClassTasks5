using System;
using System.Collections.Generic;
using System.Text;

namespace CardApp
{
    abstract class Card
    {
        private string cardNumber = "";
        private string bank = "";

        public int Id { get; set; }
        public decimal Balance { get; protected set; }
        public decimal Bonus { get; set; }

        public string Bank
        {
            get { return bank; }
            set
            {
                if (value == "ABB" || value == "Kapital" || value == "Leo")
                    bank = value;
                else
                    Console.WriteLine("Bank must be ABB, Kapital or Leo");
            }
        }

        public string CardNumber
        {
            get { return cardNumber; }
            set
            {
                if (value != null && value.Length == 16 && value.All(char.IsDigit))
                    cardNumber = value;
                else
                    Console.WriteLine("Card number must consist of exactly 16 digits");
            }
        }

        public Card(int id, string cardNumber, decimal balance, string bank)
        {
            Id = id;
            CardNumber = cardNumber;
            Balance = balance;
            Bank = bank;
        }

        public abstract bool WithDraw(decimal amount);
    }
}
