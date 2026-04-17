using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinAppRectangle
{
    public partial class frmDaisyFlower : Form
    {
        CDaisyFlower ObjDaisyFlower = new CDaisyFlower();
        public frmDaisyFlower()
        {
            InitializeComponent();
            // === Permitir que el formulario capture las teclas ===
            this.KeyPreview = true;
            this.KeyDown += frmDaisyFlower_KeyDown;
        }

        private void frmDaisyFlower_Load(object sender, EventArgs e)
        {
            ObjDaisyFlower.InitializeData(txtSideSide, picCanvas);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Lectura de datos.
            // Llamada a la función ReadData.
            ObjDaisyFlower.ReadData(txtSideSide);
            // Cálculo de los segmentos y vértices auxiliares de la flor de la Margarita.
            // Llamada a la función CalculateAuxiliarySegmentsVertex.
            ObjDaisyFlower.CalculateAuxiliarySegmentsVertex(picCanvas);
            // Redibujar el control picCanvas, llamando al evento Paint.
            // Llamada a la función Invalidate.
            picCanvas.Invalidate();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ObjDaisyFlower.InitializeData(txtSideSide, picCanvas);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            ObjDaisyFlower.CloseForm(this);
        }

        private void picCanvas_Paint(object sender, PaintEventArgs e)
        {
            ObjDaisyFlower.FillPolygonPointF(e);
        }

        // === Manejo de teclas para rotar la flor ===
        private void frmDaisyFlower_KeyDown(object sender, KeyEventArgs e)
        {
            const float rotationStep = 5f; // grados por pulsación

            switch (e.KeyCode)
            {
                case Keys.Right:
                    ObjDaisyFlower.Rotate(rotationStep); // rotar a la derecha
                    break;
                case Keys.Left:
                    ObjDaisyFlower.Rotate(-rotationStep); // rotar a la izquierda
                    break;
                case Keys.Up:
                    ObjDaisyFlower.Rotate(rotationStep); // rotar hacia arriba (mismo sentido)
                    break;
                case Keys.Down:
                    ObjDaisyFlower.Rotate(-rotationStep); // rotar hacia abajo (sentido contrario)
                    break;
            }

            picCanvas.Invalidate(); // Redibujar la flor con la nueva rotación
        }

        // Procesar teclas de dirección también a nivel de comandos para mayor fiabilidad
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            const float rotationStep = 5f; // grados por pulsación
            Keys key = keyData & Keys.KeyCode;
            bool handled = false;

            switch (key)
            {
                case Keys.Right:
                    ObjDaisyFlower.Rotate(rotationStep);
                    handled = true;
                    break;
                case Keys.Left:
                    ObjDaisyFlower.Rotate(-rotationStep);
                    handled = true;
                    break;
                case Keys.Up:
                    ObjDaisyFlower.Rotate(rotationStep);
                    handled = true;
                    break;
                case Keys.Down:
                    ObjDaisyFlower.Rotate(-rotationStep);
                    handled = true;
                    break;
            }

            if (handled)
            {
                picCanvas.Invalidate();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}