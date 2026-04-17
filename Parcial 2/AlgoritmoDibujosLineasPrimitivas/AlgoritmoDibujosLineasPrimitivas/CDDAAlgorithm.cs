using System;
using System.Drawing;

namespace AlgoritmoDibujosLineasPrimitivas
{
    internal class CDDAAlgorithm
    {
        public static void DrawLineDDA(int x1, int y1, int x2, int y2, Bitmap bmp)
        {
            try
            {
                // Calcular las diferencias
                float dx = x2 - x1;
                float dy = y2 - y1;

                // Determinar el número de pasos (usar la diferencia más grande)
                float steps = Math.Abs(dx) >= Math.Abs(dy) ? Math.Abs(dx) : Math.Abs(dy);

                // Si los puntos son iguales, dibujar un píxel
                if (steps == 0)
                {
                    SetPixelSafe(bmp, x1, y1, Color.Black);
                    return;
                }

                // Calcular los incrementos
                float xIncrement = dx / steps;
                float yIncrement = dy / steps;

                // Inicializar la posición actual
                float x = x1;
                float y = y1;

                // Dibujar cada píxel de la línea
                for (int i = 0; i <= (int)steps; i++)
                {
                    // Redondear a las coordenadas enteras más cercanas
                    int pixelX = (int)Math.Round(x);
                    int pixelY = (int)Math.Round(y);

                    SetPixelSafe(bmp, pixelX, pixelY, Color.Black);

                    // Incrementar posición
                    x += xIncrement;
                    y += yIncrement;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en DDA: {ex.Message}", ex);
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
