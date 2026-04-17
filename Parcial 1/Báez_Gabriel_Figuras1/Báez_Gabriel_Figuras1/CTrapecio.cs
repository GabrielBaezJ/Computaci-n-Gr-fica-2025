using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Báez_Gabriel_Figuras1
{
    internal class CTrapecio
    {
        private float mHeight;
        private float mBaseMayor;
        private float mMinorBase;
        private float mSide;
        private float mPerimeter;
        private float mArea;

        public CTrapecio()
        {
            mHeight = 0.0f;
            mBaseMayor = 0.0f;
            mMinorBase = 0.0f;
            mSide = 0.0f;
            mPerimeter = 0.0f;
            mArea = 0.0f;
        }

        public void ReadData(TextBox txtHeight, TextBox txtBaseMayor, TextBox txtMinorBase, TextBox txtSide)
        {
            if (!float.TryParse(txtHeight.Text, out mHeight))
            {
                MessageBox.Show("Ingreso no válido para la Altura.", "Mensaje de error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mHeight = 0.0f;
            }

            if (!float.TryParse(txtBaseMayor.Text, out mBaseMayor))
            {
                MessageBox.Show("Ingreso no válido para la Base Mayor.", "Mensaje de error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mBaseMayor = 0.0f;
            }

            if (!float.TryParse(txtMinorBase.Text, out mMinorBase))
            {
                MessageBox.Show("Ingreso no válido para la Base Menor.", "Mensaje de error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mMinorBase = 0.0f;
            }

            if (!float.TryParse(txtSide.Text, out mSide))
            {
                MessageBox.Show("Ingreso no válido para el Lado.", "Mensaje de error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mSide = 0.0f;
            }
        }

        public void PerimeterTrapecio()
        {
            mPerimeter = mBaseMayor + mMinorBase + (2 * mSide);
        }

        public void AreaTrapecio()
        {
            mArea = ((mBaseMayor + mMinorBase) / 2.0f) * mHeight;
        }

        public void PrintData(TextBox txtPerimeter, TextBox txtArea)
        {
            txtPerimeter.Text = mPerimeter.ToString();
            txtArea.Text = mArea.ToString();
        }

        public void InitializeData(TextBox txtHeight, TextBox txtBaseMayor, TextBox txtMinorBase, TextBox txtSide,
                                    TextBox txtPerimeter, TextBox txtArea, PictureBox picCanvas)
        {
            mHeight = 0.0f;
            mBaseMayor = 0.0f;
            mMinorBase = 0.0f;
            mSide = 0.0f;
            mPerimeter = 0.0f;
            mArea = 0.0f;

            txtHeight.Text = string.Empty;
            txtBaseMayor.Text = string.Empty;
            txtMinorBase.Text = string.Empty;
            txtSide.Text = string.Empty;
            txtPerimeter.Text = string.Empty;
            txtArea.Text = string.Empty;
            txtHeight.Focus();

            if (picCanvas != null)
                picCanvas.Refresh();
        }

        public void InitializeData(TextBox txtHeight, TextBox txtBaseMayor, TextBox txtMinorBase, TextBox txtSide,
                                    TextBox txtPerimeter, TextBox txtArea)
        {
            mHeight = 0.0f;
            mBaseMayor = 0.0f;
            mMinorBase = 0.0f;
            mSide = 0.0f;
            mPerimeter = 0.0f;
            mArea = 0.0f;

            txtHeight.Text = string.Empty;
            txtBaseMayor.Text = string.Empty;
            txtMinorBase.Text = string.Empty;
            txtSide.Text = string.Empty;
            txtPerimeter.Text = string.Empty;
            txtArea.Text = string.Empty;
            txtHeight.Focus();
        }

        public void CloseForm(Form ObjForm)
        {
            if (ObjForm != null)
                ObjForm.Close();
        }
    }
}
