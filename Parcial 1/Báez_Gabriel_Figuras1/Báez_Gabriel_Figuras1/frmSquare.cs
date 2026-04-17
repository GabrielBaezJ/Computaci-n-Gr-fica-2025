using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Báez_Gabriel_Figuras1
{
    public partial class frmSquare : Form
    {
        private CCuadrado ObjSquare = new CCuadrado();
        public frmSquare()
        {
            InitializeComponent();
            // Designer already wires SelectedIndexChanged; do not subscribe here to avoid duplicate calls
        }

        private void frmSquare_Load(object sender, EventArgs e)
        {
            // Inicialización de los datos y controles.
            ObjSquare.InitializeData(txtSide, txtPerimeter, txtArea);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            ObjSquare.ReadData(txtSide);
            ObjSquare.PerimeterSquare();
            ObjSquare.AreaSquare();
            ObjSquare.PrintData(txtPerimeter, txtArea);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ObjSquare.InitializeData(txtSide, txtPerimeter, txtArea);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            ObjSquare.CloseForm(this);
        }

        private void cmbForms_SelectedIndexChanged(object sender, EventArgs e)
        {
            var sel = cmbForms.SelectedItem as string;
            if (string.IsNullOrEmpty(sel)) return;

            // If user selects current form, do nothing
            if (sel == "Cuadrado") return;

            Form f = null;
            switch (sel)
            {
                case "Rectángulo":
                    f = new WinAppRectangle.frmRectangle();
                    break;
                case "Triángulo":
                    f = new frmTriangle();
                    break;
                case "Rombo":
                    f = new frmDiamond();
                    break;
                case "Romboide":
                    f = new frmRombhoid();
                    break;
                case "Trapecio":
                    f = new frmTrapeze();
                    break;
                case "Círculo":
                    f = new frmCircle();
                    break;
                case "Polígono":
                    f = new frmPolygon();
                    break;
            }

            if (f != null)
            {
                // Open as modal dialog owned by this form to avoid creating multiple instances and to keep app alive
                this.Hide();
                try
                {
                    f.ShowDialog(this);
                }
                finally
                {
                    this.Show();
                }
            }
        }
    }
}
