using Solitaire36.Models;

namespace Solitaire36.Services;

public class CardMovement
{
    public bool CanPlace(Card moving, Card? target)
    {
        if (target == null)
            return true;

        bool rankOk =
            moving.Rank == target.Rank - 1;

        bool colorOk =
            moving.IsRed != target.IsRed;

        return rankOk && colorOk;
    }
}