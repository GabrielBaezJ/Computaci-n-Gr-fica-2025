using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Báez_Gabriel_Figuras1
{
    internal class CPoligono
    {
        private float mApothem;    // Apotema del polígono
        private float mSide;       // Longitud del lado del polígono
        private int mNumSide;      // Número de lados del polígono
        private float mPerimeter;  // Perímetro del polígono
        private float mArea;       // Área del polígono

        public CPoligono()
        {
            mApothem = 0.0f;
            mSide = 0.0f;
            mNumSide = 0;
            mPerimeter = 0.0f;
            mArea = 0.0f;
        }

        public void ReadData(TextBox txtApothem, TextBox txtSide, TextBox txtNumSide)
        {
            // Validar y leer el número de lados
            if (!int.TryParse(txtNumSide.Text, out mNumSide) || mNumSide < 5)
            {
                MessageBox.Show("Ingreso no válido para el Número de Lados. Debe ser un entero mayor o igual a 3.", "Mensaje de error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mNumSide = 0;
                txtNumSide.Text = string.Empty;
                return; // Salir si el número de lados es inválido
            }

            // Validar y leer el lado
            if (!float.TryParse(txtSide.Text, out mSide) || mSide <= 0)
            {
                MessageBox.Show("Ingreso no válido para la Longitud del Lado. Debe ser un número positivo.", "Mensaje de error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mSide = 0.0f;
                txtSide.Text = string.Empty;
                return; // Salir si el lado es inválido
            }

            // Intentar leer el apotema (puede ser calculado si no se provee)
            if (!float.TryParse(txtApothem.Text, out mApothem) || mApothem <= 0)
            {
                // Si el apotema no es válido o no se proporcionó, calcularlo
                // Fórmula para el apotema de un polígono regular: a = s / (2 * tan(PI / n))
                mApothem = mSide / (2.0f * (float)Math.Tan(Math.PI / mNumSide));
                txtApothem.Text = mApothem.ToString("F2"); // Mostrar el apotema calculado
            }

            // Asegurarse de que los campos reflejen los valores
            txtSide.Text = mSide.ToString();
            txtNumSide.Text = mNumSide.ToString();
        }

        public void CalculatePerimeter()
        {
            mPerimeter = mNumSide * mSide;
        }

        public void CalculateArea()
        {
            // Área de un polígono regular: A = (Perímetro * Apotema) / 2
            mArea = (mPerimeter * mApothem) / 2.0f;
        }

        public void PrintData(TextBox txtPerimeter, TextBox txtArea)
        {
            txtPerimeter.Text = mPerimeter.ToString("F2"); // Formatear a 2 decimales
            txtArea.Text = mArea.ToString("F2");           // Formatear a 2 decimales
        }

        public void InitializeData(TextBox txtApothem, TextBox txtSide, TextBox txtNumSide,
                                    TextBox txtPerimeter, TextBox txtArea, PictureBox picCanvas)
        {
            mApothem = 0.0f;
            mSide = 0.0f;
            mNumSide = 0;
            mPerimeter = 0.0f;
            mArea = 0.0f;

            txtApothem.Text = string.Empty;
            txtSide.Text = string.Empty;
            txtNumSide.Text = string.Empty;
            txtPerimeter.Text = string.Empty;
            txtArea.Text = string.Empty;
            txtSide.Focus(); // Poner el foco en el lado para empezar

            if (picCanvas != null)
                picCanvas.Refresh();
        }

        public void InitializeData(TextBox txtApothem, TextBox txtSide, TextBox txtNumSide,
                                    TextBox txtPerimeter, TextBox txtArea)
        {
            mApothem = 0.0f;
            mSide = 0.0f;
            mNumSide = 0;
            mPerimeter = 0.0f;
            mArea = 0.0f;

            txtApothem.Text = string.Empty;
            txtSide.Text = string.Empty;
            txtNumSide.Text = string.Empty;
            txtPerimeter.Text = string.Empty;
            txtArea.Text = string.Empty;
            txtSide.Focus();
        }

        public void CloseForm(Form ObjForm)
        {
            if (ObjForm != null)
                ObjForm.Close();
        }
    }
}
