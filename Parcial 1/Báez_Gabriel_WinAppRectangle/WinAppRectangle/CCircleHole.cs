using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinAppRectangle
{
    internal class CCircleHole
    {
        private float radio;
        private Bitmap canvasBmp;

        public void InitializeData(TextBox txtRadio, PictureBox picCanvas)
        {
            txtRadio.Clear();
            if (picCanvas.Image != null)
            {
                picCanvas.Image.Dispose();
                picCanvas.Image = null;
            }

            canvasBmp = new Bitmap(Math.Max(1, picCanvas.Width), Math.Max(1, picCanvas.Height));
            using (Graphics g = Graphics.FromImage(canvasBmp))
            {
                g.Clear(Color.White);
            }

            picCanvas.Image = canvasBmp;
            txtRadio.Focus();
        }

        public void ReadData(TextBox txtRadio)
        {
            if (!float.TryParse(txtRadio.Text, out radio) || radio <= 0f)
            {
                MessageBox.Show("Por favor ingresa un radio válido y positivo.",
                                "Valor inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                radio = 0f;
            }
        }

        public void PlotShape(PictureBox picCanvas)
        {
            if (radio <= 0f) return;

            if (canvasBmp == null ||
                canvasBmp.Width != picCanvas.Width ||
                canvasBmp.Height != picCanvas.Height)
            {
                canvasBmp?.Dispose();
                canvasBmp = new Bitmap(picCanvas.Width, picCanvas.Height);
                picCanvas.Image = canvasBmp;
            }

            using (Graphics g = Graphics.FromImage(canvasBmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                float width = picCanvas.Width;
                float height = picCanvas.Height;
                float cx = width / 2f;
                float cy = height / 2f;

                
                float maxSpan = Math.Min(width, height) * 0.45f;
                float scale = 1f;
                if (radio > maxSpan)
                    scale = maxSpan / radio;

                float r = radio * scale;

                
                float d = r * 1.0f; 

                Pen pen = new Pen(Color.Black, 2f);

                // Círculo central
                g.DrawEllipse(pen, cx - r, cy - r, 2 * r, 2 * r);

                g.DrawEllipse(pen, cx - r, cy - d - r, 2 * r, 2 * r); 
                g.DrawEllipse(pen, cx - r, cy + d - r, 2 * r, 2 * r); 
                g.DrawEllipse(pen, cx - d - r, cy - r, 2 * r, 2 * r); 
                g.DrawEllipse(pen, cx + d - r, cy - r, 2 * r, 2 * r); 

                float innerR = r * 0.3f;
                using (Brush blackBrush = new SolidBrush(Color.Black))
                {
                    g.FillEllipse(blackBrush, cx - innerR, cy - innerR, 2 * innerR, 2 * innerR);
                }

                pen.Dispose();
            }

            picCanvas.Invalidate();
        }
    }
}