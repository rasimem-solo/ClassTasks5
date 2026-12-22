using System;
using System.Collections.Generic;
using System.Text;

namespace CardApp
{
    static class CardExtensions
    {
        public static string MaskCardNumber(this Card card)
        {
            if (card.CardNumber.Length != 16)
                return "";

            return card.CardNumber.Substring(0, 4) + " **** **** " + card.CardNumber.Substring(12);
        }

        public static bool ExpenseWithBonus(this Card card, decimal amount)
        {
            if (!card.WithDraw(amount))
                return false;

            if (card.Bank == "ABB")
                card.Bonus += amount * 0.02m;
            else if (card.Bank == "Kapital")
                card.Bonus += amount * 0.03m;
            else if (card.Bank == "Leo")
                card.Bonus += amount * 0.04m;

            return true;
        }
    }
}