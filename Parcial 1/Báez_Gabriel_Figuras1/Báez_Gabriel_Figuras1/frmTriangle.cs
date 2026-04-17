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
    public partial class frmTriangle : Form
    {
        // Cambiamos la instancia de CCuadrado a CTriangulo
        private CTriangulo ObjTriangulo = new CTriangulo();

        public frmTriangle()
        {
            InitializeComponent();
        }

        private void frmTriangle_Load(object sender, EventArgs e)
        {
            // Inicialización de los datos y controles.
            ObjTriangulo.InitializeData(txtBase, txtHeight, txtPerimeter, txtArea);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Lectura de datos. Ahora toma txtBase y txtHeight
            ObjTriangulo.ReadData(txtBase, txtHeight);
            // Cálculo del perímetro del triángulo.
            ObjTriangulo.PerimeterTriangle();
            // Cálculo del área del triángulo.
            ObjTriangulo.AreaTriangle();
            // Impresión de datos.
            ObjTriangulo.PrintData(txtPerimeter, txtArea);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // Inicialización de los datos y controles.
            ObjTriangulo.InitializeData(txtBase, txtHeight, txtPerimeter, txtArea);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Cierre de un formulario.
            ObjTriangulo.CloseForm(this);
        }
    }
}
