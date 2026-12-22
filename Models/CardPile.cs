
namespace Solitaire36.Models;

public class CardPile
{
    public int Index { get; }
    public List<Card> Cards { get; } = new();

    public CardPile(int index)
    {
        Index = index;
    }

    public CardPile(int index, Card card)
    {
        Index = index;
        Cards.Add(card);
    }
}
