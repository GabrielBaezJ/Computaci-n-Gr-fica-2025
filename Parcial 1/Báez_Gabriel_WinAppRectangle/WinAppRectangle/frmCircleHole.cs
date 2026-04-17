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
    public partial class frmCircleHole : Form
    {
        private CCircleHole ObjFigura = new CCircleHole();

        public frmCircleHole()
        {
            InitializeComponent();
        }

        private void frmCircleHole_Load(object sender, EventArgs e)
        {
            // Inicializa los datos y limpia los controles
            ObjFigura.InitializeData(txtRadio, picCanvas);
        }

        private void btnGraph_Click(object sender, EventArgs e)
        {
            ObjFigura.ReadData(txtRadio);
            ObjFigura.PlotShape(picCanvas);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ObjFigura.InitializeData(txtRadio, picCanvas);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Cierra la aplicación
            Application.Exit();
        }
        private void txtRadio_TextChanged(object sender, EventArgs e)
        {
            // Puedes dejarlo vacío o eliminar el evento más adelante desde el diseñador
        }
    }
}