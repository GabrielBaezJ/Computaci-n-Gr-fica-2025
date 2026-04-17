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
    public partial class frmRombhoid : Form
    {
        private CRomboide ObjRomboide = new CRomboide();

        public frmRombhoid()
        {
            InitializeComponent();
        }

        private void frmRombhoid_Load(object sender, EventArgs e)
        {
            ObjRomboide.InitializeData(txtHeight, txtBaseMayor, txtSide, txtPerimeter, txtArea);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            ObjRomboide.ReadData(txtHeight, txtBaseMayor, txtSide);
            ObjRomboide.PerimeterRomboide();
            ObjRomboide.AreaRomboide();
            ObjRomboide.PrintData(txtPerimeter, txtArea);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ObjRomboide.InitializeData(txtHeight, txtBaseMayor, txtSide, txtPerimeter, txtArea);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            ObjRomboide.CloseForm(this);
        }
    }
}
