using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
namespace WinAppRectangle
{
    class CDaisyFlower
    {
        // Datos Miembro (Atributos). 
        // Lado del pentágono. 
        private float side;
        // Segmentos del pentágono. 
        private float a, b, c, d;
        // Ángulos del pentágono. 
        private float angle1, angle2;
        // Pendiente o gradiente de la línea AD. 
        private float mAD;
        // Pendiente o gradiente de la línea BE. 
        private float mBE;
        // Objeto que activa el modo gráfico.
        private Graphics graph;
        // Objeto que maneja un pincel para el relleno. 
        private SolidBrush redBrush;
        // Constante scale factor (Zoom In/Zoom Out). 
        private const float SF = 20;
        // Objeto Punto que representa a los cinco vértices del pentágono. 
        private PointF A, B, C, D, E;
        // Objeto Punto que representa a los vértices auxiliares del pentágono. 
        private PointF F, G, H, I, J;
        // Objeto Punto que representa a los vértices auxiliares del pentágono. 
        private PointF K, L, M, N, O, P, Q, R, S, T, U, V, W, X, Y;

        // ==== Variables para rotación ====
        private float rotationAngle = 0.0f; // Ángulo actual de rotación en grados

        // Centro del modelo (en coordenadas del modelo) y centro en píxeles del canvas
        private float modelCenterX = 0.0f;
        private float modelCenterY = 0.0f;
        private float centerX = 0.0f;
        private float centerY = 0.0f;

        // Función para actualizar el ángulo de rotación
        public void Rotate(float deltaAngle)
        {
            rotationAngle += deltaAngle;
            // Normalizar a [0,360)
            rotationAngle %= 360f;
            if (rotationAngle < 0) rotationAngle += 360f;
        }


        // Funciones Miembro - Métodos. 

        // Constructor sin parámetros. 
        public CDaisyFlower()
        {
            side = 0.0f;
        }

        // Función que lee el lado del pentágono. 
        public void ReadData(TextBox txtSideSide)
        {
            try
            {
                side = float.Parse(txtSideSide.Text);
                if (side <= 0)
                {
                    MessageBox.Show("Ingrese un valor positivo para el lado.");
                    side = 0.0f;
                }
            }
            catch
            {
                MessageBox.Show("Ingreso no válido...");
                side = 0.0f;
            }
        }

        // Función que inicializa los datos y controles del pentágono. 
        public void InitializeData(TextBox txtSide,
                                   PictureBox picCanvas)
        {
            side = 0.0f;
            txtSide.Text = "";
            txtSide.Focus();
            // Reset canvas size to its container viewport so scrollbars disappear
            if (picCanvas != null && picCanvas.Parent != null)
            {
                picCanvas.Size = picCanvas.Parent.ClientSize;
            }
            picCanvas.Refresh();
        }

        // Función que calcula los valores de los cinco vértices del pentágono. 
        private void CalculateMainVertex()
        {
            angle1 = 36.0f * (float)Math.PI / 180.0f;
            angle2 = 72.0f * (float)Math.PI / 180.0f;

            a = side * (float)Math.Cos(angle1);
            b = side * (float)Math.Sin(angle1);
            c = side * (float)Math.Sin(angle2);
            d = side * (float)Math.Cos(angle2);

            A.X = a; A.Y = 0;
            B.X = 0; B.Y = b;
            C.X = 2 * a; C.Y = b;
            D.X = d; D.Y = b + c;
            E.X = d + side; E.Y = b + c;
        }

        // Función que calcula los valores de las pendientes AD y BE.
        private void CalculateSlopes()
        {
            // Guardas para evitar división por cero
            if (Math.Abs(d - a) < 1e-6f) mAD = 0.0f; else mAD = (b + c) / (d - a);
            if (Math.Abs(d + side) < 1e-6f) mBE = 0.0f; else mBE = c / (d + side);
        }

        // Función que calcula los vértices y segmentos de una flor de la Margarita de 5  
        // pétalos a base de cinco pentágonos inscritos en uno más grande.         
        public void CalculateAuxiliarySegmentsVertex(PictureBox picCanvas)
        {
            // No crear Graphics aquí; el dibujo debe realizarse en Paint.

            CalculateMainVertex();
            CalculateSlopes();

            // Evitar operaciones inválidas si pendientes son iguales
            if (Math.Abs(mAD) < 1e-6f)
            {
                // mAD prácticamente cero => no se puede calcular F con fórmula original
                F.X = A.X; F.Y = b;
            }
            else
            {
                F.X = (b + a * mAD) / mAD; F.Y = b;
            }

            if (Math.Abs(mAD - mBE) < 1e-6f)
            {
                H.X = F.X; H.Y = F.Y;
            }
            else
            {
                H.X = (a * mAD + b) / (mAD - mBE); H.Y = H.X * mBE + b;
            }

            float FH = (float)Math.Sqrt((float)Math.Pow(H.X - F.X, 2)
                     + (float)Math.Pow(H.Y - F.Y, 2));
            float BL = FH;
            float KF = FH;
            float BO = BL * (float)Math.Cos(angle1);
            float LO = BL * (float)Math.Sin(angle1);
            float BF = 2 * BO;
            float ZF = KF * (float)Math.Cos(angle2);
            float KZ = KF * (float)Math.Sin(angle2);

            L.X = BO; L.Y = b - LO; K.X = BF - ZF; K.Y = b - KZ;
            M.X = BF + FH + ZF; M.Y = b - KZ;
            N.X = BF + FH + BO; N.Y = b - LO;
            P.X = ZF; P.Y = b + KZ;
            R.X = d - ZF; R.Y = b + c - KZ;
            Q.X = ZF + 2 * FH + BF; Q.Y = b + KZ;
            S.X = d + side + ZF; S.Y = b + c - KZ;
            T.X = d + FH; T.Y = b + c;
            U.X = d + FH + 2 * ZF; U.Y = b + c;

            G.X = BF + FH; G.Y = b;
            I.X = BF + FH + ZF; I.Y = b + KZ;
            J.X = d + FH + ZF; J.Y = b + c - KZ;

            // Calcular el bounding box del conjunto de puntos que serán dibujados
            PointF[] used = new PointF[] { A, M, G, F, K, N, C, Q, I, S, E, U, J, H, T, D, R, L, P, B };

            float minX = used.Min(p => p.X);
            float maxX = used.Max(p => p.X);
            float minY = used.Min(p => p.Y);
            float maxY = used.Max(p => p.Y);

            float widthModel = Math.Max(0.0001f, maxX - minX);
            float heightModel = Math.Max(0.0001f, maxY - minY);

            int margin = 40; // pixels margin around shape

            int parentW = picCanvas.Parent != null ? picCanvas.Parent.ClientSize.Width : (int)(widthModel * SF + margin);
            int parentH = picCanvas.Parent != null ? picCanvas.Parent.ClientSize.Height : (int)(heightModel * SF + margin);

            int newWidth = (int)Math.Ceiling(widthModel * SF) + margin;
            int newHeight = (int)Math.Ceiling(heightModel * SF) + margin;

            // Ensure canvas is at least as big as its viewport
            if (newWidth < parentW) newWidth = parentW;
            if (newHeight < parentH) newHeight = parentH;

            // Ajustar el tamaño del PictureBox para que aparezcan scrollbars si es necesario
            picCanvas.Size = new Size(newWidth, newHeight);

            // Guardar el centro del modelo y centro en pixeles
            modelCenterX = minX + widthModel / 2f;
            modelCenterY = minY + heightModel / 2f;
            centerX = newWidth / 2f;
            centerY = newHeight / 2f;
        }

        // Función que grafica una flor de la Margarita de 5 pétalos  
        // a base de cinco pentágonos rellenados de color rojo. 
        public void FillPolygonPointF(PaintEventArgs e)
        {
            var g = e.Graphics;

            // Si side == 0 no dibujar
            if (side <= 0.0f)
                return;

            // Si los centros no han sido calculados, usar el tamaño del clip
            float cx = centerX; float cy = centerY;
            if (cx <= 0f || cy <= 0f)
            {
                cx = e.ClipRectangle.Width / 2f;
                cy = e.ClipRectangle.Height / 2f;
            }

            var state = g.Save();
            // Rotar alrededor del centro del canvas
            g.TranslateTransform(cx, cy);
            g.RotateTransform(rotationAngle);
            g.TranslateTransform(-cx, -cy);

            // Escalar y centrar a copias locales para no modificar los datos originales
            PointF A_s = new PointF((A.X - modelCenterX) * SF + cx, (A.Y - modelCenterY) * SF + cy);
            PointF K_s = new PointF((K.X - modelCenterX) * SF + cx, (K.Y - modelCenterY) * SF + cy);
            PointF M_s = new PointF((M.X - modelCenterX) * SF + cx, (M.Y - modelCenterY) * SF + cy);
            PointF F_s = new PointF((F.X - modelCenterX) * SF + cx, (F.Y - modelCenterY) * SF + cy);
            PointF G_s = new PointF((G.X - modelCenterX) * SF + cx, (G.Y - modelCenterY) * SF + cy);

            PointF N_s = new PointF((N.X - modelCenterX) * SF + cx, (N.Y - modelCenterY) * SF + cy);
            PointF C_s = new PointF((C.X - modelCenterX) * SF + cx, (C.Y - modelCenterY) * SF + cy);
            PointF Q_s = new PointF((Q.X - modelCenterX) * SF + cx, (Q.Y - modelCenterY) * SF + cy);
            PointF I_s = new PointF((I.X - modelCenterX) * SF + cx, (I.Y - modelCenterY) * SF + cy);

            PointF S_s = new PointF((S.X - modelCenterX) * SF + cx, (S.Y - modelCenterY) * SF + cy);
            PointF E_s = new PointF((E.X - modelCenterX) * SF + cx, (E.Y - modelCenterY) * SF + cy);
            PointF U_s = new PointF((U.X - modelCenterX) * SF + cx, (U.Y - modelCenterY) * SF + cy);
            PointF J_s = new PointF((J.X - modelCenterX) * SF + cx, (J.Y - modelCenterY) * SF + cy);

            PointF T_s = new PointF((T.X - modelCenterX) * SF + cx, (T.Y - modelCenterY) * SF + cy);
            PointF D_s = new PointF((D.X - modelCenterX) * SF + cx, (D.Y - modelCenterY) * SF + cy);
            PointF R_s = new PointF((R.X - modelCenterX) * SF + cx, (R.Y - modelCenterY) * SF + cy);
            PointF H_s = new PointF((H.X - modelCenterX) * SF + cx, (H.Y - modelCenterY) * SF + cy);

            PointF P_s = new PointF((P.X - modelCenterX) * SF + cx, (P.Y - modelCenterY) * SF + cy);
            PointF B_s = new PointF((B.X - modelCenterX) * SF + cx, (B.Y - modelCenterY) * SF + cy);
            PointF L_s = new PointF((L.X - modelCenterX) * SF + cx, (L.Y - modelCenterY) * SF + cy);

            using (var brush = new SolidBrush(Color.Red))
            {
                PointF[] polPoints1 = { A_s, M_s, G_s, F_s, K_s, A_s };
                g.FillPolygon(brush, polPoints1);

                PointF[] polPoints2 = { N_s, C_s, Q_s, I_s, G_s, N_s };
                g.FillPolygon(brush, polPoints2);

                PointF[] polPoints3 = { I_s, S_s, E_s, U_s, J_s, I_s };
                g.FillPolygon(brush, polPoints3);

                PointF[] polPoints4 = { H_s, J_s, T_s, D_s, R_s, H_s };
                g.FillPolygon(brush, polPoints4);

                PointF[] polPoints5 = { L_s, F_s, H_s, P_s, B_s, L_s };
                g.FillPolygon(brush, polPoints5);
            }

            g.Restore(state);
        }

        // Función que cierra un formulario. 
        public void CloseForm(Form ObjForm)
        {
            ObjForm.Close();
        }
    }
}