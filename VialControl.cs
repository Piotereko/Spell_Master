using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace potion_master
{
    public class VialControl : Control
    {
        public Vial Vial { get; private set; }
        private bool isHighlighted;

        public VialControl(Vial vial)
        {
            Vial = vial;
            this.DoubleBuffered = true;
        }

        public void Highlight(bool highlight)
        {
            isHighlighted = highlight;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int width = this.Width - 10;
            int height = this.Height - 10;
            int radius = width / 2;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(5, height - radius, width, radius, 0, 180);
                path.AddLine(5, height - radius / 2, 5, 5);
                path.AddLine(5 + width, 5, 5 + width, height - radius / 2);
                path.CloseFigure();

                if (isHighlighted)
                    g.FillPath(Brushes.Yellow, path);

                g.DrawPath(new Pen(Color.Black, 3), path);
                g.SetClip(path);
                DrawSegments(g, width, height);
                g.ResetClip();
            }
        }

        private void DrawSegments(Graphics g, int width, int height)
        {
            var segments = Vial.GetSegments().ToList();
            int segmentHeight = height / Vial.MaxCapacity;

            for (int i = 0; i < segments.Count; i++)
            {
                using (SolidBrush brush = new SolidBrush(segments[i]))
                {
                    g.FillRectangle(brush, 5, height - segmentHeight * (i + 1), width, segmentHeight);
                    g.DrawRectangle(Pens.Black, 5, height - segmentHeight * (i + 1), width, segmentHeight);
                }
            }
        }
    }
}
