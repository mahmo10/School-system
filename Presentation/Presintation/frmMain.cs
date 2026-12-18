using Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presintation
{
    public partial class frmMain : Form
    {
        ucMain ucDashboardManager = new ucMain();
        public frmMain()
        {
            InitializeComponent();
            _ShowControl(ucDashboardManager);
         

        }
         private void _ShowValuestaskbar()
         {
           timer1_Tick(this, null);
            lblNameUser.Text = clsTeachers.GetNameByUserId(clsGloabal.CurrentUser.UserId);
            pbPhoto.ImageLocation = clsTeachers.GetImagePathByUserId(clsGloabal.CurrentUser.UserId);
            switch(clsGloabal.CurrentUser.Role)
            {
                case clsUsers.enRole.Supervisor:
                    lblRole.Text = "مشرف";
                    break;
                    case clsUsers.enRole.Teacher:
                    lblRole.Text = "معلم";
                    break;
            }
           

         }
        private void _ShowControl(UserControl control)
        {
            pMain.Controls.Clear();
            control.Dock = DockStyle.Fill;
            pMain.Controls.Add(control);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            var culture = new System.Globalization.CultureInfo("ar-SA");
            lblDate.Text = DateTime.Now.ToString("dddd، yyyy/MM/dd - hh:mm:ss tt", culture);
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            _ShowValuestaskbar();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
