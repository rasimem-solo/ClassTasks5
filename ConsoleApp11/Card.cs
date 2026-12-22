using System;
using System.Collections.Generic;
using System.Text;

using System;
using System.Linq;

namespace CardApp
{
    abstract class Card
    {
        private string cardNumber = "";

        public int Id { get; set; }
        public decimal Balance { get; protected set; }
        public decimal Bonus { get; protected set; }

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

        public Card(int id, string cardNumber, decimal balance)
        {
            Id = id;
            CardNumber = cardNumber;
            Balance = balance;
        }

        public abstract bool WithDraw(decimal amount);
    }
}
