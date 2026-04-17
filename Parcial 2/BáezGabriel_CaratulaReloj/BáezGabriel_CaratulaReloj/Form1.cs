using System;
using System.Drawing;
using System.Windows.Forms;

namespace BáezGabriel_CaratulaReloj
{
    public partial class Form1 : Form
    {
        private readonly CWatch watch = new CWatch();
        private readonly Timer timer = new Timer();

        public Form1()
        {
            InitializeComponent();

            // Set a fixed size window for consistent drawing
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.ClientSize = new Size(600, 600);
            this.Text = "Carátula de Reloj - Báez Gabriel";

            this.DoubleBuffered = true;

            timer.Interval = 1000; // update every second
            timer.Tick += Timer_Tick;
            timer.Start();

            this.Paint += Form1_Paint;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Rectangle client = this.ClientRectangle;
            watch.Draw(e.Graphics, client);
        }
    }
}
