using Drawing_app;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Drawing_app
{
    public partial class DrawingForm : Form
    {
        private enum ShapeType { Line, Rectangle, Ellipse }

        private ShapeType currentShapeType = ShapeType.Line;
        private Color currentColor = Color.Black;
        private bool isDrawing = false;
        private Point startPoint;
        private Point currentPoint;

        private List<Shape> drawnShapes = new List<Shape>();
        private Shape currentShape = null;

        // TODO: Add double buffering variables
        // private Bitmap backgroundBitmap;
        // private Graphics backgroundGraphics;

        public DrawingForm()
        {
            InitializeComponent();
            // TODO: Call InitializeDrawing() method
        }

        // TODO: Implement this method
        // Create bitmap: new Bitmap(width, height)
        // Create graphics: Graphics.FromImage(bitmap)
        // Fill background: graphics.Clear(Color.White)
        private void InitializeDrawing()
        {
            // TODO: Initialize double buffering
            // Create backgroundBitmap with this.ClientSize.Width and this.ClientSize.Height
            // Create backgroundGraphics from the bitmap
            // Clear the background to white
            // Set this.DoubleBuffered = true;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (e.Button == MouseButtons.Left)
            {
                isDrawing = true;
                startPoint = e.Location;
                currentPoint = e.Location;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            // TODO: Implement dynamic shape sizing
            // If isDrawing is true:
            //   Update currentPoint to e.Location
            //   Create currentShape using CreateShape()
            //   Call this.Invalidate() to trigger repaint
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            // TODO: Implement shape completion
            // If left button and isDrawing:
            //   Set isDrawing to false
            //   Create final shape using CreateShape()
            //   Add to drawnShapes list
            //   Draw shape to backgroundGraphics using drawColoredShape()
            //   Set currentShape to null
            //   Call this.Invalidate()
        }

        private Shape CreateShape(Point start, Point end, Color color)
        {
            switch (currentShapeType)
            {
                case ShapeType.Line:
                    return new Line(start, end, color);
                case ShapeType.Rectangle:
                    return new Rectangle(start, end, color);
                case ShapeType.Ellipse:
                    return new Ellipse(start, end, color);
                default:
                    return new Line(start, end, color);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // TODO: Implement painting
            // Draw backgroundBitmap to e.Graphics
            // If currentShape is not null, call its drawColoredShape() method
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // TODO: Implement resize handling
            // Create new larger bitmap
            // Copy old bitmap contents to preserve drawings
            // Dispose old graphics and bitmap
            // Update references to new bitmap and graphics
        }

        // Button click handlers - Complete
        private void btnLine_Click(object sender, EventArgs e)
        {
            currentShapeType = ShapeType.Line;
        }

        private void btnRectangle_Click(object sender, EventArgs e)
        {
            currentShapeType = ShapeType.Rectangle;
        }

        private void btnEllipse_Click(object sender, EventArgs e)
        {
            currentShapeType = ShapeType.Ellipse;
        }

        // TODO: Implement color update methods
        private void numRed_ValueChanged(object sender, EventArgs e)
        {
            UpdateColor();
        }

        private void numGreen_ValueChanged(object sender, EventArgs e)
        {
            UpdateColor();
        }

        private void numBlue_ValueChanged(object sender, EventArgs e)
        {
            UpdateColor();
        }

        // TODO: Implement this method
        // Use Color.FromArgb((int)numRed.Value, (int)numGreen.Value, (int)numBlue.Value)
        private void UpdateColor()
        {
            // TODO: Set currentColor from RGB numeric controls
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            // TODO: Dispose graphics resources
            // backgroundGraphics.Dispose()
            // backgroundBitmap.Dispose()
        }
    }
}