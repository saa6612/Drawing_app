using System;
using System.Collections.Generic;
using System.Text;

namespace Drawing_app
{
    internal class Rectangle : Shape
    {
        public Rectangle(Point start, Point end, Color shapeColor)
            : base(start, end, shapeColor)
        {
        }

        public override void drawColoredShape(Graphics g)
        {
            // TODO: Implement rectangle drawing
            // Hint: Use g.DrawRectangle() with a Pen object
            // Need to calculate x, y, width, height from startPoint and endPoint
            // Use Math.Min, Math.Max, and Math.Abs to allow drawing in any direction
            // Example: int x = Math.Min(startPoint.X, endPoint.X);
        }
    }
}
