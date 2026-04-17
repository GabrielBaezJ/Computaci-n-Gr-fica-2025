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
    public partial class frmDiamond : Form
    {
        // Cambiamos la instancia de CTriangulo a CRombo
        private CRombo ObjRombo = new CRombo(); // ObjRombo

        public frmDiamond() // Constructor para frmDiamond
        {
            InitializeComponent();
        }

        private void frmDiamond_Load(object sender, EventArgs e) // Cambiamos el nombre del evento
        {
            // Inicialización de los datos y controles.
            // Ahora pasamos txtDiagonalMayor, txtMinorDiagonal, txtSide, txtPerimeter, txtArea
            // (Asumo que tienes un PictureBox llamado picCanvas si lo usas)
            // Si no usas PictureBox, usa la sobrecarga sin él.
            ObjRombo.InitializeData(txtDiagonalMayor, txtMinorDiagonal, txtSide, txtPerimeter, txtArea);

            // Si tienes un PictureBox y quieres usarlo, sería:
            // ObjRombo.InitializeData(txtDiagonalMayor, txtMinorDiagonal, txtSide, txtPerimeter, txtArea, picCanvas);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Lectura de datos. Ahora toma txtDiagonalMayor, txtMinorDiagonal y txtSide
            ObjRombo.ReadData(txtDiagonalMayor, txtMinorDiagonal, txtSide);
            // Cálculo del perímetro del rombo.
            ObjRombo.PerimeterRombo(); // Usamos el método de CRombo
            // Cálculo del área del rombo.
            ObjRombo.AreaRombo(); // Usamos el método de CRombo
            // Impresión de datos.
            ObjRombo.PrintData(txtPerimeter, txtArea);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // Inicialización de los datos y controles.
            ObjRombo.InitializeData(txtDiagonalMayor, txtMinorDiagonal, txtSide, txtPerimeter, txtArea);

            // Si tienes un PictureBox y quieres usarlo, sería:
            // ObjRombo.InitializeData(txtDiagonalMayor, txtMinorDiagonal, txtSide, txtPerimeter, txtArea, picCanvas);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Cierre de un formulario.
            ObjRombo.CloseForm(this);
        }
    }
}
