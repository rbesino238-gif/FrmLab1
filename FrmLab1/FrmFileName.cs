using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FrmLab1
{
    public partial class FrmFileName : Form
    {
        public static string SetFileName;

        public FrmFileName()
        {
            InitializeComponent();
        }

        private void Okay_Click(object sender, EventArgs e)
        {
            SetFileName = EnterFileName.Text + ".txt";
            this.Close();

            FrmRegistration frmRegistration = new FrmRegistration();
            frmRegistration.ShowDialog();
           
        }
    }
}
