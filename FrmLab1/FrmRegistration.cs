using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace FrmLab1
{
    public partial class FrmRegistration : Form
    {
        public FrmRegistration()
        {
            InitializeComponent();
        }

        private void FrmRegistration_Load(object sender, EventArgs e)
        {

        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            FrmFileName frmFileName = new FrmFileName();
            frmFileName.ShowDialog();

            string studentNo = StudentNumber.Text;
            string fullName = LastName.Text + FirstName.Text;
            string program = Program.Text;
            string gender = Gender.Text;
            string age = Age.Text;
            string birthday = Date.Text;
            string contact = ContactNumber.Text;

            string[] registrationData = new string[] 
            {
                "Student No. : " + studentNo,
                "Full Name. : " + fullName,
                "Program : " + program,
                "Gender : " + gender,
                "Birthday : " + birthday,
                "Contact No. : " + contact

            };

            string docpath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            using (StreamWriter outputFile = new StreamWriter(Path.Combine(docpath, FrmFileName.SetFileName))) 
            {
                foreach (string line in registrationData) 
                {
                    outputFile.WriteLine(line);
                }
            }

            MessageBox.Show("Registration saved Successfully in Document folder");

        }
    }
}
