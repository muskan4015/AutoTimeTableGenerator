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

namespace TimeTableGenerator.Forms.ProgramSemesterForm
{
    public partial class formprogramsemestersubject : Form
    {
        public formprogramsemestersubject()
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
                    query =" select[ProgramSemesterSubjectID][ID],[ProgramID],[Program],ProgramSemesterID,"+
                        "Title[Semester],LectureSubjectID,SemSubTitle[Subject],Capacity,IsSubjectActive[Status] from"+
                    " V_AllSemesterSubjects WHERE[ProgramSemesterIsActive] = 1 and[ProgramIsActive] = 1"+
                        "and[SemesterIsActive] = 1 and[SubjectIsActive] = 1"+
                        "order by ProgramSemesterID";
                }
                else
                {
                    query = "select [ProgramSemesterSubjectID] [ID],[ProgramID],[Program],ProgramSemesterID," +
                        "Title [Semester],LectureSubjectID,SemSubTitle [Subject],Capacity,IsSubjectActive [Status] from" +
                        "V_AllSemesterSubjects WHERE[ProgramSemesterIsActive] = 1 and[ProgramIsActive] = 1 " +
                        "and[SemesterIsActive] = 1 and [SubjectIsActive] = 1" +
                        "AND (Program+' '+Title+' '+SemSubTitle)like '%"+searchvalue+"%' order by ProgramSemesterID";
                }
                DataTable slottimelist = DatabaseLayer.Retrive(query);
                dgvTeacherSubject.DataSource = slottimelist;
                if (dgvTeacherSubject.Rows.Count > 0)
                {
                    dgvTeacherSubject.Columns[0].Visible = false;//ProgramSemesterSubjectID
                    dgvTeacherSubject.Columns[1].Visible = false;//ProgramID
                    dgvTeacherSubject.Columns[2].Width = 120;//Program
                    dgvTeacherSubject.Columns[3].Visible = false;//ProgramSemesterID
                    dgvTeacherSubject.Columns[4].Width = 150;// semester
                    dgvTeacherSubject.Columns[5].Visible = false;//LectureSubjectID
                    dgvTeacherSubject.Columns[6].Width = 300;//Subject
                    dgvTeacherSubject.Columns[7].Width = 80;//Capacity
                    dgvTeacherSubject.Columns[8].Width = 80;//Status
                    dgvTeacherSubject.ClearSelection();
                }
            }
            catch
            {

                MessageBox.Show("Some unexpected issue occur,please try again");
            }
        }
            private void formprogramsemestersubject_Load(object sender, EventArgs e)
        {
            ComboHelper.AllProgramSemesters(cmbSemesters);
            ComboHelper.AllTeacherSubject(cmbsubject);
            FillGrid(string.Empty);
        }
       
        private void cmbSemesters_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbsubject_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtTitle.Text = cmbsubject.SelectedIndex==0?string.Empty: cmbsubject.Text;
        }
        public void ClearForm()
        {
            txtTitle.Clear();
            cmbsubject.SelectedIndex = 0;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FillGrid(txtSearch.Text.Trim());
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ep.Clear();
            if(txtTitle.Text.Trim().Length==0)
            {
                ep.SetError(txtTitle, "Please Enter Semester Subject Title!!");
                txtTitle.Focus();
                txtTitle.SelectAll();
                return;
            }
            if (cmbSemesters.SelectedIndex == 0)
            {
                ep.SetError(cmbSemesters, "Please Select Semester!!");
                cmbSemesters.Focus();
                cmbSemesters.SelectAll();
                return;
            }
            if (cmbsubject.SelectedIndex == 0)
            {
                ep.SetError(cmbsubject, "Please Select Subject!!");
                cmbsubject.Focus();
                cmbsubject.SelectAll();
                return;
            }
            string checkquery = "select * from ProgramSemesterSubjectTable where" +
                "ProgramSemesterID='" + cmbSemesters.SelectedValue + "'and" +
                "LectureSubjectID='" + cmbsubject.SelectedValue + "'";
            DataTable dt = DatabaseLayer.Retrive(checkquery);

            if(dt!=null)
            {
                if(dt.Rows.Count>0)
                {
                    ep.SetError(cmbsubject, "Already Exist!!");
                    cmbsubject.Focus();
                    return;
                }
            }
            string insertquery = string.Format("insert into ProgramSemesterSubjectTable" +
                "(SemSubTitle,ProgramSemesterID,LectureSubjectID)values('{0}','{1}','{2}')",
                txtTitle.Text.Trim().ToUpper(), cmbSemesters.SelectedValue, cmbsubject.SelectedValue);

            bool result = DatabaseLayer.Insert(insertquery);
            if(result==true)
            {
                MessageBox.Show("Subject Align Successfully");
                FillGrid(string.Empty);
                ClearForm();
            }
            else
            {
                MessageBox.Show("Please Provide correct details, and Try Again!!");
            }

        }

        private void cmsedit_Click(object sender, EventArgs e)
        {
            if(dgvTeacherSubject!=null)
            {
                if(dgvTeacherSubject.Rows.Count>0)
                {
                    if (dgvTeacherSubject.SelectedRows.Count == 1)
                    {
                        if (MessageBox.Show("Are you sure you want to Change Status?", "Confirmation",
                                 MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            bool existstatus = Convert.ToBoolean(dgvTeacherSubject.CurrentRow.Cells[8].Value);
                            int semestersubjectid = Convert.ToInt32(dgvTeacherSubject.CurrentRow.Cells[0].Value);
                            bool status = false;
                            if (existstatus == true)
                            {
                                status = false;
                            }
                            else
                            {
                                status = true;
                            }
                            string updatequery = string.Format("update ProgramSemesterSubjectTable set IsSubjectActive='"+status+"' where ProgramSemesterSubjectID='"+semestersubjectid+"'");
                            bool result = DatabaseLayer.Update(updatequery);
                            if(result==true)
                            {
                                MessageBox.Show("Status Change Successfully!!");
                                FillGrid(string.Empty);
                            }
                            else
                            {
                                MessageBox.Show("Please Try Again!");
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please Select One Record!");
                    }
                }
                else
                {
                    MessageBox.Show("List is Empty!");
                }
            }
            else
            {
                MessageBox.Show("List is Empty!!");
            }
        }

    
    }
}
