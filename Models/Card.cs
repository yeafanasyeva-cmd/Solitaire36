namespace Solitaire36.Models;

public class Card
{
    public int Rank { get; }
    public string Suit { get; }

    public Card(int rank, string suit)
    {
        Rank = rank;
        Suit = suit;
    }

    public bool IsRed =>
        Suit == "hearts" || Suit == "diamonds";

    public string FileName => $"{Rank}_{Suit}.png";
}