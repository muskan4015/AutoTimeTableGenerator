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

namespace TimeTableGenerator.Forms.LecturerSubjectForms
{
    public partial class formlecturersubject : Form
    {
        public formlecturersubject()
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
                    query = "select LectureSubjectID[ID],SubjectTitle,LecturerID,FullName[Lecturer],CourseID,Title[Subject],IsActive[Status] from V_AllSubjectTeachers";
                }
                else
                {
                    query = "select LectureSubjectID[ID],SubjectTitle,LecturerID,FullName[Lecturer],CourseID," +
                             "Title[Subject],IsActive[Status] from V_AllSubjectTeachers" + 
                              "WHERE(SubjectTitle + ' ' + FullName + ' ' + Title) like '%"+searchvalue.Trim()+"%'";
                }
                DataTable slottimelist = DatabaseLayer.Retrive(query);
                dgvTeacherSubject.DataSource = slottimelist;
                if (dgvTeacherSubject.Rows.Count > 0)
                {
                    dgvTeacherSubject.Columns[0].Visible = false;//LectureSubjectID
                    dgvTeacherSubject.Columns[1].Width = 250;//SubjectTitle
                    dgvTeacherSubject.Columns[2].Visible = false;//LectureID
                    dgvTeacherSubject.Columns[3].Width = 150;// FullName
                    dgvTeacherSubject.Columns[4].Visible = false;//CourseID
                    dgvTeacherSubject.Columns[5].Width = 300;//Title
                    dgvTeacherSubject.Columns[6].Width = 100;//Status
                }
            }
            catch
            {

                MessageBox.Show("Some unexpected issue occur,please try again");
            }
        }
            private void formlecturersubject_Load(object sender, EventArgs e)
        {
            ComboHelper.Allsubject(cmbsubject);
            ComboHelper.AllTeachers(cmbTeachers);
            FillGrid(string.Empty);
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FillGrid(txtSearch.Text.Trim());
        }
        public void ClearForm()
        {
            cmbTeachers.SelectedIndex = 0;
            cmbsubject.SelectedIndex = 0;
            chkStatus.Checked = true;
        }
        public void SaveClearForm()
        {
            cmbTeachers.SelectedIndex = 0;
            cmbsubject.SelectedIndex = 0;
            chkStatus.Checked = true;
            FillGrid(string.Empty);
        }
        public void EnableComponents()
        {
            dgvTeacherSubject.Enabled = false;
            btnClear.Visible = false;
            btnSave.Visible = false;
            txtSearch.Enabled = false;
        }

        public void DisableComponents()
        {
            dgvTeacherSubject.Enabled = true;
            btnClear.Visible = true;
            btnSave.Visible = true;
            txtSearch.Enabled = true;
            ClearForm();
            FillGrid(string.Empty);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                ep.Clear();
                if(cmbTeachers.SelectedIndex==0)
                {
                    ep.SetError(cmbTeachers, "Please Select Teacher!");
                    cmbTeachers.Focus();
                    return;
                }
                ep.Clear();
                if (cmbsubject.SelectedIndex == 0)
                {
                    ep.SetError(cmbsubject, "Please Select Subject!");
                    cmbsubject.Focus();
                    return;
                }
                DataTable dt = DatabaseLayer.Retrive("select*from LectureSubjectTable where LecturerID='" + cmbTeachers.SelectedValue + "'and CourseID='" + cmbsubject.SelectedValue + "'");
                if(dt!=null)
                {
                    if(dt.Rows.Count>0)
                    {
                        ep.SetError(cmbsubject, "Already Registered!");
                        cmbsubject.Focus();
                        return;
                    }
                }
                string insertquery=string.Format("insert into LectureSubjectTable(SubjectTitle, LecturerID,  CourseID,IsActive)values ('{0}','{1}','{2}','{3}')"
                    ,cmbsubject.Text+"("+cmbTeachers.Text+")",cmbTeachers.SelectedValue,cmbsubject.SelectedValue,chkStatus.Checked);
                bool result = DatabaseLayer.Insert(insertquery);
                if (result == true)
                {
                    MessageBox.Show("Subject Assign To Teacher Successfully!");
                    DisableComponents();
                    return;
                }
                else
                {
                    MessageBox.Show("Some Unexpected Issue is Occurs Please Try Again!");
                }
            }
            catch
            {
                MessageBox.Show("Please check Sql Server Connectivity");
            }
        }

        private void cmsedit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvTeacherSubject != null)
                {
                    if (dgvTeacherSubject.Rows.Count > 0)
                    {
                        if (dgvTeacherSubject.SelectedRows.Count == 1)
                        {
                            if (MessageBox.Show("Are you sure you want to update selected rocord?", "Confirmation", 
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                string id = Convert.ToString(dgvTeacherSubject.CurrentRow.Cells[0].Value);
                                bool status = (Convert.ToBoolean(dgvTeacherSubject.CurrentRow.Cells[6].Value) == true ? false : true);
                                string updatequery = "update LectureSubjectTable set IsActive='" + status + "'where LectureSubjectID='" + id + "'";
                                bool result = DatabaseLayer.Update(updatequery);
                                if (result == true)
                                {
                                    MessageBox.Show("Status Changed Successfully!");
                                    DisableComponents();
                                    return;
                                }
                                else
                                {
                                    MessageBox.Show("Some Unexpected Issue is Occurs Please Try Again!");
                                }
                            }
                        }
                    }
                }
            }
            catch
            {

            }
        }
    }
}
