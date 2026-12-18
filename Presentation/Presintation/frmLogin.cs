using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Business;

namespace Presintation
{
    public partial class frmlogin : Form
    {
        
        public frmlogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username= tbUsername.Text.Trim();
            string password= mtbPassword.Text.Trim();
            if (clsUsers.IsFound(username,password))
            {
                mtbPassword.Clear();
                frmMain frm = new frmMain();
                this.Hide();
                frm.ShowDialog();
                this.Show();
            }
            else
            {
                mtbPassword.Clear();
                MessageBox.Show("اسم المستخدم أو كلمة المرور خاطئة","خطأ",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
    }
}
