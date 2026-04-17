using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Báez_Gabriel_Figuras1
{
    internal class CCirculo
    {
        private float mRadio;
        private float mDiameter;
        private float mCircumference; // Perímetro del círculo
        private float mArea;

        public CCirculo()
        {
            mRadio = 0.0f;
            mDiameter = 0.0f;
            mCircumference = 0.0f;
            mArea = 0.0f;
        }

        public void ReadData(TextBox txtRadio, TextBox txtDiameter)
        {
            // Intentar leer el radio primero
            if (!float.TryParse(txtRadio.Text, out mRadio))
            {
                // Si el radio no es válido, intentar leer el diámetro
                if (!float.TryParse(txtDiameter.Text, out mDiameter))
                {
                    MessageBox.Show("Ingreso no válido para el Radio o el Diámetro.", "Mensaje de error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    mRadio = 0.0f;
                    mDiameter = 0.0f;
                }
                else
                {
                    // Si el diámetro es válido, calcular el radio
                    mRadio = mDiameter / 2.0f;
                }
            }
            else
            {
                // Si el radio es válido, calcular el diámetro
                mDiameter = mRadio * 2.0f;
            }

            // Asegurarse de que ambos campos reflejen los valores calculados
            txtRadio.Text = mRadio.ToString();
            txtDiameter.Text = mDiameter.ToString();
        }

        public void CalculateCircumference()
        {
            mCircumference = 2.0f * (float)Math.PI * mRadio;
        }

        public void CalculateArea()
        {
            mArea = (float)Math.PI * mRadio * mRadio;
        }

        public void PrintData(TextBox txtCircumference, TextBox txtArea)
        {
            txtCircumference.Text = mCircumference.ToString();
            txtArea.Text = mArea.ToString();
        }

        public void InitializeData(TextBox txtRadio, TextBox txtDiameter,
                                    TextBox txtCircumference, TextBox txtArea, PictureBox picCanvas)
        {
            mRadio = 0.0f;
            mDiameter = 0.0f;
            mCircumference = 0.0f;
            mArea = 0.0f;

            txtRadio.Text = string.Empty;
            txtDiameter.Text = string.Empty;
            txtCircumference.Text = string.Empty;
            txtArea.Text = string.Empty;
            txtRadio.Focus();

            if (picCanvas != null)
                picCanvas.Refresh();
        }

        public void InitializeData(TextBox txtRadio, TextBox txtDiameter,
                                    TextBox txtCircumference, TextBox txtArea)
        {
            mRadio = 0.0f;
            mDiameter = 0.0f;
            mCircumference = 0.0f;
            mArea = 0.0f;

            txtRadio.Text = string.Empty;
            txtDiameter.Text = string.Empty;
            txtCircumference.Text = string.Empty;
            txtArea.Text = string.Empty;
            txtRadio.Focus();
        }

        public void CloseForm(Form ObjForm)
        {
            if (ObjForm != null)
                ObjForm.Close();
        }
    }
}
