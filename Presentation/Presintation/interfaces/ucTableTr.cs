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
    public partial class ucTableTr : UserControl
    {
        DataView _dvTeachers;

        public enum enMode { Delete , Update}
        private enMode _mode = enMode.Delete;

        public ucTableTr(enMode mode)
        {
            InitializeComponent();
            this._mode = mode;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (this.Parent != null)
            {
                this.Parent.Controls.Remove(this);
                this.Dispose();
            }
        }

        private void _Load()
        {
            DataTable dataTable = clsTeachers.GetAllTeacherswithUsername();

            if (dataTable != null)
            {
                _dvTeachers = dataTable.DefaultView;
                dgvTeachers.DataSource = _dvTeachers;

                if (dgvTeachers.Columns.Contains("TeacherID"))
                {
                    dgvTeachers.Columns["TeacherID"].Visible = false;
                }
            }

            switch (_mode)
            {
                case enMode.Delete:
                    تعديلToolStripMenuItem.Visible = false;
                    break;
                case enMode.Update:
                    حذفToolStripMenuItem.Visible = false;
                    btnSave.Visible = false;
                    break;
            }


        }

        private void ucTableTr_Load(object sender, EventArgs e)
        {
            _Load();
        }

        private void حذفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this._mode != enMode.Delete) return;

            if (dgvTeachers.CurrentRow != null && _dvTeachers != null)
            { _dvTeachers.Delete(dgvTeachers.CurrentRow.Index); }
            else
            {
                MessageBox.Show("خطأ لم يتم حذف !","خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DataTable dt= _dvTeachers.Table;
            DataTable Deletedroes = dt.GetChanges(DataRowState.Deleted);

            if (Deletedroes != null)
            {
                foreach (DataRow row in Deletedroes.Rows)
                {
                    int TeacherID = Convert.ToInt32(row["TeacherID", DataRowVersion.Original]);
                   
                    clsTeachers.DeleteTeacherByTeacherID(TeacherID);
                }

                dt.AcceptChanges();
            }

            if (this.Parent != null)
            {
                this.Parent.Controls.Remove(this);
                this.Dispose();
            }
        }

        private void _ShowFilterData()
        {
            string filtertext = "";
            if (_dvTeachers != null)
            {

                filtertext = cbName.Text;
                _dvTeachers.RowFilter = $"RoleName = '{filtertext}'";
                dgvTeachers.DataSource = _dvTeachers;
            }
        }

        private void cbName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbName.SelectedIndex != -1)
            {
                _ShowFilterData();
            }
        }

        private void تعديلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this._mode != enMode.Update) return;
            
                ucAdd_update add_Update = new ucAdd_update(Convert.ToInt32(dgvTeachers.CurrentRow.Cells["TeacherID"].Value));

                this.Parent.Controls.Add(add_Update);
                add_Update.BringToFront();
                this.Parent.Controls.Remove(this);
            
        }
    }
}
