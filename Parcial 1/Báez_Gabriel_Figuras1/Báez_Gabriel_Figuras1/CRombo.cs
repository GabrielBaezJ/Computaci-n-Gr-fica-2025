using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Báez_Gabriel_Figuras1
{
    internal class CRombo
    {
        // Datos miembro
        private float mDiagonalMayor; // Diagonal Mayor del rombo
        private float mMinorDiagonal; // Diagonal Menor del rombo
        private float mSide;          // Lado del rombo (para el perímetro)
        private float mPerimeter;
        private float mArea;

        // Constructor
        public CRombo()
        {
            mDiagonalMayor = 0.0f;
            mMinorDiagonal = 0.0f;
            mSide = 0.0f;
            mPerimeter = 0.0f;
            mArea = 0.0f;
        }

        // Función que lee los datos de entrada del rombo
        // Ahora toma txtDiagonalMayor, txtMinorDiagonal y txtSide
        public void ReadData(TextBox txtDiagonalMayor, TextBox txtMinorDiagonal, TextBox txtSide)
        {
            // Intentar parsear la Diagonal Mayor
            if (!float.TryParse(txtDiagonalMayor.Text, out mDiagonalMayor))
            {
                MessageBox.Show("Ingreso no válido para la Diagonal Mayor.", "Mensaje de error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mDiagonalMayor = 0.0f;
            }

            // Intentar parsear la Diagonal Menor
            if (!float.TryParse(txtMinorDiagonal.Text, out mMinorDiagonal))
            {
                MessageBox.Show("Ingreso no válido para la Diagonal Menor.", "Mensaje de error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mMinorDiagonal = 0.0f;
            }

            // Intentar parsear el Lado
            if (!float.TryParse(txtSide.Text, out mSide))
            {
                MessageBox.Show("Ingreso no válido para el Lado.", "Mensaje de error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mSide = 0.0f;
            }
        }

        // Función que calcula el perímetro del rombo
        public void PerimeterRombo() // Nuevo nombre para la función del perímetro
        {
            // El perímetro de un rombo es 4 veces la longitud de un lado.
            mPerimeter = 4 * mSide;
        }

        // Función que calcula el área del rombo
        public void AreaRombo() // Nuevo nombre para la función del área
        {
            // El área de un rombo es (Diagonal Mayor * Diagonal Menor) / 2
            mArea = (mDiagonalMayor * mMinorDiagonal) / 2.0f;
        }

        // Función que imprime el perímetro y el área del rombo
        public void PrintData(TextBox txtPerimeter, TextBox txtArea)
        {
            txtPerimeter.Text = mPerimeter.ToString();
            txtArea.Text = mArea.ToString();
        }

        // Función que inicializa los datos y controles del rombo con PictureBox
        public void InitializeData(TextBox txtDiagonalMayor, TextBox txtMinorDiagonal, TextBox txtSide, // Nuevos TextBoxes para entrada
                                    TextBox txtPerimeter, TextBox txtArea, PictureBox picCanvas)
        {
            mDiagonalMayor = 0.0f;
            mMinorDiagonal = 0.0f;
            mSide = 0.0f;
            mPerimeter = 0.0f;
            mArea = 0.0f;

            txtDiagonalMayor.Text = string.Empty;
            txtMinorDiagonal.Text = string.Empty;
            txtSide.Text = string.Empty;
            txtPerimeter.Text = string.Empty;
            txtArea.Text = string.Empty;
            txtDiagonalMayor.Focus(); // Enfocamos en el TextBox de la Diagonal Mayor

            if (picCanvas != null)
                picCanvas.Refresh();
        }

        // Sobrecarga sin PictureBox
        public void InitializeData(TextBox txtDiagonalMayor, TextBox txtMinorDiagonal, TextBox txtSide, // Nuevos TextBoxes para entrada
                                    TextBox txtPerimeter, TextBox txtArea)
        {
            mDiagonalMayor = 0.0f;
            mMinorDiagonal = 0.0f;
            mSide = 0.0f;
            mPerimeter = 0.0f;
            mArea = 0.0f;

            txtDiagonalMayor.Text = string.Empty;
            txtMinorDiagonal.Text = string.Empty;
            txtSide.Text = string.Empty;
            txtPerimeter.Text = string.Empty;
            txtArea.Text = string.Empty;
            txtDiagonalMayor.Focus();
        }

        // Función que cierra un formulario.
        public void CloseForm(Form ObjForm)
        {
            if (ObjForm != null)
                ObjForm.Close();
        }
    }
}
