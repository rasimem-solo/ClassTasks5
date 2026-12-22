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
    }
}