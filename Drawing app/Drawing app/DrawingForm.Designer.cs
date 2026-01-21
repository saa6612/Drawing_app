using System.Windows.Forms;
using System.Drawing;

namespace Drawing_app
{
    partial class DrawingForm
    {
        private System.ComponentModel.IContainer components = null;

        private Button btnLine;
        private Button btnRectangle;
        private Button btnEllipse;
        private NumericUpDown numRed;
        private NumericUpDown numGreen;
        private NumericUpDown numBlue;
        private Label lblRed;
        private Label lblGreen;
        private Label lblBlue;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnLine = new Button();
            btnRectangle = new Button();
            btnEllipse = new Button();
            numRed = new NumericUpDown();
            numGreen = new NumericUpDown();
            numBlue = new NumericUpDown();
            lblRed = new Label();
            lblGreen = new Label();
            lblBlue = new Label();
            ((System.ComponentModel.ISupportInitialize)numRed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGreen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBlue).BeginInit();
            SuspendLayout();
            // 
            // btnLine
            // 
            btnLine.Location = new Point(16, 18);
            btnLine.Margin = new Padding(4, 5, 4, 5);
            btnLine.Name = "btnLine";
            btnLine.Size = new Size(100, 46);
            btnLine.TabIndex = 0;
            btnLine.Text = "Line";
            btnLine.UseVisualStyleBackColor = true;
            btnLine.Click += btnLine_Click;
            // 
            // btnRectangle
            // 
            btnRectangle.Location = new Point(124, 18);
            btnRectangle.Margin = new Padding(4, 5, 4, 5);
            btnRectangle.Name = "btnRectangle";
            btnRectangle.Size = new Size(100, 46);
            btnRectangle.TabIndex = 1;
            btnRectangle.Text = "Rectangle";
            btnRectangle.UseVisualStyleBackColor = true;
            btnRectangle.Click += btnRectangle_Click;
            // 
            // btnEllipse
            // 
            btnEllipse.Location = new Point(232, 18);
            btnEllipse.Margin = new Padding(4, 5, 4, 5);
            btnEllipse.Name = "btnEllipse";
            btnEllipse.Size = new Size(100, 46);
            btnEllipse.TabIndex = 2;
            btnEllipse.Text = "Ellipse";
            btnEllipse.UseVisualStyleBackColor = true;
            btnEllipse.Click += btnEllipse_Click;
            // 
            // numRed
            // 
            numRed.Location = new Point(387, 20);
            numRed.Margin = new Padding(4, 5, 4, 5);
            numRed.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            numRed.Name = "numRed";
            numRed.Size = new Size(67, 27);
            numRed.TabIndex = 4;
            numRed.ValueChanged += numRed_ValueChanged;
            // 
            // numGreen
            // 
            numGreen.Location = new Point(493, 20);
            numGreen.Margin = new Padding(4, 5, 4, 5);
            numGreen.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            numGreen.Name = "numGreen";
            numGreen.Size = new Size(67, 27);
            numGreen.TabIndex = 6;
            numGreen.ValueChanged += numGreen_ValueChanged;
            // 
            // numBlue
            // 
            numBlue.Location = new Point(600, 20);
            numBlue.Margin = new Padding(4, 5, 4, 5);
            numBlue.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            numBlue.Name = "numBlue";
            numBlue.Size = new Size(67, 27);
            numBlue.TabIndex = 8;
            numBlue.ValueChanged += numBlue_ValueChanged;
            // 
            // lblRed
            // 
            lblRed.AutoSize = true;
            lblRed.Location = new Point(360, 23);
            lblRed.Margin = new Padding(4, 0, 4, 0);
            lblRed.Name = "lblRed";
            lblRed.Size = new Size(18, 20);
            lblRed.TabIndex = 3;
            lblRed.Text = "R";
            // 
            // lblGreen
            // 
            lblGreen.AutoSize = true;
            lblGreen.Location = new Point(467, 23);
            lblGreen.Margin = new Padding(4, 0, 4, 0);
            lblGreen.Name = "lblGreen";
            lblGreen.Size = new Size(19, 20);
            lblGreen.TabIndex = 5;
            lblGreen.Text = "G";
            // 
            // lblBlue
            // 
            lblBlue.AutoSize = true;
            lblBlue.Location = new Point(573, 23);
            lblBlue.Margin = new Padding(4, 0, 4, 0);
            lblBlue.Name = "lblBlue";
            lblBlue.Size = new Size(18, 20);
            lblBlue.TabIndex = 7;
            lblBlue.Text = "B";
            // 
            // DrawingForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(687, 427);
            Controls.Add(btnLine);
            Controls.Add(btnRectangle);
            Controls.Add(btnEllipse);
            Controls.Add(lblRed);
            Controls.Add(numRed);
            Controls.Add(lblGreen);
            Controls.Add(numGreen);
            Controls.Add(lblBlue);
            Controls.Add(numBlue);
            Margin = new Padding(4, 5, 4, 5);
            Name = "DrawingForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Drawing Program";
            ((System.ComponentModel.ISupportInitialize)numRed).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGreen).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBlue).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}