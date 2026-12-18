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
    public partial class ucAdd_update : UserControl
    {
        enum enMode { Add, Update }
        enMode _Mode = enMode.Add;

        clsTeachers _Teacher ;
        public ucAdd_update()
        {
            InitializeComponent();
        }

        public ucAdd_update(int TeacherID)
        {
            InitializeComponent();
         
               _Teacher = clsTeachers.Find(TeacherID);
                if (_Teacher != null)
                {
                    txFirstName.Text = _Teacher.FirstName;
                    tbLastName.Text = _Teacher.LastName;
                    tbPhone.Text = _Teacher.Phone;
                    tbEmail.Text = _Teacher.Email;
                    tbSubject.Text = _Teacher.Subject;
                    tbUsername.Text = _Teacher.UserName;
                    pbPhoto.ImageLocation = _Teacher.ImagePath;
                   
                    cbRole.SelectedIndex = (byte)_Teacher.Role - 1;

                    _Mode = enMode.Update;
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
                else if (ctrl is PictureBox pb)
                {
                    btnremove_Click(this, null);
                }
                else if (ctrl is ComboBox cb)
                {
                    cbRole.SelectedIndex = -1;
                }
            }
        }

        private bool _Validateinputs()
        {
            if (string.IsNullOrWhiteSpace(txFirstName.Text) ||
       string.IsNullOrWhiteSpace(tbLastName.Text) ||
       string.IsNullOrWhiteSpace(tbSubject.Text) ||
       string.IsNullOrWhiteSpace(tbPhone.Text) ||
       string.IsNullOrWhiteSpace(tbEmail.Text) ||
       string.IsNullOrWhiteSpace(tbUsername.Text) ||
       string.IsNullOrWhiteSpace(tbPassword.Text) ||
       cbRole.SelectedIndex == -1)
            {
                MessageBox.Show("الرجاء ملئ جميع الحقول", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void _AddNewItem()
        {
            clsTeachers teacher = new clsTeachers();

            teacher.FirstName = txFirstName.Text;
            teacher.LastName = tbLastName.Text;
            teacher.Subject = tbSubject.Text;
            teacher.Phone = tbPhone.Text;
            teacher.Email = tbEmail.Text;
            teacher.ImagePath = pbPhoto.ImageLocation;
            teacher.UserName = tbUsername.Text;
            teacher.Password = tbPassword.Text;
            teacher.Role = (clsTeachers.enRole)cbRole.SelectedIndex +1 ;


            if (teacher.Save())
            {
                MessageBox.Show("تم اضافة بنجاح !", "إضافة", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                _CleanControl(this);
            }
            else
            {
                MessageBox.Show("لم يتم اضافة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _UpdateItem()
        {
            _Teacher.FirstName = txFirstName.Text;
            _Teacher.LastName = tbLastName.Text;
            _Teacher.Subject = tbSubject.Text;
            _Teacher.Phone = tbPhone.Text;
            _Teacher.Email = tbEmail.Text;
            _Teacher.ImagePath = pbPhoto.ImageLocation;
            _Teacher.UserName = tbUsername.Text;
            _Teacher.Password = tbPassword.Text;
            _Teacher.Role = (clsTeachers.enRole)cbRole.SelectedIndex + 1;

           if( _Teacher.Save())
            {

                MessageBox.Show("تم التعديل بنجاح !", "التعديل", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                this.Parent.Controls.Remove(this);
                this.Dispose();
            }
            else
            {
                MessageBox.Show("لم يتم التعديل", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (!_Validateinputs())
            {
                return;
            }
           
                switch (_Mode)
                {
                    case enMode.Update:
                    _UpdateItem();
                        break;
                    case enMode.Add:
                    _AddNewItem();
                    break;
                }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (this.Parent != null)
            {
                this.Parent.Controls.Remove(this);
                this.Dispose();
            }
        }

        private void lnlSetPhoto_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            ofd.Title = "اختر الصورة";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string Path= ofd.FileName;
                pbPhoto.ImageLocation = Path;
                btnremove.Visible = true;
            }
        }

        private void btnremove_Click(object sender, EventArgs e)
        {
            pbPhoto.ImageLocation = null;
            btnremove.Visible= false;
        }

        private void ucAdd_update_Load(object sender, EventArgs e)
        {

        }
    }
}
