using Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presintation
{
    public partial class ucTableSt : UserControl
    {
        private DataView _dvStudents;

        private DataTable _dtClasses;

        public enum enMode {  Delete , Update , Attendance}
        private enMode _mode ;
 
        public ucTableSt(enMode mode)
        {
            InitializeComponent();
            this._mode = mode;
        }

        public ucTableSt()
        {
            InitializeComponent();
            cbName.Visible = false;
            cbLevel.Visible = false;
            btnSave.Visible = false;
            dgvStudents.DataSource = clsAttendances.GetAllAttendancesDetails();
            dgvStudents.ReadOnly = true;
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
            _LoadLevelAndName();
            DataTable dataTable = clsStudent.GetAllStudents();
            if (dataTable != null)
            {
                if (_mode == enMode.Attendance)
                {
                    DataColumn column = new DataColumn();
                    column.ColumnName = "Status";
                    column.DataType = typeof(bool);
                    column.DefaultValue = true;
                    dataTable.Columns.Add(column);
                }
                _dvStudents = dataTable.DefaultView;
            }
           
        }
        private void _ShowAllstudents()
        {
            _Load();

            if (_dvStudents != null)
            {
                
                    dgvStudents.DataSource = _dvStudents;
                if(dgvStudents.Columns.Contains("StudentID"))
                {
                    dgvStudents.Columns["StudentID"].Visible = false;
                }
                if (_mode == enMode.Attendance)
                {
                    dgvStudents.Visible = false;
                }
            }
           
        }

        private void ucTable_Load(object sender, EventArgs e)
        {
            switch (_mode)
            {
                case enMode.Delete:
                    تعديلToolStripMenuItem.Visible = false;
                    _ShowAllstudents();
                    break;
                case enMode.Update:
                    حذفToolStripMenuItem.Visible = false;
                    btnSave.Visible = false;
                    _ShowAllstudents();
                    break;
                case enMode.Attendance:
                    تعديلToolStripMenuItem.Visible = false;
                    حذفToolStripMenuItem.Visible = false;
                    _ShowAllstudents();
                    break;
            }
        }
        private void _LoadLevelAndName()
        {
            _dtClasses = clsClasses.GetAllClasses();

            //Distinct the level
            DataTable dtLevels = _dtClasses.DefaultView.ToTable(true, "Level");

            cbLevel.DisplayMember = "Level";
            cbLevel.ValueMember = "Level";
            cbLevel.DataSource = dtLevels;

        }
        private void cbLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dvStudents != null)
            {
                string SelectedLevel = cbLevel.SelectedValue.ToString();
                DataView dv = _dtClasses.DefaultView;
                dv.RowFilter = $"Level={SelectedLevel}";

                if (_mode != enMode.Attendance)
                {
                    _dvStudents.RowFilter = $"Level = {SelectedLevel}";
                }

                //i stopped here bug is filter

                cbName.DisplayMember = "Name";
                cbName.ValueMember = "Name";
                cbName.DataSource = dv;
                cbName.SelectedIndex = -1;
            }
            else
            {
                cbLevel.SelectedIndex = -1;
            }
            
        }
        private void cbName_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (_mode == enMode.Attendance )
            {
                dgvStudents.Visible = true;
            }
            string filterlevel = "";
            string filtername = "";
            filterlevel = cbLevel.SelectedValue.ToString() ;
            filtername = cbName.SelectedValue.ToString();
            _dvStudents.RowFilter = $"Level = {filterlevel} and Name = '{filtername}'";
           
           
        }
        private void حذفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_mode != enMode.Delete) return;

            if (dgvStudents.CurrentRow != null && _dvStudents != null)
            {
                _dvStudents.Delete(dgvStudents.CurrentRow.Index);
            }
            else
            {
                MessageBox.Show("لم يتم مسح الطالب!","خطأ",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void SaveAttendances()
        {
            clsAttendances attendance = new clsAttendances(_dvStudents.ToTable());
            if(attendance.Save())
            {
                MessageBox.Show("تم الحفظ", "الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                MessageBox.Show("لم يتم الحفظ!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void DeleteRecord()
        {
            DataTable dt = _dvStudents.Table;

            DataTable deletedrows = dt.GetChanges(DataRowState.Deleted);

            if (deletedrows != null)
            {
                foreach (DataRow row in deletedrows.Rows)
                {
                    int StudentID = Convert.ToInt32(row["StudentID", DataRowVersion.Original]);
                    clsStudent.DeleteStudentsByStudentID(StudentID);
                }
                dt.AcceptChanges();
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            
            if (_mode == enMode.Attendance)
            {
                if (cbLevel.SelectedIndex == -1 && cbName.SelectedIndex == -1)
                {
                    MessageBox.Show("الرجاء اختيار الطلاب!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    SaveAttendances();
                }
            }
            else if (_mode == enMode.Delete)
            {
                DeleteRecord();
            }

            if (this.Parent != null)
            {
                this.Parent.Controls.Remove(this);
                this.Dispose();
            }
        }
        private void تعديلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_mode != enMode.Update) return;

            ucAdd_UpdateSt add_UpdateSt = new ucAdd_UpdateSt
             (Convert.ToInt32(dgvStudents.CurrentRow.Cells["StudentID"].Value));


            this.Parent.Controls.Add(add_UpdateSt);
            add_UpdateSt.BringToFront();
            this.Parent.Controls.Remove(this);
        }


    }
}
