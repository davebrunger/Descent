namespace WS.Squares.Lib;

public record Square(int X, int Y)
{
    public IEnumerable<Corner> Corners
    {
        get
        {
            yield return new Corner(X, Y);
            yield return new Corner(X + 1, Y);
            yield return new Corner(X + 1, Y + 1);
            yield return new Corner(X, Y + 1);
        }
    }

    public IEnumerable<Line> GetLinesOfSightTo(Square other)
    {
        foreach (var start in Corners)
        {
            foreach(var end in other.Corners)
            {
                yield return new Line(start, end);
            }
        }
    }

    public IEnumerable<Line> GetUnblockedLinesOfSightTo(Square other, Func<Square, bool> isBlocked)
    {
        // Squares on the same X or Y coordinate are blocked if there is a blocked square between them
        if (X == other.X)
        {
            var minY = Math.Min(Y, other.Y);
            var maxY = Math.Max(Y, other.Y);
            for (var y = minY + 1; y < maxY; y++)
            {
                if (isBlocked(new Square(X, y)))
                {
                    yield break;
                }
            }
        }

        if (Y == other.Y)
        {
            var minX = Math.Min(X, other.X);
            var maxX = Math.Max(X, other.X);
            for (var x = minX + 1; x < maxX; x++)
            {
                if (isBlocked(new Square(x, Y)))
                {
                    yield break;
                }
            }
        }

        foreach (var line in GetLinesOfSightTo(other))
        {
            if (!line.IsBlocked(isBlocked))
            {
                yield return line;
            }
        }
    }

    public bool HasUnblockedLineOfSightTo(Square other, Func<Square, bool> isBlocked)
    {
        return GetUnblockedLinesOfSightTo(other, isBlocked).Any();
    }

    public int GetDistanceTo(Square other)
    {
        return Math.Max(Math.Abs(X - other.X), Math.Abs(Y - other.Y));
    }
}
