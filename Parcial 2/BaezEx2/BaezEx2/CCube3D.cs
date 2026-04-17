using System;
using System.Collections.Generic;
using System.Drawing;

namespace BaezEx2
{
    internal class CCube3D
    {
        private const float SIZE = 100f;

        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }

        public Color FaceColor { get; set; }
        public Color EdgeColor { get; set; }

        // Los 8 vértices del cubo en coordenadas 3D (almacenados como originales)
        private Vector3D[] verticesOriginal;
        private Vector3D[] verticesCurrent;

        public CCube3D(float x, float y, float z, Color? faceColor = null, Color? edgeColor = null)
        {
            X = x;
            Y = y;
            Z = z;
            FaceColor = faceColor ?? Color.LightBlue;
            EdgeColor = edgeColor ?? Color.Black;

            // Inicializar los 8 vértices del cubo
            InitializeVertices();
        }
        private void InitializeVertices()
        {
            verticesOriginal = new Vector3D[8];
            verticesCurrent = new Vector3D[8];

            // Vértices en orden (inicio en la esquina inferior-frontal-izquierda, en sentido horario y luego arriba)
            verticesOriginal[0] = new Vector3D(X, Y, Z);                           // 0: LBF (Left-Bottom-Front)
            verticesOriginal[1] = new Vector3D(X + SIZE, Y, Z);                   // 1: RBF (Right-Bottom-Front)
            verticesOriginal[2] = new Vector3D(X + SIZE, Y + SIZE, Z);            // 2: RBB (Right-Bottom-Back)
            verticesOriginal[3] = new Vector3D(X, Y + SIZE, Z);                   // 3: LBB (Left-Bottom-Back)

            verticesOriginal[4] = new Vector3D(X, Y, Z + SIZE);                   // 4: LTF (Left-Top-Front)
            verticesOriginal[5] = new Vector3D(X + SIZE, Y, Z + SIZE);            // 5: RTF (Right-Top-Front)
            verticesOriginal[6] = new Vector3D(X + SIZE, Y + SIZE, Z + SIZE);     // 6: RTB (Right-Top-Back)
            verticesOriginal[7] = new Vector3D(X, Y + SIZE, Z + SIZE);            // 7: LTB (Left-Top-Back)

            // Copiar los vértices actuales
            for (int i = 0; i < 8; i++)
            {
                verticesCurrent[i] = verticesOriginal[i].Clone();
            }
        }

        public Vector3D[] GetVertices()
        {
            return verticesCurrent;
        }

        public Vector3D[] GetOriginalVertices()
        {
            return verticesOriginal;
        }

        public void ApplyTransform(float rotX, float rotY, float rotZ, float scale, float transX, float transY, float transZ)
        {
            // Este método ya no se usa directamente desde Frm3D_Paint
            // Se mantiene por compatibilidad, pero las transformaciones se hacen en Frm3D_Paint

            // Reiniciar los vértices actuales desde los originales
            for (int i = 0; i < 8; i++)
            {
                verticesCurrent[i] = verticesOriginal[i].Clone();
            }

            // Aplicar transformaciones a cada vértice
            foreach (var vertex in verticesCurrent)
            {
                // Aplicar rotación
                if (Math.Abs(rotX) > 0.01f || Math.Abs(rotY) > 0.01f || Math.Abs(rotZ) > 0.01f)
                {
                    vertex.Rotate(rotX, rotY, rotZ);
                }

                // Aplicar escala
                if (Math.Abs(scale - 1f) > 0.01f)
                {
                    vertex.Scale(scale);
                }

                // Aplicar traslación final
                vertex.Translate(transX, transY, transZ);
            }
        }

        public static int[][] GetEdges()
        {
            return new int[][]
            {
                // Base inferior (Z = 0)
                new int[] { 0, 1 },
                new int[] { 1, 2 },
                new int[] { 2, 3 },
                new int[] { 3, 0 },

                // Base superior (Z = SIZE)
                new int[] { 4, 5 },
                new int[] { 5, 6 },
                new int[] { 6, 7 },
                new int[] { 7, 4 },

                // Aristas verticales
                new int[] { 0, 4 },
                new int[] { 1, 5 },
                new int[] { 2, 6 },
                new int[] { 3, 7 }
            };
        }

        /// <summary>
        /// Define las 6 caras del cubo (grupos de 4 vértices).
        /// </summary>
        public static int[][] GetFaces()
        {
            return new int[][]
            {
                new int[] { 0, 1, 2, 3 },   // Frente (Z = 0)
                new int[] { 4, 5, 6, 7 },   // Atrás (Z = SIZE)
                new int[] { 0, 1, 5, 4 },   // Inferior (Y = 0)
                new int[] { 2, 3, 7, 6 },   // Superior (Y = SIZE)
                new int[] { 0, 3, 7, 4 },   // Izquierda (X = 0)
                new int[] { 1, 2, 6, 5 }    // Derecha (X = SIZE)
            };
        }

        /// <summary>
        /// Calcula la normal de una cara (para determinar visibilidad).
        /// </summary>
        public static Vector3D CalculateFaceNormal(Vector3D[] vertices, int[] faceIndices)
        {
            Vector3D v0 = vertices[faceIndices[0]];
            Vector3D v1 = vertices[faceIndices[1]];
            Vector3D v2 = vertices[faceIndices[2]];

            // Vectores de los lados de la cara
            Vector3D edge1 = new Vector3D(v1.X - v0.X, v1.Y - v0.Y, v1.Z - v0.Z);
            Vector3D edge2 = new Vector3D(v2.X - v0.X, v2.Y - v0.Y, v2.Z - v0.Z);

            // Producto cruz para obtener la normal
            Vector3D normal = new Vector3D(
                edge1.Y * edge2.Z - edge1.Z * edge2.Y,
                edge1.Z * edge2.X - edge1.X * edge2.Z,
                edge1.X * edge2.Y - edge1.Y * edge2.X
            );

            return normal;
        }
    }
}
