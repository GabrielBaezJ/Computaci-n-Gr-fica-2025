using System;
using System.Drawing;

namespace BaezEx2
{

    internal class CIsometricProjection
    {
        // Ángulos isométricos (120° entre ejes)
        private const float ISO_ANGLE_X = 0f;        // Eje X horizontal (hacia la derecha)
        private const float ISO_ANGLE_Y = 120f;      // Eje Y a 120°
        private const float ISO_ANGLE_Z = 240f;      // Eje Z a 240°

        // Escala para la proyección (ajustar el tamaño en pantalla)
        private float scale = 0.866f; // cos(30°) para isométrica estándar

        // Centro de la proyección en pantalla
        private float centerX = 400f;
        private float centerY = 300f;

        // Escala de profundidad para efecto visual
        private float depthScale = 1f;

        public CIsometricProjection(float scale = 0.866f, float centerX = 400f, float centerY = 300f)
        {
            this.scale = scale;
            this.centerX = centerX;
            this.centerY = centerY;
        }

        public PointF Project(Vector3D point)
        {
            // Ángulos en radianes
            float angleX = ISO_ANGLE_X * (float)Math.PI / 180f;
            float angleY = ISO_ANGLE_Y * (float)Math.PI / 180f;
            float angleZ = ISO_ANGLE_Z * (float)Math.PI / 180f;

            // Cálculo de las componentes 2D usando isometría
            // Eje X: dirigido a la derecha
            float x2d = point.X * (float)Math.Cos(angleX) * scale;
            float y2d_x = point.X * (float)Math.Sin(angleX) * scale;

            // Eje Y: dirigido a 120°
            float x2d_y = point.Y * (float)Math.Cos(angleY) * scale;
            float y2d_y = point.Y * (float)Math.Sin(angleY) * scale;

            // Eje Z: dirigido a 240°
            float x2d_z = point.Z * (float)Math.Cos(angleZ) * scale;
            float y2d_z = point.Z * (float)Math.Sin(angleZ) * scale;

            // Sumar las contribuciones de cada eje
            float screenX = x2d + x2d_y + x2d_z + centerX;
            float screenY = y2d_x + y2d_y + y2d_z + centerY;

            return new PointF(screenX, screenY);
        }

        public PointF[] ProjectPoints(Vector3D[] points)
        {
            PointF[] projected = new PointF[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                projected[i] = Project(points[i]);
            }
            return projected;
        }

        public float GetDepth(Vector3D point)
        {
            return point.Z;
        }

        public float GetAverageDepth(Vector3D[] points)
        {
            float sum = 0;
            foreach (var point in points)
            {
                sum += point.Z;
            }
            return sum / points.Length;
        }

        // Propiedades para ajustar la proyección
        public float Scale
        {
            get { return scale; }
            set { scale = value; }
        }

        public float CenterX
        {
            get { return centerX; }
            set { centerX = value; }
        }

        public float CenterY
        {
            get { return centerY; }
            set { centerY = value; }
        }
    }
}
