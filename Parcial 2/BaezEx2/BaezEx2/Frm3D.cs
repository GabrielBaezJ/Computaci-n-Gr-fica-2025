using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaezEx2
{
    public partial class Frm3D : Form
    {
        private CCross3D cross3D;
        private CIsometricProjection projection;
        private float rotationX = 25f;  
        private float rotationY = 35f;
        private float rotationZ = 0f;
        private float scaleValue = 1f;
        private float translationX = 0f;
        private float translationY = 0f;
        private float translationZ = 0f;
        private Timer animationTimer;

        public Frm3D()
        {
            InitializeComponent();
           
            cross3D = new CCross3D();
            
            projection = new CIsometricProjection(0.45f, 512f, 300f);

            this.DoubleBuffered = true;
            this.Paint += Frm3D_Paint;
            this.KeyDown += Frm3D_KeyDown;
            this.KeyPreview = true;
            this.Focus();

            animationTimer = new Timer();
            animationTimer.Interval = 16;
            animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        private void Frm3D_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.Clear(Color.White);

                List<CCube3D> cubes = cross3D.GetCubes();
                
                if (cubes == null || cubes.Count == 0)
                    return;

                // Calcular el centro de la cruz (punto central entre todos los cubos)
                float centerCrossX = 200f;  // Centro aproximado de la cruz
                float centerCrossY = 200f;
                float centerCrossZ = 200f;

                foreach (var cube in cubes)
                {
                    // Obtener los vértices originales del cubo
                    Vector3D[] originalVertices = cube.GetOriginalVertices();
                    if (originalVertices == null) continue;

                    // Clonar y aplicar transformaciones
                    Vector3D[] transformedVertices = new Vector3D[originalVertices.Length];
                    for (int i = 0; i < originalVertices.Length; i++)
                    {
                        transformedVertices[i] = originalVertices[i].Clone();
                        
                        // Trasladar al origen para rotación
                        transformedVertices[i].X -= centerCrossX;
                        transformedVertices[i].Y -= centerCrossY;
                        transformedVertices[i].Z -= centerCrossZ;

                        // Aplicar rotación
                        if (Math.Abs(rotationX) > 0.01f || Math.Abs(rotationY) > 0.01f || Math.Abs(rotationZ) > 0.01f)
                        {
                            transformedVertices[i].Rotate(rotationX, rotationY, rotationZ);
                        }

                        // Aplicar escala
                        if (Math.Abs(scaleValue - 1f) > 0.01f)
                        {
                            transformedVertices[i].Scale(scaleValue);
                        }

                        // Trasladar de vuelta al centro de la cruz
                        transformedVertices[i].X += centerCrossX;
                        transformedVertices[i].Y += centerCrossY;
                        transformedVertices[i].Z += centerCrossZ;

                        // Aplicar traslación final
                        transformedVertices[i].Translate(translationX, translationY, translationZ);
                    }

                    // Actualizar los vértices actuales del cubo
                    Vector3D[] currentVertices = cube.GetVertices();
                    for (int i = 0; i < currentVertices.Length && i < transformedVertices.Length; i++)
                    {
                        currentVertices[i].X = transformedVertices[i].X;
                        currentVertices[i].Y = transformedVertices[i].Y;
                        currentVertices[i].Z = transformedVertices[i].Z;
                    }
                }

                List<(CCube3D cube, float depth)> cubesWithDepth = new List<(CCube3D, float)>();

                foreach (var cube in cubes)
                {
                    Vector3D[] vertices = cube.GetVertices();
                    if (vertices != null && vertices.Length > 0)
                    {
                        float avgDepth = projection.GetAverageDepth(vertices);
                        cubesWithDepth.Add((cube, avgDepth));
                    }
                }

                cubesWithDepth = cubesWithDepth.OrderBy(x => x.depth).ToList();

                foreach (var (cube, _) in cubesWithDepth)
                {
                    DrawCube(e.Graphics, cube);
                }

                DrawInfo(e.Graphics);
            }
            catch (Exception ex)
            {
                e.Graphics.DrawString($"Error: {ex.Message}", new Font("Arial", 10), Brushes.Red, 10, 10);
            }
        }
        private void DrawCube(Graphics g, CCube3D cube)
        {
            try
            {
                Vector3D[] vertices = cube.GetVertices();
                if (vertices == null || vertices.Length < 8)
                    return;

                PointF[] projectedVertices = projection.ProjectPoints(vertices);
                if (projectedVertices == null || projectedVertices.Length < 8)
                    return;

                int[][] faces = CCube3D.GetFaces();
                foreach (int[] face in faces)
                {
                    if (face == null || face.Length < 3)
                        continue;

                    // Validar que todos los índices de la cara sean válidos
                    bool validFace = true;
                    foreach (int index in face)
                    {
                        if (index < 0 || index >= projectedVertices.Length)
                        {
                            validFace = false;
                            break;
                        }
                    }

                    if (!validFace)
                        continue;

                    PointF[] facePoints = new PointF[face.Length];
                    for (int i = 0; i < face.Length; i++)
                    {
                        facePoints[i] = projectedVertices[face[i]];
                    }

                    Vector3D[] faceVertices = new Vector3D[face.Length];
                    for (int i = 0; i < face.Length; i++)
                    {
                        faceVertices[i] = vertices[face[i]];
                    }
                    Vector3D normal = CCube3D.CalculateFaceNormal(faceVertices, face);

                    Color shadedColor = ApplyShadow(cube.FaceColor, normal);
                    Brush faceBrush = new SolidBrush(shadedColor);

                    if (facePoints.Length > 0)
                    {
                        g.FillPolygon(faceBrush, facePoints);
                    }
                    faceBrush.Dispose();
                }

                int[][] edges = CCube3D.GetEdges();
                Pen edgePen = new Pen(cube.EdgeColor, 1.2f);

                foreach (int[] edge in edges)
                {
                    if (edge == null || edge.Length < 2)
                        continue;

                    // Validar que los índices de la arista sean válidos
                    if (edge[0] >= 0 && edge[0] < projectedVertices.Length &&
                        edge[1] >= 0 && edge[1] < projectedVertices.Length)
                    {
                        g.DrawLine(edgePen, projectedVertices[edge[0]], projectedVertices[edge[1]]);
                    }
                }

                edgePen.Dispose();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en DrawCube: {ex.Message}");
            }
        }
        private Color ApplyShadow(Color baseColor, Vector3D normal)
        {
         
            float length = (float)Math.Sqrt(normal.X * normal.X + normal.Y * normal.Y + normal.Z * normal.Z);
            if (length < 0.001f) return baseColor;

            normal.X /= length;
            normal.Y /= length;
            normal.Z /= length;

            Vector3D lightDir = new Vector3D(1f, 1f, 1.5f);
            length = (float)Math.Sqrt(lightDir.X * lightDir.X + lightDir.Y * lightDir.Y + lightDir.Z * lightDir.Z);
            lightDir.X /= length;
            lightDir.Y /= length;
            lightDir.Z /= length;

            float intensity = normal.X * lightDir.X + normal.Y * lightDir.Y + normal.Z * lightDir.Z;
            intensity = (intensity + 1f) / 2f;
            intensity = Math.Max(0.4f, Math.Min(1f, intensity));

            int r = (int)(baseColor.R * intensity);
            int gr = (int)(baseColor.G * intensity);
            int b = (int)(baseColor.B * intensity);

            return Color.FromArgb(r, gr, b);
        }

        private void DrawInfo(Graphics g)
        {
            Font infoFont = new Font("Arial", 9);
            Brush infoBrush = new SolidBrush(Color.Black);

            string info = $"Cruz 3D - Proyección Isométrica\n" +
                         $"Rotación X: {rotationX:F1}° | Y: {rotationY:F1}° | Z: {rotationZ:F1}°\n" +
                         $"Escala: {scaleValue:F2}x\n" +
                         $"\n" +
                         $"Controles:\n" +
                         $"↑/↓: Rotar X  |  ←/→: Rotar Y  |  Q/E: Rotar Z\n" +
                         $"+/-: Escala  |  R: Reset  |  ESC: Salir\n" +
                         $"Total de cubos: {cross3D.GetCubes().Count}";

            g.DrawString(info, infoFont, infoBrush, 10, 10);

            infoFont.Dispose();
            infoBrush.Dispose();
        }

        private void Frm3D_KeyDown(object sender, KeyEventArgs e)
        {
            float rotationStep = 3f;
            float scaleStep = 0.05f;

            switch (e.KeyCode)
            {
                case Keys.Left:
                    rotationY -= rotationStep;
                    break;
                case Keys.Right:
                    rotationY += rotationStep;
                    break;
                case Keys.Up:
                    rotationX -= rotationStep;
                    break;
                case Keys.Down:
                    rotationX += rotationStep;
                    break;
                case Keys.Q:
                    rotationZ -= rotationStep;
                    break;
                case Keys.E:
                    rotationZ += rotationStep;
                    break;
                case Keys.Add:
                case Keys.Oemplus:
                    scaleValue += scaleStep;
                    break;
                case Keys.Subtract:
                case Keys.OemMinus:
                    scaleValue -= scaleStep;
                    scaleValue = Math.Max(0.1f, scaleValue);
                    break;
                case Keys.R:
                    rotationX = 25f;
                    rotationY = 35f;
                    rotationZ = 0f;
                    scaleValue = 1f;
                    translationX = 0f;
                    translationY = 0f;
                    translationZ = 0f;
                    break;
                case Keys.Escape:
                    this.Close();
                    break;
            }

            e.Handled = true;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            animationTimer?.Stop();
            animationTimer?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
