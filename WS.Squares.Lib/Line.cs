namespace WS.Squares.Lib;

public record Line(Corner Start, Corner End)
{
    private static IEnumerable<Square> GetSquaresPassedThrough(Corner start, Corner end)
    {
        var xdiff = end.X - start.X;
        var ydiff = end.Y - start.Y;

        var lengths = new[] { Math.Abs(xdiff), Math.Abs(ydiff) }
            .OrderByDescending(l => l)
            .ToArray();

        var numberOfPoints = 1 + (lengths[0] % lengths[1] == 0
            ? lengths[0]
            : lengths[0] * lengths[1]);

        return Enumerable.Range(1, numberOfPoints - 1)
            .Select(i => {
                var t = (float)i / numberOfPoints;
                var x = start.X + t * xdiff;
                var y = start.Y + t * ydiff;
                return new Square((int)x, (int)y);
            })
            .Distinct();
    }

    public IEnumerable<Square> SquaresPassedThrough
    {
        get
        {
            if (Start.X == End.X) // Vertical line
            {
                // A Blocked Square either side of the line will block it
                return
                    GetSquaresPassedThrough(new Corner(Start.X - 1, Start.Y), End).
                    Concat(GetSquaresPassedThrough(new Corner(Start.X + 1, Start.Y), End));
            }
            if (Start.Y == End.Y) // Horizontal line
            {
                // A Blocked Square either side of the line will block it
                return
                    GetSquaresPassedThrough(new Corner(Start.X, Start.Y - 1), End).
                    Concat(GetSquaresPassedThrough(new Corner(Start.X, Start.Y + 1), End));
            }
            return GetSquaresPassedThrough(Start, End);
        }
    }

    public bool IsBlocked(Func<Square, bool> isBlocked)
    {
        return SquaresPassedThrough.All(s => !isBlocked(s));
    }
}
