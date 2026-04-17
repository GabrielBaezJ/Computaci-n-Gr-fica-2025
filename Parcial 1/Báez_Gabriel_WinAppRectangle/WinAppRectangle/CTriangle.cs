using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace WinAppRectangle
{
    internal class CTriangle
    {
            // Datos Miembro (Atributos). 

            // Lado 1 del triángulo. 
            private float a;
            // Lado 2 del triángulo. 
            private float b;
            // Lado 3 del triángulo. 
            private float c;
            // Perímetro del triángulo. 
            private float perimeter;
            // Área del triángulo. 
            private float area;
            // Objeto que activa el modo gráfico. 
            private Graphics mGraph;
            // Objeto bolígrafo que dibuja o escribe en un lienzo (canvas). 
            private Pen mPen;
            // Constante scale factor (Zoom In/Zoom Out). 
            private const float SF = 10;
            // Objeto Punto que representa al vértice A del triángulo. 
            private PointF A;
            // Objeto Punto que representa al vértice B del triángulo. 
            private PointF B;
            // Objeto Punto que representa al vértice C del triángulo. 
            private PointF C;
            // Ángulo A del triángulo. 
            private float angleA; // Funciones Miembro (Métodos). 

            // Constructor sin parámetros. 
            public CTriangle()
            {
                a = 0.0f; b = 0.0f; c = 0.0f;
                perimeter = 0.0f; area = 0.0f;
            }

            // Función que lee los tres lados del triángulo. 
            public void ReadData(TextBox txtSideA,
                                 TextBox txtSideB,
                                 TextBox txtSideC)
            {
                try
                {
                    a = ParseFloat(txtSideA.Text);
                    b = ParseFloat(txtSideB.Text);
                    c = ParseFloat(txtSideC.Text);
                }
                catch
                {
                    MessageBox.Show("Ingreso no válido...");
                }
            }

            // Helper: parse float allowing comma as decimal separator and handling thousands
            private float ParseFloat(string s)
            {
                if (string.IsNullOrWhiteSpace(s))
                    throw new FormatException("Empty input");

                s = s.Trim();
                // Remove non-breaking spaces
                s = s.Replace('\u00A0', ' ');
                s = s.Replace(" ", ""); // remove spaces used as thousands separators

                bool hasDot = s.Contains('.');
                bool hasComma = s.Contains(',');

                string normalized = s;
                float result;

                // Case: both separators present -> decide by last occurrence
                if (hasDot && hasComma)
                {
                    int lastDot = s.LastIndexOf('.');
                    int lastComma = s.LastIndexOf(',');
                    if (lastDot > lastComma)
                    {
                        // dot is decimal separator, remove commas (thousands)
                        normalized = s.Replace(",", "");
                        if (float.TryParse(normalized, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out result))
                            return result;
                    }
                    else
                    {
                        // comma is decimal separator, remove dots (thousands) and replace comma with dot
                        normalized = s.Replace(".", "").Replace(',', '.');
                        if (float.TryParse(normalized, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out result))
                            return result;
                    }
                }
                else if (hasComma)
                {
                    // Treat comma as decimal separator
                    normalized = s.Replace('.', ' ');
                    normalized = normalized.Replace(" ", "");
                    normalized = normalized.Replace(',', '.');
                    if (float.TryParse(normalized, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out result))
                        return result;
                }
                else
                {
                    // Only dots or no separator - try invariant
                    if (float.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out result))
                        return result;
                }

                // Fallback: try current culture
                if (float.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out result))
                    return result;

                // Last resort: try es-ES
                var es = CultureInfo.GetCultureInfo("es-ES");
                if (float.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, es, out result))
                    return result;

                throw new FormatException($"Unable to parse float from '{s}'");
            }

            private float SemiperimeterTriangle()
            {
                return ((a + b + c) / 2);
            }
            public void PerimeterTriangle()
            {
                float s = SemiperimeterTriangle();
                perimeter = 2 * s;
            }

            public void AreaTriangle()
            {
                float s = SemiperimeterTriangle();
                area = (float)Math.Sqrt(s * (s - a) * (s - b) * (s - c));
            }

            // Función que imprime el perímetro y el área del triángulo. 
            public void PrintData(TextBox txtPerimeter, TextBox txtArea)
            {
                txtPerimeter.Text = perimeter.ToString(CultureInfo.CurrentCulture);
                txtArea.Text = area.ToString(CultureInfo.CurrentCulture);
            }

            // Función que inicializa los datos y controles del triángulo. 
            public void InitializeData(TextBox txtSideA, TextBox txtSideB,
                                       TextBox txtSideC, TextBox txtPerimeter,
                                       TextBox txtArea, PictureBox picCanvas)
            {
                a = 0.0f; b = 0.0f; c = 0.0f;
                perimeter = 0.0f; area = 0.0f;
                txtSideA.Text = ""; txtSideB.Text = ""; txtSideC.Text = "";
                txtPerimeter.Text = ""; txtArea.Text = "";
                // Mantiene el cursor titilando en una caja de texto. 
                txtSideA.Focus();
                picCanvas.Refresh();
            }

            // Función que valida la existencia de un triángulo. 
            public bool CheckTriangle()
            {
                if ((a + b > c) && (a + c > b) && (b + c > a))
                {
                    return (true);
                }
                else // !((mA + mB > mC) && (mA + mC > mB) && (mB + mC > mA)) 
                    return (false);
            }

            // Función que calcula el ángulo A del triángulo. 
            private void CalculateAngleA()
            {
                angleA = (float)Math.Acos((b * b + c * c - a * a) / (2 * b * c));
            }

            // Función que calcula los valores de los tres vértices del triángulo.   
            private void CalculateVertex()
            {
                A.X = 0.0f; A.Y = 0.0f;
                B.X = c; B.Y = 0.0f;

                CalculateAngleA();

                C.X = b * (float)Math.Cos(angleA);
                C.Y = b * (float)Math.Sin(angleA);
            }

            // Función que grafica un triángulo en base a los tres 
            // vértices, representados por tres puntos en un plano. 
            public void PlotShape(PictureBox picCanvas)
            {
                mGraph = picCanvas.CreateGraphics();
                mPen = new Pen(Color.Blue, 3);

                CalculateVertex();

                // Graficar las tres líneas que conforman un triángulo. 
                mGraph.DrawLine(mPen, A.X * SF, A.Y * SF, B.X * SF, B.Y * SF);
                mGraph.DrawLine(mPen, A.X * SF, A.Y * SF, C.X * SF, C.Y * SF);
                mGraph.DrawLine(mPen, B.X * SF, B.Y * SF, C.X * SF, C.Y * SF);
            }

            // Función que cierra un formulario. 
            public void CloseForm(Form ObjForm)
            {
                ObjForm.Close();
            }
    }

}
