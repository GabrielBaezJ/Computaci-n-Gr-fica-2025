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
    public partial class frmFlower : Form
    {
        // Declara una variable para tener una instancia de nuestra clase de dibujo.
        private CFlower mFlower;

        public frmFlower()
        {
            InitializeComponent();
            // Crea el objeto de la clase CFlower cuando el formulario se inicia.
            mFlower = new CFlower();
        }

        private void frmFlower_Load(object sender, EventArgs e)
        {
            // Este evento se puede dejar vacío por ahora.
        }

        // --- MANEJADORES DE EVENTOS PARA LOS BOTONES ---
        // Para que funcionen, debes ir al diseñador de tu formulario, seleccionar
        // cada botón, ir a la ventana de Propiedades, hacer clic en el ícono del rayo (Eventos)
        // y hacer doble clic en el evento "Click" para enlazarlo con estos métodos.

        private void btnGraficar_Click(object sender, EventArgs e)
        {
            // Intenta convertir el texto del TextBox a un número (float).
            if (float.TryParse(txtRadio.Text, out float radio) && radio > 0)
            {
                // Si la conversión es exitosa y el radio es positivo:
                // 1. Obtiene el objeto Graphics (el "lienzo") del PictureBox.
                Graphics g = picCanvas.CreateGraphics();

                // 2. Limpia cualquier dibujo anterior.
                g.Clear(Color.White);

                // 3. Llama al método Graficar de nuestra clase mFlower.
                mFlower.Graficar(g, radio, picCanvas.Width, picCanvas.Height);

                // 4. Libera los recursos del objeto Graphics.
                g.Dispose();
            }
            else
            {
                // Si el valor ingresado no es un número válido o es cero/negativo, muestra un mensaje de error.
                MessageBox.Show("Por favor, ingrese un valor de radio numérico y positivo.", "Error de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnResetear_Click(object sender, EventArgs e)
        {
            // Limpia el contenido del TextBox.
            txtRadio.Clear();

            // Limpia el dibujo en el PictureBox.
            // Invalidate() es una forma más eficiente de pedirle al control que se redibuje (en este caso, se borrará).
            picCanvas.Invalidate();

            // Pone el cursor de nuevo en el TextBox para que el usuario pueda escribir otro valor.
            txtRadio.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            // Cierra la aplicación.
            this.Close();
        }
    }
}
