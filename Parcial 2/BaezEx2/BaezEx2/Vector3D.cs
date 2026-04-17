using System;

namespace BaezEx2
{
    /// <summary>
    /// Representa un vector 3D.
    /// </summary>
    internal class Vector3D
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }

        public Vector3D(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        /// <summary>
        /// Crea una copia de este vector.
        /// </summary>
        public Vector3D Clone()
        {
            return new Vector3D(X, Y, Z);
        }

        /// <summary>
        /// Aplica rotación usando ángulos de Euler (grados).
        /// </summary>
        public void Rotate(float angleX, float angleY, float angleZ)
        {
            float radX = angleX * (float)Math.PI / 180f;
            float radY = angleY * (float)Math.PI / 180f;
            float radZ = angleZ * (float)Math.PI / 180f;

            // Rotación en X
            float sinX = (float)Math.Sin(radX);
            float cosX = (float)Math.Cos(radX);
            float y1 = Y * cosX - Z * sinX;
            float z1 = Y * sinX + Z * cosX;
            Y = y1;
            Z = z1;

            // Rotación en Y
            float sinY = (float)Math.Sin(radY);
            float cosY = (float)Math.Cos(radY);
            float x2 = X * cosY + Z * sinY;
            float z2 = -X * sinY + Z * cosY;
            X = x2;
            Z = z2;

            // Rotación en Z
            float sinZ = (float)Math.Sin(radZ);
            float cosZ = (float)Math.Cos(radZ);
            float x3 = X * cosZ - Y * sinZ;
            float y3 = X * sinZ + Y * cosZ;
            X = x3;
            Y = y3;
        }

        /// <summary>
        /// Aplica traslación (desplazamiento).
        /// </summary>
        public void Translate(float dx, float dy, float dz)
        {
            X += dx;
            Y += dy;
            Z += dz;
        }

        /// <summary>
        /// Aplica escala.
        /// </summary>
        public void Scale(float scale)
        {
            X *= scale;
            Y *= scale;
            Z *= scale;
        }
    }
}
