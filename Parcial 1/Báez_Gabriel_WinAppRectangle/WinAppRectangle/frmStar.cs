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
    public partial class frmStar : Form
    {
        // Declara una variable para tener una instancia de nuestra clase de dibujo.
        private CStar ObjStar;

        public frmStar()
        {
            InitializeComponent();
            // Crea el objeto de la clase CStar cuando el formulario se inicia.
            ObjStar = new CStar();
            // Inicializa los controles
            InitializeControls();
        }

        private void InitializeControls()
        {
            // Limpia y prepara los controles
            txtRadio.Clear();
            txtRadio.Focus();
            pctGraphic.Invalidate();
        }

        private void frmStar_Load(object sender, EventArgs e)
        {
            // Inicialización inicial de controles
            InitializeControls();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Intenta convertir el texto del TextBox a un número (float).
            if (float.TryParse(txtRadio.Text, out float radio) && radio > 0)
            {
                // Si la conversión es exitosa y el radio es positivo:
                // 1. Guarda el valor
                ObjStar.ReadData(txtRadio);
                
                // 2. Actualiza la visualización del valor
                ObjStar.PrintData(txtRadio);
                
                // 3. Dibuja la estrella
                ObjStar.PlotShape(pctGraphic);
            }
            else
            {
                // Si el valor ingresado no es un número válido o es cero/negativo, muestra un mensaje de error.
                MessageBox.Show("Por favor, ingrese un valor de radio numérico y positivo.", 
                              "Error de Entrada", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // Inicialización de los datos y controles. 
            ObjStar.InitializeData(txtRadio, pctGraphic);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Cierre del formulario. 
            ObjStar.CloseForm(this);
        }
    }
}
