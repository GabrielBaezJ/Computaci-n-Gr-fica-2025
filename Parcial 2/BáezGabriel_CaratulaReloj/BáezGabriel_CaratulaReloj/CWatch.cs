using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace BáezGabriel_CaratulaReloj
{
    internal class CWatch
    {
        public void Draw(Graphics g, Rectangle bounds)
        {
            if (g == null) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Determine clock radius and center
            int w = bounds.Width;
            int h = bounds.Height;
            int size = Math.Min(w, h);
            Point center = new Point(bounds.Left + w / 2, bounds.Top + h / 2);
            float radius = size * 0.45f; // leave some padding

            // Draw background
            using (Brush back = new SolidBrush(Color.FromArgb(250, 250, 250)))
            {
                g.FillRectangle(back, bounds);
            }

            // Outer circle
            using (Pen ring = new Pen(Color.DarkSlateGray, Math.Max(2, radius * 0.03f)))
            {
                RectangleF circ = new RectangleF(center.X - radius, center.Y - radius, radius * 2, radius * 2);
                g.DrawEllipse(ring, circ);

                // Inner subtle circle for style
                using (Pen inner = new Pen(Color.LightGray, 1))
                {
                    RectangleF innerCirc = new RectangleF(center.X - radius * 0.97f, center.Y - radius * 0.97f, radius * 1.94f, radius * 1.94f);
                    g.DrawEllipse(inner, innerCirc);
                }
            }

            DateTime now = DateTime.Now;
            int hour = now.Hour % 12;
            int minute = now.Minute;
            int second = now.Second;

            // Draw minute and hour marks
            for (int i = 0; i < 60; i++)
            {
                float angle = i * 6f * (float)Math.PI / 180f; // radians
                float cos = (float)Math.Cos(angle - Math.PI / 2);
                float sin = (float)Math.Sin(angle - Math.PI / 2);

                float outerX = center.X + cos * radius;
                float outerY = center.Y + sin * radius;

                float innerFactor = (i % 5 == 0) ? 0.88f : 0.94f; // longer for hours
                float innerX = center.X + cos * (radius * innerFactor);
                float innerY = center.Y + sin * (radius * innerFactor);

                using (Pen markPen = new Pen(i % 5 == 0 ? Color.Black : Color.Gray, i % 5 == 0 ? Math.Max(2, radius * 0.02f) : 1f))
                {
                    g.DrawLine(markPen, innerX, innerY, outerX, outerY);
                }
            }

            // Draw numerals 1..12
            using (Font numFont = new Font("Arial", Math.Max(10, radius * 0.12f), FontStyle.Bold, GraphicsUnit.Pixel))
            using (Brush numBrush = new SolidBrush(Color.Black))
            {
                for (int n = 1; n <= 12; n++)
                {
                    float angle = n * 30f * (float)Math.PI / 180f; // radians
                    float cos = (float)Math.Cos(angle - Math.PI / 2);
                    float sin = (float)Math.Sin(angle - Math.PI / 2);

                    float numRadius = radius * 0.75f;
                    PointF p = new PointF(center.X + cos * numRadius, center.Y + sin * numRadius);

                    string s = n.ToString();
                    SizeF sz = g.MeasureString(s, numFont);
                    g.DrawString(s, numFont, numBrush, p.X - sz.Width / 2f, p.Y - sz.Height / 2f);
                }
            }

            // Calculate angles for hands (radians, 0 at top)
            float secAngle = (second * 6f) * (float)Math.PI / 180f;
            float minAngle = (minute + second / 60f) * 6f * (float)Math.PI / 180f;
            float hourAngle = ((hour + minute / 60f) * 30f) * (float)Math.PI / 180f;

            // Draw hour hand
            PointF hourEnd = new PointF(
                center.X + (float)Math.Cos(hourAngle - Math.PI / 2) * radius * 0.5f,
                center.Y + (float)Math.Sin(hourAngle - Math.PI / 2) * radius * 0.5f
            );
            using (Pen hourPen = new Pen(Color.Black, Math.Max(4, radius * 0.06f)))
            {
                hourPen.EndCap = LineCap.Round;
                hourPen.StartCap = LineCap.Round;
                g.DrawLine(hourPen, center, hourEnd);
            }

            // Draw minute hand
            PointF minEnd = new PointF(
                center.X + (float)Math.Cos(minAngle - Math.PI / 2) * radius * 0.72f,
                center.Y + (float)Math.Sin(minAngle - Math.PI / 2) * radius * 0.72f
            );
            using (Pen minPen = new Pen(Color.DimGray, Math.Max(3, radius * 0.045f)))
            {
                minPen.EndCap = LineCap.Round;
                minPen.StartCap = LineCap.Round;
                g.DrawLine(minPen, center, minEnd);
            }

            // Draw second hand
            PointF secEnd = new PointF(
                center.X + (float)Math.Cos(secAngle - Math.PI / 2) * radius * 0.85f,
                center.Y + (float)Math.Sin(secAngle - Math.PI / 2) * radius * 0.85f
            );
            using (Pen secPen = new Pen(Color.Red, Math.Max(1, radius * 0.02f)))
            {
                secPen.EndCap = LineCap.Round;
                g.DrawLine(secPen, center, secEnd);

                // counterweight
                PointF back = new PointF(center.X - (float)Math.Cos(secAngle - Math.PI / 2) * radius * 0.18f,
                                         center.Y - (float)Math.Sin(secAngle - Math.PI / 2) * radius * 0.18f);
                g.DrawLine(secPen, center, back);
            }

            // center hub
            using (Brush hub = new SolidBrush(Color.Black))
            {
                float hubR = Math.Max(4f, radius * 0.04f);
                g.FillEllipse(hub, center.X - hubR, center.Y - hubR, hubR * 2, hubR * 2);
            }

            // Optional timestamp small text
            using (Font tfont = new Font("Arial", Math.Max(8, radius * 0.06f), GraphicsUnit.Pixel))
            using (Brush tbrush = new SolidBrush(Color.DarkSlateGray))
            {
                string timeStr = now.ToString("HH:mm:ss");
                SizeF tsz = g.MeasureString(timeStr, tfont);
                g.DrawString(timeStr, tfont, tbrush, center.X - tsz.Width / 2f, center.Y + radius * 0.6f - tsz.Height / 2f);
            }
        }
    }
}
