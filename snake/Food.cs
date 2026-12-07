using System;
using System.Collections.Generic;
using System.Text;

namespace snake
{
    public class Food : IFood
    {
        private readonly Random _random = new Random();
        public Point Position { get; private set; }

        public void Respawn(int maxWidth, int maxHeight, IReadOnlyList<Point> occupiedPositions)
        {
            Point newPos;
            do
            {
                int x = _random.Next(1, maxWidth - 1);
                int y = _random.Next(1, maxHeight - 1);
                newPos = new Point(x, y);
            }
            while (occupiedPositions.Contains(newPos));

            Position = newPos;
        }

        public void Draw()
        {
            Console.SetCursorPosition(Position.X, Position.Y);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("@");
            Console.ResetColor();
        }
    }
}
