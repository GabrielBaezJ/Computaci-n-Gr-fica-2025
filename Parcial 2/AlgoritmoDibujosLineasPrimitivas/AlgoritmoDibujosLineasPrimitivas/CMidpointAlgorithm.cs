using System;
using System.Drawing;

namespace AlgoritmoDibujosLineasPrimitivas
{
    /// <summary>
    /// Clase que implementa el algoritmo del Punto Medio (Midpoint Line Algorithm)
    /// para rasterización de líneas usando la ecuación implícita de la línea
    /// </summary>
    internal class CMidpointAlgorithm
    {
        public static void DrawLineMidpoint(int x1, int y1, int x2, int y2, Bitmap bmp)
        {
            try
            {
                // Calcular diferencias
                int dx = x2 - x1;
                int dy = y2 - y1;

                // Determinar dirección de movimiento
                int sx = dx >= 0 ? 1 : -1;
                int sy = dy >= 0 ? 1 : -1;

                // Trabajar con valores absolutos
                dx = Math.Abs(dx);
                dy = Math.Abs(dy);

                int x = x1;
                int y = y1;

                // Caso 1: Línea más horizontal que vertical (|dy| <= |dx|)
                if (dx >= dy)
                {
                    int d = 2 * dy - dx;  // Parámetro de decisión inicial
                    int incrE = 2 * dy;   // Incremento para E
                    int incrNE = 2 * (dy - dx);  // Incremento para NE

                    for (int i = 0; i <= dx; i++)
                    {
                        SetPixelSafe(bmp, x, y, Color.Black);

                        if (d <= 0)
                        {
                            d += incrE;
                        }
                        else
                        {
                            d += incrNE;
                            y += sy;
                        }
                        x += sx;
                    }
                }
                // Caso 2: Línea más vertical que horizontal (|dy| > |dx|)
                else
                {
                    int d = 2 * dx - dy;  // Parámetro de decisión inicial
                    int incrN = 2 * dx;   // Incremento para N
                    int incrNE = 2 * (dx - dy);  // Incremento para NE

                    for (int i = 0; i <= dy; i++)
                    {
                        SetPixelSafe(bmp, x, y, Color.Black);

                        if (d <= 0)
                        {
                            d += incrN;
                        }
                        else
                        {
                            d += incrNE;
                            x += sx;
                        }
                        y += sy;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en Punto Medio: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Establece un píxel de forma segura, validando que esté dentro del Bitmap
        /// </summary>
        private static void SetPixelSafe(Bitmap bmp, int x, int y, Color color)
        {
            if (x >= 0 && x < bmp.Width && y >= 0 && y < bmp.Height)
            {
                bmp.SetPixel(x, y, color);
            }
        }
    }
}
