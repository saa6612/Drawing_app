using System;
using System.Collections.Generic;
using System.Text;

namespace Drawing_app
{
    internal abstract class Shape
    {
        protected Point startPoint;
        protected Point endPoint;
        protected Color color;

        public Shape(Point start, Point end, Color shapeColor)
        {
            startPoint = start;
            endPoint = end;
            color = shapeColor;
        }

        // Required polymorphic method - must be overridden
        public abstract void drawColoredShape(Graphics g);
    }
}
