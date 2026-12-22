using System;
using CardApp;
#region Task1
CardService service = new CardService();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1 - Add card");
    Console.WriteLine("2 - Search card");
    Console.WriteLine("0 - Exit");
    Console.Write("Choose: ");
    string choice = Console.ReadLine();

    if (choice == "0")
        break;

    if (choice == "1")
    {
        Console.Write("Card type (1 - Debit, 2 - Credit): ");
        string type = Console.ReadLine();

        Console.Write("Id: ");
        bool idOk = int.TryParse(Console.ReadLine(), out int id);

        Console.Write("Card number (16 digits): ");
        string number = Console.ReadLine();

        Console.Write("Balance: ");
        bool balanceOk = decimal.TryParse(Console.ReadLine(), out decimal balance);

        Console.Write("Bank (ABB, Kapital, Leo): ");
        string bank = Console.ReadLine();

        if (!idOk || !balanceOk || balance < 0)
        {
            Console.WriteLine("Id or balance is wrong");
            continue;
        }

        Card card;

        if (type == "1")
        {
            card = new DebitCard(id, number, balance, bank);
        }
        else if (type == "2")
        {
            Console.Write("Limit: ");
            decimal.TryParse(Console.ReadLine(), out decimal limit);

            if (limit <= 0)
            {
                Console.WriteLine("Limit must be positive");
                continue;
            }

            card = new CreditCard(id, number, balance, bank, limit);
        }
        else
        {
            Console.WriteLine("Card type is wrong");
            continue;
        }

        if (card.CardNumber != "" && card.Bank != "")
            service.AddCard(card);
    }
    else if (choice == "2")
    {
        Console.Write("Card number: ");
        string searchNumber = Console.ReadLine();

        string searchCard = service.SearchCard(searchNumber);
        Console.WriteLine(searchCard);
    }
    else
    {
        Console.WriteLine("Wrong choice");
    }
}
#endregion