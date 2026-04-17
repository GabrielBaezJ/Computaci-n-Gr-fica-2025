using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinAppRectangle
{
    internal class CStar
    {
        // Radio ingresado por el usuario (unidades lógicas)
        private float mRadio;

        // Factor de escala para convertir unidades lógicas a píxeles
        private const float SF = 20f;

        public CStar()
        {
            mRadio = 0;
        }

        public void ReadData(TextBox txtRadio)
        {
            if (string.IsNullOrWhiteSpace(txtRadio.Text))
            {
                MessageBox.Show("Ingrese el radio.", 
                              "Error de Entrada", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Error);
                return;
            }

            if (!float.TryParse(txtRadio.Text, out float value) || value <= 0f)
            {
                MessageBox.Show("Ingreso no válido. Ingrese un número mayor que cero.", 
                              "Error de Entrada", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Error);
                return;
            }

            mRadio = value;
        }

        public void InitializeData(TextBox txtRadio, PictureBox pctGraphic)
        {
            mRadio = 0;
            txtRadio.Text = "";
            txtRadio.Focus();
            pctGraphic.Invalidate();
        }

        public void PlotShape(PictureBox pctGraphic)
        {
            if (mRadio <= 0f)
            {
                MessageBox.Show("Radio no definido o inválido.", 
                              "Error", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Warning);
                return;
            }

            // En lugar de usar CreateGraphics, establecemos el manejador Paint
            pctGraphic.Paint += (sender, e) => DrawStar(e.Graphics, pctGraphic);
            // Forzar el redibujado
            pctGraphic.Invalidate();
        }

        private void DrawStar(Graphics g, PictureBox pctGraphic, float altura = 2f)
        {
            // Convertir radio lógico a píxeles
            float rPix = mRadio * SF;
            float alturaPix = altura * SF;

            using (Pen penBorde = new Pen(Color.DarkBlue, 2))
            using (Pen penPentagono = new Pen(Color.DarkRed, 2))
            using (Brush relleno = new SolidBrush(Color.Gold))
            {
                // Limpiar fondo
                g.Clear(pctGraphic.BackColor);

                // Centro del PictureBox
                float cx = pctGraphic.Width / 2f;
                float cy = pctGraphic.Height / 2f;

                // Parámetros geométricos
                double apotema = rPix * Math.Cos(Math.PI / 5.0);   // a = r_p * cos(π/5)
                double R = apotema + alturaPix;                    // radio exterior (puntas)
                int n = 5;                                         // 5 puntas (pentágono base)

                // Arrays de puntos
                PointF[] verticesPentagono = new PointF[n];
                PointF[] puntasEstrella = new PointF[n];

                double anguloInicial = Math.PI / 2; // 90°, punta hacia arriba

                // ===== Calcular vértices del pentágono =====
                for (int k = 0; k < n; k++)
                {
                    double theta = anguloInicial + 2 * Math.PI * k / n;
                    float x = (float)(cx + rPix * Math.Cos(theta));
                    float y = (float)(cy - rPix * Math.Sin(theta)); // eje Y invertido
                    verticesPentagono[k] = new PointF(x, y);
                }

                // ===== Calcular puntas exteriores =====
                for (int k = 0; k < n; k++)
                {
                    double phi = anguloInicial + (2 * Math.PI * k / n) + Math.PI / n;
                    float x = (float)(cx + R * Math.Cos(phi));
                    float y = (float)(cy - R * Math.Sin(phi));
                    puntasEstrella[k] = new PointF(x, y);
                }

                // ===== Dibujar triángulos (puntitas de estrella) =====
                for (int k = 0; k < n; k++)
                {
                    int k1 = (k + 1) % n;
                    PointF[] tri = new PointF[]
                    {
                        verticesPentagono[k],
                        verticesPentagono[k1],
                        puntasEstrella[k]
                    };
                    g.FillPolygon(relleno, tri);
                    g.DrawPolygon(penBorde, tri);
                }

                // ===== Dibujar pentágono base =====
                g.DrawPolygon(penPentagono, verticesPentagono);
            }
        }

        public void PrintData(TextBox txtRadio)
        {
            txtRadio.Text = mRadio.ToString("F2");
        }

        public void CloseForm(Form ObjForm)
        {
            ObjForm.Close();
        }
    }
}
