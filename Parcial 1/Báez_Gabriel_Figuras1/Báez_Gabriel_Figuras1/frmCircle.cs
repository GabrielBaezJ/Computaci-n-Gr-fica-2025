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
    public partial class frmCircle : Form
    {
        // Instanciamos un objeto de nuestra clase CCirculo
        private CCirculo ObjCircle = new CCirculo();

        public frmCircle()
        {
            InitializeComponent();
        }

        private void frmCircle_Load(object sender, EventArgs e)
        {
            // Llamamos al método InitializeData del objeto CCirculo para limpiar los campos
            // Asegúrate de que los nombres de los TextBox en tu formulario coincidan
            ObjCircle.InitializeData(txtRadio, txtDiameter, txtPerimeter, txtArea);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // 1. Leer los datos del radio y diámetro desde los TextBox
            ObjCircle.ReadData(txtRadio, txtDiameter);

            // 2. Calcular la circunferencia y el área
            ObjCircle.CalculateCircumference();
            ObjCircle.CalculateArea();

            // 3. Imprimir los resultados en los TextBox correspondientes
            ObjCircle.PrintData(txtPerimeter, txtArea);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // Reiniciar los campos y el objeto CCirculo
            // Si tienes un PictureBox para dibujar, puedes pasarlo también
            // ObjCircle.InitializeData(txtRadio, txtDiameter, txtPerimeter, txtArea, picCanvas);
            ObjCircle.InitializeData(txtRadio, txtDiameter, txtPerimeter, txtArea);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Cerrar el formulario actual
            ObjCircle.CloseForm(this);
        }
    }
}
