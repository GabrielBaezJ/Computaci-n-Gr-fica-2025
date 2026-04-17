using System;
using System.Drawing; // Necesario si vas a dibujar en el PictureBox
using System.Windows.Forms;

namespace Báez_Gabriel_Figuras1
{
    public class CCuadrado
    {
        // Datos miembro
        private float mSide; // Lado del cuadrado
        private float mPerimeter;
        private float mArea;

        // Constructor
        public CCuadrado()
        {
            mSide = 0.0f;
            mPerimeter = 0.0f;
            mArea = 0.0f;
        }

        // Lee el lado desde un TextBox
        public void ReadData(TextBox txtLado)
        {
            if (!float.TryParse(txtLado.Text, out mSide))
            {
                MessageBox.Show("Ingreso no válido para el lado.", "Mensaje de error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mSide = 0.0f;
            }
        }

        // Calcula perímetro y área
        public void PerimeterSquare()
        {
            mPerimeter = 4 * mSide;
        }

        public void AreaSquare()
        {
            mArea = mSide * mSide;
        }

        // Imprime resultados en textboxes
        public void PrintData(TextBox txtPerimeter, TextBox txtArea)
        {
            txtPerimeter.Text = mPerimeter.ToString();
            txtArea.Text = mArea.ToString();
        }

        // Inicializa controles con PictureBox
        public void InitializeData(TextBox txtLado, TextBox txtPerimeter, TextBox txtArea, PictureBox picCanvas)
        {
            mSide = 0.0f;
            mPerimeter = 0.0f;
            mArea = 0.0f;

            txtLado.Text = string.Empty;
            txtPerimeter.Text = string.Empty;
            txtArea.Text = string.Empty;
            txtLado.Focus();

            if (picCanvas != null)
                picCanvas.Refresh();
        }

        // Sobrecarga sin PictureBox
        public void InitializeData(TextBox txtLado, TextBox txtPerimeter, TextBox txtArea)
        {
            mSide = 0.0f;
            mPerimeter = 0.0f;
            mArea = 0.0f;

            txtLado.Text = string.Empty;
            txtPerimeter.Text = string.Empty;
            txtArea.Text = string.Empty;
            txtLado.Focus();
        }

        // Cierra formulario
        public void CloseForm(Form ObjForm)
        {
            if (ObjForm != null)
                ObjForm.Close();
        }
    }
}
