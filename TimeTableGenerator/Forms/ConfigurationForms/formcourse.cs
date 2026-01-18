using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TimeTableGenerator.SourceCode;

namespace TimeTableGenerator.Forms.ConfigurationForms
{
    public partial class formcourse : Form
    {
        public formcourse()
        {
            InitializeComponent();
        }

        public void FillGrid(string searchvalue)
        {
            try
            {
                string query = string.Empty;
                if (string.IsNullOrEmpty(searchvalue.Trim()))
                {
                    query = "select CourseID[ID],Title[subject],CrHrs,RoomTypeID,TypeName[Type],IsActive from V_AllSubjects";
                }
                else
                {
                    query = "select CourseID[ID],Title[subject],CrHrs,RoomTypeID,TypeName[Type],IsActive from V_AllSubjects where (Title+' '+TypeName) like'%" + searchvalue.Trim() + "%'";
                }
                DataTable courselist = DatabaseLayer.Retrive(query);
                dgvCourses.DataSource = courselist;
                if (dgvCourses.Rows.Count > 0)
                {
                    dgvCourses.Columns[0].Width = 80;// CourseID
                    dgvCourses.Columns[1].Width = 150;//Title
                    dgvCourses.Columns[2].Width = 60;//CrHrs
                    dgvCourses.Columns[3].Visible = false;//RoomTypeID
                    dgvCourses.Columns[4].Width = 90;//TypeName
                    dgvCourses.Columns[5].Width = 80;//IsActive
                }
            }
            catch
            {

                MessageBox.Show("Some unexpected issue occur,please try again");
            }
        }

        private void formcourse_Load(object sender, EventArgs e)
        {
            cmbCrHrs.SelectedIndex = 0;
            ComboHelper.RoomTypes(cmbSelectType);
            FillGrid(string.Empty);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FillGrid(txtSearch.Text.Trim());
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            ep.Clear();
            if (cmbSelectType.SelectedIndex == 0)
            {
                ep.SetError(txtSubjectTitle, "Please Enter Subject Title!");
                txtSubjectTitle.Focus();
                txtSubjectTitle.SelectAll();
                return;
            }

            DataTable checktitle = DatabaseLayer.Retrive("select * from CourseTable where Title= '" + txtSubjectTitle.Text.Trim() + "'");
            if (checktitle != null)
            {
                if (checktitle.Rows.Count > 0)
                {
                    ep.SetError(txtSubjectTitle, "Already exist");
                    txtSubjectTitle.Focus();
                    txtSubjectTitle.SelectAll();
                    return;
                }
            }
            String insertquery = string.Format("insert into CourseTable(Title,CrHrs,RoomTypeID,IsActive)values('{0}','{1}','{2}','{3}')",
                txtSubjectTitle.Text.Trim(), cmbCrHrs.Text, cmbSelectType.SelectedValue, chkStatus.Checked);
            bool result = DatabaseLayer.Insert(insertquery);
            if (result == true)
            {
                MessageBox.Show("Save Successfully!");
                SaveClearForm();
            }
            else
            {
                MessageBox.Show("Please enter correct Details.Then Try Again!");
            }
        }
        public void SaveClearForm()
        {
            txtSubjectTitle.Clear();
            chkStatus.Checked = true;
            FillGrid(string.Empty);
        }
        public void ClearForm()
        {
            txtSubjectTitle.Clear();
            cmbSelectType.SelectedIndex = 0;
            cmbCrHrs.SelectedIndex = 0;
            chkStatus.Checked = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
        public void EnableComponents()
        {
            dgvCourses.Enabled = false;
            btnClear.Visible = false;
            btnSave.Visible = false;
            btnCancel.Visible = true;
            btnUpdate.Visible = true;
            txtSearch.Enabled = false;
        }

        public void DisableComponents()
        {
            dgvCourses.Enabled = true;
            btnClear.Visible = true;
            btnSave.Visible = true;
            btnCancel.Visible = false;
            btnUpdate.Visible = false;
            txtSearch.Enabled = true;
            ClearForm();
            FillGrid(string.Empty);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DisableComponents();
        }

        private void cmsedit_Click(object sender, EventArgs e)
        {
            if (dgvCourses != null)
            {
                if (dgvCourses.Rows.Count > 0)
                {
                    if (dgvCourses.SelectedRows.Count == 1)
                    {
                        txtSubjectTitle.Text = Convert.ToString(dgvCourses.CurrentRow.Cells[1].Value);
                        cmbSelectType.SelectedValue = Convert.ToString(dgvCourses.CurrentRow.Cells[3].Value);//program ID
                        cmbCrHrs.Text = Convert.ToString(dgvCourses.CurrentRow.Cells[2].Value);//Semester ID
                        chkStatus.Checked = Convert.ToBoolean(dgvCourses.CurrentRow.Cells[5].Value);
                        EnableComponents();
                    }
                    else
                    {
                        MessageBox.Show("Please select one Record!");
                    }
                }
                else
                {
                    MessageBox.Show("List is Empty!");
                }
            }
            else
            {
                MessageBox.Show("List is Empty!");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            ep.Clear();
            if (cmbSelectType.SelectedIndex == 0)
            {
                ep.SetError(txtSubjectTitle, "Please Enter Subject Title!");
                txtSubjectTitle.Focus();
                txtSubjectTitle.SelectAll();
                return;
            }

            DataTable checktitle = DatabaseLayer.Retrive("select * from CourseTable where Title= '" + txtSubjectTitle.Text.Trim() + "'and CourseID!='"+ Convert.ToString(dgvCourses.CurrentRow.Cells[0].Value)+"'");
            if (checktitle != null)
            {
                if (checktitle.Rows.Count > 0)
                {
                    ep.SetError(txtSubjectTitle, "Already exist");
                    txtSubjectTitle.Focus();
                    txtSubjectTitle.SelectAll();
                    return;
                }
            }
            String updatequery = string.Format("update CourseTable set Title='{0}',CrHrs='{1}',RoomTypeID='{2}',IsActive='{3}' Where CourseID='{4}'", txtSubjectTitle.Text.Trim(), cmbCrHrs.Text, cmbSelectType.SelectedValue, chkStatus.Checked, Convert.ToString(dgvCourses.CurrentRow.Cells[0].Value));
            bool result = DatabaseLayer.Update(updatequery);
            if (result == true)
            {
                MessageBox.Show("Update Successfully!");
                DisableComponents();
            }
            else
            {
                MessageBox.Show("Please provide correct Details.Then Try Again!");
            }
        }

        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            FillGrid(txtSearch.Text.Trim());
        }
    }
}
