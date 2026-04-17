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
    public partial class frmPolygon : Form
    {
        // Instanciamos un objeto de nuestra clase CPoligono
        private CPoligono ObjPolygon = new CPoligono();

        public frmPolygon()
        {
            InitializeComponent();
        }

        private void frmPolygon_Load(object sender, EventArgs e)
        {
            // Llamamos al método InitializeData del objeto CPoligono para limpiar los campos
            // Asegúrate de que los nombres de los TextBox en tu formulario coincidan
            ObjPolygon.InitializeData(txtSide, txtNumSide, txtApothem, txtPerimeter, txtArea);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // 1. Leer los datos del lado, número de lados y apotema desde los TextBox
            ObjPolygon.ReadData(txtSide, txtNumSide, txtApothem);

            // 2. Calcular el perímetro y el área
            ObjPolygon.CalculatePerimeter();
            ObjPolygon.CalculateArea();

            // 3. Imprimir los resultados en los TextBox correspondientes
            ObjPolygon.PrintData(txtPerimeter, txtArea);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // Reiniciar los campos y el objeto CPoligono
            // Si tienes un PictureBox para dibujar, puedes pasarlo también:
            // ObjPolygon.InitializeData(txtSide, txtNumSide, txtApothem, txtPerimeter, txtArea, picCanvas);
            ObjPolygon.InitializeData(txtSide, txtNumSide, txtApothem, txtPerimeter, txtArea);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Cerrar el formulario actual
            ObjPolygon.CloseForm(this);
        }

        private void cmbForms_SelectedIndexChanged(object sender, EventArgs e)
        {
            var sel = cmbForms.SelectedItem as string;
            if (string.IsNullOrEmpty(sel)) return;

            if (sel == "Polígono") return;

            Form f = null;
            switch (sel)
            {
                case "Cuadrado":
                    f = new frmSquare();
                    break;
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
            }

            if (f != null)
            {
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

