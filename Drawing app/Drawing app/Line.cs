using System;
using System.Collections.Generic;
using System.Text;

namespace Drawing_app
{
    internal class Line : Shape
    {
        public Line(Point start, Point end, Color shapeColor)
            : base(start, end, shapeColor)
        {
        }

        public override void drawColoredShape(Graphics g)
        {
            // TODO: Implement line drawing
            // Hint: Use g.DrawLine() with a Pen object
            // Create a Pen with the color and draw from startPoint to endPoint
        }
    }
}
