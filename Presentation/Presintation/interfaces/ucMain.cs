using Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presintation
{
    public partial class ucMain : UserControl
    {
       enum enRole { Students,Teacher}
        enRole role = enRole.Students;
        public ucMain()
        {
            InitializeComponent();
        }

        private void _ShowNextControl(UserControl control)
        {
            Panel pa = this.Parent as Panel;
            if (pa != null)
            {
                control.Dock = DockStyle.Fill;
                pa.Controls.Clear();
                pa.Controls.Add(control);
            }
            pa.Controls.Add(this);
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
           
            ucTableSt table = new ucTableSt(ucTableSt.enMode.Attendance);
            _ShowNextControl(table);
        }

        private void cbsorting_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbsorting.SelectedIndex == 0)
            {
                role = enRole.Students;
               
            }
            else 
            {
                role = enRole.Teacher;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (cbsorting.SelectedIndex == -1)
            {
                MessageBox.Show("الرجاء اختيار من القائمة", "اختيار", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            switch (role)
            {
                case enRole.Students:
                    ucTableSt ucTable = new ucTableSt(ucTableSt.enMode.Update);
                    _ShowNextControl(ucTable);
                    break;
                case enRole.Teacher:
                    ucTableTr ucTable1 = new ucTableTr(ucTableTr.enMode.Update); ;
                    _ShowNextControl(ucTable1);
                    break;

            }

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cbsorting.SelectedIndex == -1)
            {
                MessageBox.Show("الرجاء اختيار من القائمة", "اختيار", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            switch (role)
            {
                case enRole.Students:
                    ucAdd_UpdateSt add_UpdateSt = new ucAdd_UpdateSt();
                    _ShowNextControl(add_UpdateSt);
                    break;
                case enRole.Teacher:
                    ucAdd_update add_Update = new ucAdd_update();
                    _ShowNextControl(add_Update);
                    break;

            }
           
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (cbsorting.SelectedIndex == -1)
            {
                MessageBox.Show("الرجاء اختيار من القائمة", "اختيار", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            switch (role)
            {
                case enRole.Students:
                   ucTableSt ucTable = new ucTableSt(ucTableSt.enMode.Delete);
                    _ShowNextControl(ucTable);
                    break;
                case enRole.Teacher:
                  ucTableTr ucTable1 = new ucTableTr(ucTableTr.enMode.Delete);
                  _ShowNextControl(ucTable1);
                    break;

            }
        }

        private void ucMain_Load(object sender, EventArgs e)
        {
            if(clsGloabal.CurrentUser.Role == clsUsers.enRole.Teacher )
            { 
                btnAdd.Visible = false;
                btnDelete.Visible=false;
                btnUpdate.Visible=false;
                label6.Visible = false;
                cbsorting.Visible=false;
            }
            else
            {
                btninquery.Visible = false;
                btnAttendance.Visible = false;
            }
        }

        private void btninquery_Click(object sender, EventArgs e)
        {
            ucTableSt table = new ucTableSt();
            _ShowNextControl(table);
        }
    }
}
