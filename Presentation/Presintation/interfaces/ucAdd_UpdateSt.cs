using Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace Presintation
{
    public partial class ucAdd_UpdateSt : UserControl
    {
        enum enMode { Add, Update }
        enMode _Mode = enMode.Add;
        private DataTable _dtClasses;
        private bool flag=false;

        private clsStudent _student1 = null;
        public ucAdd_UpdateSt()
        {
            InitializeComponent();
            _LoadLevels();
            lbln.Visible = false;
            lblAcademic_Num.Visible = false;
            _Mode = enMode.Add;
        }

        public ucAdd_UpdateSt(int StudentID)
        {
            InitializeComponent();

           _student1 = clsStudent.Find(StudentID);
           
            if (_student1 != null)
            {

                txFirstName.Text = _student1.FirstName;
                txMidName.Text = _student1.MidName;
                txLastName.Text = _student1.LastName;
                txPhone.Text = _student1.Phone;
                lblAcademic_Num.Text = _student1.Academic_Num.ToString();

                _LoadLevels();
               DataRow [] rows = _dtClasses.Select($"ClassID = {_student1.ClassId}") ;

                if (rows.Length > 0)
                {
                    cbLevel.SelectedValue =rows [0]["Level"];
                    cbName.SelectedValue = _student1.ClassId;
                }

                _Mode = enMode.Update;
            }
        }

        private void _LoadLevels()
        {
            _dtClasses = clsClasses.GetAllClasses();

            //Distinct the level
            DataTable dtLevels = _dtClasses.DefaultView.ToTable(true, "Level");

            cbLevel.DisplayMember = "Level";
            cbLevel.ValueMember = "Level";
            cbLevel.DataSource = dtLevels; 
            cbLevel.SelectedIndex = -1;
            flag = true;
        }

        private void cbLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (flag)
            {
                string SelectedLevel = cbLevel.SelectedValue.ToString();
                DataView dv = _dtClasses.DefaultView;
                dv.RowFilter = $"Level={SelectedLevel}";

                cbName.DisplayMember = "Name";
                cbName.ValueMember = "ClassID";
                cbName.DataSource = dv;
            }
          
        }

        private void _AddNewItem()
        {
            clsStudent student = new clsStudent();

            student.FirstName = txFirstName.Text;
            student.MidName = txMidName.Text;
            student.LastName = txLastName.Text;
            student.ClassId = Convert.ToInt32(cbName.SelectedValue);
            student.Phone = txPhone.Text;
            if( student.Save())
            {

                MessageBox.Show($" !تم أضافة الطالب بنجاح \n {student.Academic_Num} رقم الاكاديمي", "إضافة", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                _CleanControl(this);
                flag = true;
            }
            else
            {
                MessageBox.Show("*هناك خطأ ما*", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _UpdateItem()
        {
            _student1.FirstName = txFirstName.Text;
            _student1.MidName = txMidName.Text;
            _student1.LastName = txLastName.Text;
            _student1.Phone = txPhone.Text;
            _student1.ClassId= Convert.ToInt32(cbName.SelectedValue);
            if (_student1.Save())
            {
                MessageBox.Show($" !تم التعديل بنجاح ", "إضافة", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);           
                this.Parent.Controls.Remove(this);
                this.Dispose();
            }
            else
            {
                MessageBox.Show("*هناك خطأ ما*", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {       
            if (cbName.SelectedValue != null && !string.IsNullOrWhiteSpace( txFirstName.Text) 
                && !string.IsNullOrWhiteSpace(txLastName.Text) && !string.IsNullOrWhiteSpace(txPhone.Text)) 
            {
                switch (_Mode)
                {
                    case enMode.Add:
                        _AddNewItem();
                        break;

                    case enMode.Update:
                        _UpdateItem();
                        break;
                }
            }
            else
            {
                MessageBox.Show("الرجاء ملئ جميع الحقول","خطأ",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void _CleanControl(Control parent)
        {
            foreach(Control ctrl in parent.Controls)
            {
                if(ctrl is TextBox txt)
                {
                    txt.Clear();
                }
            }

            flag = false;
            cbLevel.SelectedValue = 0;
            cbName.DataSource = null;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            
            this.Parent.Controls.Remove(this);
            this.Dispose();


        }
    }
}
