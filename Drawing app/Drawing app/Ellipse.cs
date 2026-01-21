using System;
using System.Collections.Generic;
using System.Text;

namespace Drawing_app
{
    internal class Ellipse : Shape
    {
        public Ellipse(Point start, Point end, Color shapeColor)
            : base(start, end, shapeColor)
        {
        }

        public override void drawColoredShape(Graphics g)
        {
            // TODO: Implement ellipse drawing
            // Hint: Use g.DrawEllipse() with a Pen object
            // Need to calculate x, y, width, height from startPoint and endPoint
            // Same approach as Rectangle - use Math.Min, Math.Max, and Math.Abs
        }
    }
}