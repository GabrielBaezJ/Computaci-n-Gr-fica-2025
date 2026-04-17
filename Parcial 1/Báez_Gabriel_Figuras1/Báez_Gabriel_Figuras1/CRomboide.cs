using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Báez_Gabriel_Figuras1
{
    internal class CRomboide
    {
        // Datos miembro
        private float mHeight;    // Altura del romboide
        private float mBaseMayor; // Base del romboide (longitud de uno de los lados paralelos)
        private float mSide;      // Lado adyacente del romboide (longitud del otro par de lados paralelos)
        private float mPerimeter;
        private float mArea;

        // Constructor
        public CRomboide()
        {
            mHeight = 0.0f;
            mBaseMayor = 0.0f;
            mSide = 0.0f;
            mPerimeter = 0.0f;
            mArea = 0.0f;
        }

        // Función que lee los datos de entrada del romboide
        // Ahora toma txtHeight, txtBaseMayor y txtSide
        public void ReadData(TextBox txtHeight, TextBox txtBaseMayor, TextBox txtSide)
        {
            // Intentar parsear la Altura
            if (!float.TryParse(txtHeight.Text, out mHeight))
            {
                MessageBox.Show("Ingreso no válido para la Altura.", "Mensaje de error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mHeight = 0.0f;
            }

            // Intentar parsear la Base Mayor
            if (!float.TryParse(txtBaseMayor.Text, out mBaseMayor))
            {
                MessageBox.Show("Ingreso no válido para la Base.", "Mensaje de error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mBaseMayor = 0.0f;
            }

            // Intentar parsear el Lado Adyacente (Side)
            if (!float.TryParse(txtSide.Text, out mSide))
            {
                MessageBox.Show("Ingreso no válido para el Lado Adyacente.", "Mensaje de error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mSide = 0.0f;
            }
        }

        // Función que calcula el perímetro del romboide
        public void PerimeterRomboide() // Nuevo nombre para la función del perímetro
        {
            // El perímetro de un romboide (paralelogramo) es 2 * (base + lado_adyacente)
            mPerimeter = 2 * (mBaseMayor + mSide);
        }

        // Función que calcula el área del romboide
        public void AreaRomboide() // Nuevo nombre para la función del área
        {
            // El área de un romboide es base * altura
            mArea = mBaseMayor * mHeight;
        }

        // Función que imprime el perímetro y el área del romboide
        public void PrintData(TextBox txtPerimeter, TextBox txtArea)
        {
            txtPerimeter.Text = mPerimeter.ToString();
            txtArea.Text = mArea.ToString();
        }

        // Función que inicializa los datos y controles del romboide con PictureBox
        public void InitializeData(TextBox txtHeight, TextBox txtBaseMayor, TextBox txtSide, // Nuevos TextBoxes para entrada
                                    TextBox txtPerimeter, TextBox txtArea, PictureBox picCanvas)
        {
            mHeight = 0.0f;
            mBaseMayor = 0.0f;
            mSide = 0.0f;
            mPerimeter = 0.0f;
            mArea = 0.0f;

            txtHeight.Text = string.Empty;
            txtBaseMayor.Text = string.Empty;
            txtSide.Text = string.Empty;
            txtPerimeter.Text = string.Empty;
            txtArea.Text = string.Empty;
            txtHeight.Focus(); // Enfocamos en el TextBox de la Altura

            if (picCanvas != null)
                picCanvas.Refresh();
        }

        // Sobrecarga sin PictureBox
        public void InitializeData(TextBox txtHeight, TextBox txtBaseMayor, TextBox txtSide, // Nuevos TextBoxes para entrada
                                    TextBox txtPerimeter, TextBox txtArea)
        {
            mHeight = 0.0f;
            mBaseMayor = 0.0f;
            mSide = 0.0f;
            mPerimeter = 0.0f;
            mArea = 0.0f;

            txtHeight.Text = string.Empty;
            txtBaseMayor.Text = string.Empty;
            txtSide.Text = string.Empty;
            txtPerimeter.Text = string.Empty;
            txtArea.Text = string.Empty;
            txtHeight.Focus();
        }

        // Función que cierra un formulario.
        public void CloseForm(Form ObjForm)
        {
            if (ObjForm != null)
                ObjForm.Close();
        }
    }
}
