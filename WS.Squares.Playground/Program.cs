using SkiaSharp;
using WS.Squares.Lib;

var start = new Square(2, 8);
var end = new Square(8, 4);

//var squares = new Line(start, end).SquaresPassedThrough.ToList();

var squareSize = 100;
var gridSize = (X: 10, Y: 10);

using var bitmap = new SKBitmap(gridSize.X * squareSize, gridSize.Y * squareSize);
using var canvas = new SKCanvas(bitmap);

canvas.Clear(SKColors.White);

// Draw squares passed through

using var passthroughPaint = new SKPaint
{
    Color = SKColors.Cyan,
    Style = SKPaintStyle.Fill
};

//foreach(var (X, Y) in squares)
//{
//    canvas.DrawRect(X * squareSize, Y * squareSize, squareSize, squareSize, passthroughPaint);
//}

// Draw a grid of squares

using var gridPaint = new SKPaint
{
    Color = SKColors.Black,
    Style = SKPaintStyle.Stroke,
    StrokeWidth = 1
};

for (int i = 0; i < gridSize.X; i++)
{
    for (int j = 0; j < gridSize.Y; j++)
    {
        canvas.DrawRect(i * squareSize, j * squareSize, squareSize, squareSize, gridPaint);
    }
}

// Draw a path between the two intersections

using var pathPaint = new SKPaint
{
    Color = SKColors.Blue,
    Style = SKPaintStyle.Stroke,
    StrokeWidth = 5
};

foreach (var line in start.GetLinesOfSightTo(end))
{
    using var path = new SKPath();
    path.MoveTo(line.Start.X * squareSize, line.Start.Y * squareSize);
    path.LineTo(line.End.X * squareSize, line.End.Y * squareSize);
    canvas.DrawPath(path, pathPaint);
}

// Draw points

//using var dotPaint = new SKPaint
//{
//    Color = SKColors.Red,
//    Style = SKPaintStyle.Fill
//};

//canvas.DrawCircle(start.X * squareSize, start.Y * squareSize, 10, dotPaint);
//canvas.DrawCircle(end.X * squareSize, end.Y * squareSize, 10, dotPaint);

var stream =  new SKFileWStream("squares.png");
bitmap.Encode(stream, SKEncodedImageFormat.Png, 100);
