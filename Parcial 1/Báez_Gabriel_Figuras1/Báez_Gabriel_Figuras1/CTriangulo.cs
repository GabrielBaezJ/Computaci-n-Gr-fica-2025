using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Báez_Gabriel_Figuras1
{
    public class CTriangulo
    {
        // Datos miembro
        private float mBase;    // Base del triángulo
        private float mHeight;  // Altura del triángulo
        private float mPerimeter;
        private float mArea;

        // Constructor
        public CTriangulo()
        {
            mBase = 0.0f;
            mHeight = 0.0f;
            mPerimeter = 0.0f;
            mArea = 0.0f;
        }

        // Lee la base y la altura desde los TextBoxes
        public void ReadData(TextBox txtBase, TextBox txtHeight)
        {
            // Intentar parsear la base
            if (!float.TryParse(txtBase.Text, out mBase))
            {
                MessageBox.Show("Ingreso no válido para la base.", "Mensaje de error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mBase = 0.0f; // Resetear la base en caso de error
            }

            // Intentar parsear la altura
            if (!float.TryParse(txtHeight.Text, out mHeight))
            {
                MessageBox.Show("Ingreso no válido para la altura.", "Mensaje de error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mHeight = 0.0f; // Resetear la altura en caso de error
            }
        }

        // Calcula el perímetro del triángulo
        // IMPORTANTE: Para un triángulo, solo con la base y la altura,
        // el perímetro no se puede calcular de forma genérica.
        // Se necesitarían las longitudes de los otros dos lados,
        // o asumir un tipo específico de triángulo (ej. rectángulo, isósceles, equilátero).
        // Si asumes un triángulo rectángulo donde mBase y mHeight son los catetos:
        public void PerimeterTriangle()
        {
            // Calcula la hipotenusa usando el teorema de Pitágoras
            // Si el triángulo es rectángulo y mBase y mHeight son los catetos.
            float hypotenuse = (float)Math.Sqrt(mBase * mBase + mHeight * mHeight);
            mPerimeter = mBase + mHeight + hypotenuse;
        }

        // Calcula el área del triángulo
        public void AreaTriangle()
        {
            mArea = (mBase * mHeight) / 2.0f; // Fórmula del área del triángulo
        }

        // Imprime resultados en textboxes
        public void PrintData(TextBox txtPerimeter, TextBox txtArea)
        {
            txtPerimeter.Text = mPerimeter.ToString();
            txtArea.Text = mArea.ToString();
        }

        // Inicializa controles con PictureBox
        public void InitializeData(TextBox txtBase, TextBox txtHeight, TextBox txtPerimeter, TextBox txtArea, PictureBox picCanvas)
        {
            mBase = 0.0f;
            mHeight = 0.0f;
            mPerimeter = 0.0f;
            mArea = 0.0f;

            txtBase.Text = string.Empty;    // Limpiamos el TextBox de la base
            txtHeight.Text = string.Empty;  // Limpiamos el TextBox de la altura
            txtPerimeter.Text = string.Empty;
            txtArea.Text = string.Empty;
            txtBase.Focus(); // Enfocamos en el TextBox de la base

            if (picCanvas != null)
                picCanvas.Refresh();
        }

        // Sobrecarga sin PictureBox
        public void InitializeData(TextBox txtBase, TextBox txtHeight, TextBox txtPerimeter, TextBox txtArea)
        {
            mBase = 0.0f;
            mHeight = 0.0f;
            mPerimeter = 0.0f;
            mArea = 0.0f;

            txtBase.Text = string.Empty;
            txtHeight.Text = string.Empty;
            txtPerimeter.Text = string.Empty;
            txtArea.Text = string.Empty;
            txtBase.Focus();
        }

        // Cierra formulario
        public void CloseForm(Form ObjForm)
        {
            if (ObjForm != null)
                ObjForm.Close();
        }
    }
}
