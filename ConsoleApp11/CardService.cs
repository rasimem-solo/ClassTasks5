using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace CardApp
{

    class CardService : ICardService
    {
        private static Card[] cards = new Card[0];

        public void AddCard(Card card)
        {
            if (card.CardNumber == "")
            {
                Console.WriteLine("Card without a valid number cannot be added");
                return;
            }

            foreach (Card item in cards)
            {
                if (item.CardNumber == card.CardNumber)
                {
                    Console.WriteLine("This card number already exists");
                    return;
                }
            }

            Array.Resize(ref cards, cards.Length + 1);
            cards[cards.Length - 1] = card;
        }

        public string SearchCard(string cardNumber)
        {
            foreach (Card item in cards)
            {
                if (item.CardNumber == cardNumber)
                    return item.ToString();
            }

            return "Card not found";
        }
    }
}
namespace CardApp
{
    interface ICardService
    {
        void AddCard(Card card);
        string SearchCard(string cardNumber);
    }
}