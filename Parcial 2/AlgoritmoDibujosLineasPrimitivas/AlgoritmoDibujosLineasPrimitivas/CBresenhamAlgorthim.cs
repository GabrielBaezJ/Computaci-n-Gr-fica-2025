using System;
using System.Drawing;

namespace AlgoritmoDibujosLineasPrimitivas
{
    internal class CBresenhamAlgorthim
    {
        public static void DrawLineBresenham(int x1, int y1, int x2, int y2, Bitmap bmp)
        {
            try
            {
                // Calcular diferencias absolutas
                int dx = Math.Abs(x2 - x1);
                int dy = Math.Abs(y2 - y1);

                // Determinar la dirección de movimiento
                int sx = x1 < x2 ? 1 : -1;
                int sy = y1 < y2 ? 1 : -1;

                // Inicializar el parámetro de decisión
                int err = dx - dy;

                // Inicializar la posición actual
                int x = x1;
                int y = y1;

                // Dibujar la línea píxel por píxel
                while (true)
                {
                    // Establecer el píxel actual
                    SetPixelSafe(bmp, x, y, Color.Black);

                    // Si llegamos al punto final, salir del bucle
                    if (x == x2 && y == y2)
                    {
                        break;
                    }

                    // Calcular el error acumulado
                    int e2 = 2 * err;

                    // Decidir si mover en x
                    if (e2 > -dy)
                    {
                        err -= dy;
                        x += sx;
                    }

                    // Decidir si mover en y
                    if (e2 < dx)
                    {
                        err += dx;
                        y += sy;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en Bresenham: {ex.Message}", ex);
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
