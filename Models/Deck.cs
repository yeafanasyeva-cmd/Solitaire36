
using Solitaire36.Models;

namespace Solitaire36.Models;

public static class Deck
{
    private static readonly string[] Suits =
        { "hearts", "spades", "diamonds", "clubs" };

    public static List<CardPile> Create()
    {
        var piles = new List<CardPile>();
        int index = 0;

        for (int rank = 14; rank >= 6; rank--)
        {
            foreach (string suit in Suits)
            {
                piles.Add(new CardPile(
                    index,
                    new Card(rank, suit)));

                index++;
            }
        }

        for (int i = 0; i < 4; i++)
            piles.Add(new CardPile(index++));

        return piles;
    }
}
