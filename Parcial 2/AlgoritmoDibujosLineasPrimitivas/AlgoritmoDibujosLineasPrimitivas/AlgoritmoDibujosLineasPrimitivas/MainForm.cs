using System;
using System.Drawing;
using System.Windows.Forms;

namespace AlgoritmoDibujosLineasPrimitivas
{
    /// <summary>
    /// Formulario principal para visualizar los algoritmos de rasterización de líneas
    /// Incluye interfaz moderna con inputs para coordenadas, selector de algoritmo,
    /// validaciones y un área de visualización con Bitmap
    /// </summary>
    public partial class MainForm : Form
    {
        private Bitmap drawingBitmap;
        private const int BITMAP_WIDTH = 800;
        private const int BITMAP_HEIGHT = 600;

        public MainForm()
        {
            InitializeComponent();
            InitializeBitmap();
            SetupUI();
        }

        /// <summary>
        /// Inicializa el Bitmap para dibujo
        /// </summary>
        private void InitializeBitmap()
        {
            drawingBitmap = new Bitmap(BITMAP_WIDTH, BITMAP_HEIGHT);
            ClearBitmap();
            pictureBoxCanvas.Image = drawingBitmap;
        }

        /// <summary>
        /// Limpia el Bitmap con color blanco
        /// </summary>
        private void ClearBitmap()
        {
            if (drawingBitmap != null)
            {
                using (Graphics g = Graphics.FromImage(drawingBitmap))
                {
                    g.Clear(Color.White);
                    DrawGrid(g);
                }
                pictureBoxCanvas.Refresh();
            }
        }

        private void DrawGrid(Graphics g)
        {
            Pen gridPen = new Pen(Color.FromArgb(230, 230, 230));
            int gridSize = 10;

            for (int x = 0; x < BITMAP_WIDTH; x += gridSize)
            {
                g.DrawLine(gridPen, x, 0, x, BITMAP_HEIGHT);
            }

            for (int y = 0; y < BITMAP_HEIGHT; y += gridSize)
            {
                g.DrawLine(gridPen, 0, y, BITMAP_WIDTH, y);
            }

            gridPen.Dispose();
        }

        private void SetupUI()
        {
            // Establecer valores por defecto
            txtX1.Text = "50";
            txtY1.Text = "50";
            txtX2.Text = "750";
            txtY2.Text = "550";

            // Limpiar y llenar el ComboBox
            cmbAlgoritmo.Items.Clear();
            cmbAlgoritmo.Items.Add("DDA");
            cmbAlgoritmo.Items.Add("Bresenham");
            cmbAlgoritmo.Items.Add("Punto Medio");
            cmbAlgoritmo.SelectedIndex = 0;
        }

        /// <summary>
        /// Maneja el evento del botón Graficar
        /// </summary>
        private void btnGraficar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar inputs
                if (!ValidateInputs(out int x1, out int y1, out int x2, out int y2))
                {
                    return;
                }

                // Limpiar canvas antes de dibujar nueva línea
                ClearBitmap();

                // Obtener algoritmo seleccionado
                string algoritmo = cmbAlgoritmo.SelectedItem.ToString();

                // Dibujar la línea según el algoritmo seleccionado
                switch (algoritmo)
                {
                    case "DDA":
                        CDDAAlgorithm.DrawLineDDA(x1, y1, x2, y2, drawingBitmap);
                        break;
                    case "Bresenham":
                        CBresenhamAlgorthim.DrawLineBresenham(x1, y1, x2, y2, drawingBitmap);
                        break;
                    case "Punto Medio":
                        CMidpointAlgorithm.DrawLineMidpoint(x1, y1, x2, y2, drawingBitmap);
                        break;
                }

                // Actualizar el PictureBox
                pictureBoxCanvas.Refresh();

                // Mostrar mensaje de éxito
                lblEstado.Text = $"? Línea dibujada exitosamente con {algoritmo}";
                lblEstado.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al dibujar la línea: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblEstado.Text = "? Error al dibujar la línea";
                lblEstado.ForeColor = Color.Red;
            }
        }

        /// <summary>
        /// Maneja el evento del botón Limpiar
        /// </summary>
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            try
            {
                // Recrear el Bitmap
                if (drawingBitmap != null)
                {
                    drawingBitmap.Dispose();
                }
                InitializeBitmap();

                lblEstado.Text = "Canvas limpiado";
                lblEstado.ForeColor = Color.Gray;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al limpiar el canvas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Valida todos los inputs del formulario
        /// Retorna true si todos son válidos, false en caso contrario
        /// </summary>
        private bool ValidateInputs(out int x1, out int y1, out int x2, out int y2)
        {
            x1 = y1 = x2 = y2 = 0;

            // Validar que ningún campo esté vacío
            if (string.IsNullOrWhiteSpace(txtX1.Text) ||
                string.IsNullOrWhiteSpace(txtY1.Text) ||
                string.IsNullOrWhiteSpace(txtX2.Text) ||
                string.IsNullOrWhiteSpace(txtY2.Text))
            {
                MessageBox.Show("Todos los campos de coordenadas deben estar completos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblEstado.Text = "? Campos incompletos";
                lblEstado.ForeColor = Color.Red;
                return false;
            }

            // Validar que sean números enteros válidos
            if (!int.TryParse(txtX1.Text, out x1) ||
                !int.TryParse(txtY1.Text, out y1) ||
                !int.TryParse(txtX2.Text, out x2) ||
                !int.TryParse(txtY2.Text, out y2))
            {
                MessageBox.Show("Todos los valores deben ser números enteros válidos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblEstado.Text = "? Valores inválidos";
                lblEstado.ForeColor = Color.Red;
                return false;
            }

            // Validar que no sean números negativos
            if (x1 < 0 || y1 < 0 || x2 < 0 || y2 < 0)
            {
                MessageBox.Show("No se permiten números negativos. Todos los valores deben ser mayores o iguales a 0.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblEstado.Text = "? Números negativos no permitidos";
                lblEstado.ForeColor = Color.Red;
                return false;
            }

            // Validar que estén dentro del rango del canvas
            if (x1 >= BITMAP_WIDTH || y1 >= BITMAP_HEIGHT || x2 >= BITMAP_WIDTH || y2 >= BITMAP_HEIGHT)
            {
                MessageBox.Show($"Las coordenadas deben estar dentro del canvas ({BITMAP_WIDTH}x{BITMAP_HEIGHT}).", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblEstado.Text = "? Coordenadas fuera del rango";
                lblEstado.ForeColor = Color.Red;
                return false;
            }

            // Validar que se haya seleccionado un algoritmo
            if (cmbAlgoritmo.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar un algoritmo.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblEstado.Text = "? Algoritmo no seleccionado";
                lblEstado.ForeColor = Color.Red;
                return false;
            }

            return true;
        }

        /// <summary>
        /// Limpia los recursos al cerrar el formulario
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                drawingBitmap?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
