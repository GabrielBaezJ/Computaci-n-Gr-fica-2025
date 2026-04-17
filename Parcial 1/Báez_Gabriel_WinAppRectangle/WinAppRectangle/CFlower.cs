using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace WinAppRectangle
{
    internal class CFlower
    {
        public void Graficar(Graphics g, float radio, int anchoCanvas, int altoCanvas)
        {
            // Define un lápiz para dibujar los círculos (color negro, grosor 2px).
            Pen pen = new Pen(Color.Black, 2);

            // Calcula el punto central del PictureBox para centrar la figura.
            float centroX = anchoCanvas / 2.0f;
            float centroY = altoCanvas / 2.0f;

            // Bucle para dibujar los 6 círculos exteriores.
            for (int i = 0; i < 6; i++)
            {
                // Calcula el ángulo para posicionar el centro del círculo actual.
                // Los centros están distribuidos equitativamente en una circunferencia (cada 60 grados).
                float angulo = (float)(i * 60 * Math.PI / 180.0); // Convertir a radianes

                // Calcula las coordenadas (x, y) del centro del círculo que vamos a dibujar.
                // La distancia desde el centro del canvas al centro de cada círculo es igual al 'radio'.
                float circuloX = centroX + (float)(radio * Math.Cos(angulo));
                float circuloY = centroY + (float)(radio * Math.Sin(angulo));

                // Dibuja el círculo completo.
                // La función DrawEllipse necesita el punto superior izquierdo del rectángulo
                // que contiene al círculo (de ahí que restemos el radio) y su ancho y alto (2 * radio).
                g.DrawEllipse(pen, circuloX - radio, circuloY - radio, 2 * radio, 2 * radio);
            }

            // Libera los recursos del lápiz.
            pen.Dispose();
        }
    }
}
