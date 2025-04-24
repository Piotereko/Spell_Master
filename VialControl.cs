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
        private int draggingSegmentIndex = -1;
        private Point dragStartPoint;
        private Color? draggedColor = null;
        private bool isDragging = false;
        private static VialControl currentDragSource = null;
        private int segmentsToPour = 0;
        private GameManager gameManager;

        private Form1 mainForm;

        public VialControl(Vial vial, GameManager manager, Form1 form)
        {
            Vial = vial;
            gameManager = manager;
            mainForm = form;
            this.DoubleBuffered = true;

            this.AllowDrop = true;
            this.MouseDown += VialControl_MouseDown;
            this.MouseMove += VialControl_MouseMove;
           // this.MouseUp += VialControl_MouseUp;
            this.DragEnter += VialControl_DragEnter;
            this.DragDrop += VialControl_DragDrop;
            //this.DragOver += VialControl_DragOver;
           // this.QueryContinueDrag += VialControl_QueryContinueDrag;
        }

        private void VialControl_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var segments = Vial.GetSegments().ToList();
                if (segments.Count == 0) return;

                int gap = 10;
                int totalHeight = this.Height - 10;
                int segmentHeight = (totalHeight - (gap * (segments.Count - 1))) / Vial.MaxCapacity;

                int startY = this.Height - 3;
                for (int i = 0; i < segments.Count; i++)
                {
                    if (e.Y >= startY - segmentHeight && e.Y <= startY)
                    {
                        draggingSegmentIndex = i;
                        draggedColor = segments[i];

                       
                        segmentsToPour = 1;
                        for (int j = i + 1; j < segments.Count; j++)
                        {
                            if (segments[j] == draggedColor.Value)
                                segmentsToPour++;
                            else
                                break;
                        }

                        dragStartPoint = e.Location;
                        break;
                    }
                    startY -= segmentHeight + gap;
                }
            }
        }

        private void VialControl_MouseMove(object sender, MouseEventArgs e)
        {
            if (draggingSegmentIndex >= 0 && draggedColor.HasValue && !isDragging)
            {
                if (Math.Abs(e.X - dragStartPoint.X) > SystemInformation.DragSize.Width / 2 ||
                    Math.Abs(e.Y - dragStartPoint.Y) > SystemInformation.DragSize.Height / 2)
                {
                    isDragging = true;
                    currentDragSource = this;
                    DoDragDrop(new PourData
                    {
                        Color = draggedColor.Value,
                        SegmentCount = segmentsToPour,
                        SourceVial = this.Vial
                    }, DragDropEffects.Move);
                    isDragging = false;
                    draggingSegmentIndex = -1;
                }
            }
        }

        private void VialControl_MouseUp(object sender, MouseEventArgs e)
        {
            draggingSegmentIndex = -1;
            draggedColor = null;
            segmentsToPour = 0;
        }

        private void VialControl_QueryContinueDrag(object sender, QueryContinueDragEventArgs e)
        {
            if (e.Action == DragAction.Cancel || e.Action == DragAction.Drop)
            {
                currentDragSource = null;
            }
        }

        private void VialControl_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(PourData)))
            {
                var pourData = (PourData)e.Data.GetData(typeof(PourData));
                int availableSpace = this.Vial.MaxCapacity - this.Vial.GetSegments().Count();

                if (this.Vial.IsEmpty ||
                    (this.Vial.Peek() == pourData.Color && availableSpace >= pourData.SegmentCount))
                {
                    e.Effect = DragDropEffects.Move;
                    return;
                }
            }
            e.Effect = DragDropEffects.None;
        }

        private void VialControl_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(PourData)))
            {
                var pourData = (PourData)e.Data.GetData(typeof(PourData));
                int availableSpace = this.Vial.MaxCapacity - this.Vial.GetSegments().Count();

                if (this.Vial.IsEmpty ||
                    (this.Vial.Peek() == pourData.Color && availableSpace >= pourData.SegmentCount))
                {
                    e.Effect = DragDropEffects.Move;
                    return;
                }
            }
            e.Effect = DragDropEffects.None;
        }

        private void VialControl_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(PourData)))
            {
                var pourData = (PourData)e.Data.GetData(typeof(PourData));
                int availableSpace = this.Vial.MaxCapacity - this.Vial.GetSegments().Count();

                
                if ((this.Vial.IsEmpty || this.Vial.Peek() == pourData.Color) &&
                    availableSpace >= pourData.SegmentCount)
                {
                    
                    gameManager.PerformMove(pourData.SourceVial, this.Vial,pourData.Color,
                pourData.SegmentCount);

                    
                    this.Invalidate();
                    if (currentDragSource != null && currentDragSource != this)
                    {
                        currentDragSource.Invalidate();
                    }
                    mainForm.RenderVials();
                    mainForm.UpdateUI();
                    mainForm.CheckWinCondition();


                }
            }
            currentDragSource = null;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int width = this.Width - 10;
            int height = this.Height - 10;
            int radius = width;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(5, height - radius, width, radius, 0, 180);
                path.AddLine(5, height - radius / 2, 5, 5);
                path.AddLine(5 + width, 5, 5 + width, height - radius / 2);

                g.DrawPath(new Pen(Color.Black, 5), path);
                g.SetClip(path);
                DrawSegments(g, width, height);
                g.ResetClip();
            }
        }

        private void DrawSegments(Graphics g, int width, int height)
        {
            var segments = Vial.GetSegments().ToList();
            int gap = 10;
            int totalHeight = height - 10;
            int segmentHeight = (totalHeight - (gap * (segments.Count - 1))) / Vial.MaxCapacity;

            int startY = height - 3;

            for (int i = 0; i < segments.Count; i++)
            {
                using (SolidBrush brush = new SolidBrush(segments[i]))
                {
                    g.FillRectangle(brush, 8, startY - segmentHeight, width - 6, segmentHeight);
                    startY -= segmentHeight + gap;
                }
            }
        }

        private class PourData
        {
            public Color Color { get; set; }
            public int SegmentCount { get; set; }
            public Vial SourceVial { get; set; }
        }
    }
}