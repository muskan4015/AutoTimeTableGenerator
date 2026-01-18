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
    public partial class formprogramsemester : Form
    {
        public formprogramsemester()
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
                    query = "select ProgramSemesterID [ID],Title,Capacity,ProgramSemesterIsActive[Status],SessionID,ProgramID,SemesterID from v_ProgramSemesterIsActiveList";
                }
                else
                {
                    query = "select ProgramSemesterID [ID],Title,Capacity,ProgramSemesterIsActive[Status],SessionID,ProgramID,SemesterID from v_ProgramSemesterIsActiveList WHERE Title like '%" + searchvalue.Trim() + "%'";

                }
                DataTable slottimelist = DatabaseLayer.Retrive(query);
                dgvLecturers.DataSource = slottimelist;
                if (dgvLecturers.Rows.Count > 0)
                {
                    dgvLecturers.Columns[0].Width = 80;//ProgramSemesterID
                    dgvLecturers.Columns[1].Width = 250;//Title
                    dgvLecturers.Columns[2].Width = 100;//Capacity
                    dgvLecturers.Columns[3].Width = 100;//ProgramSemesterIsActive
                    dgvLecturers.Columns[6].Visible = false;// sesionID
                    dgvLecturers.Columns[4].Visible = false;// ProgramID
                    dgvLecturers.Columns[5].Visible = false;//SemesterID

                }
            }
            catch
            {

                MessageBox.Show("Some unexpected issue occur,please try again");
            }
        }

        private void formprogramsemester_Load(object sender, EventArgs e)
        {
            ComboHelper.Semesters(cmbselectSemester);
            ComboHelper.Programs(cmbSelectProgram);
            ComboHelper.session(cmbSession);
            FillGrid(string.Empty);
        }
        
       private void cmbSession_SelectedIndexChanged(object sender, EventArgs e)
        {
            updatelecturername(); 
        }
        private void cmbSelectProgram_SelectedIndexChanged(object sender, EventArgs e)
        { 
            updatelecturername();
        }

        private void cmbselectSemester_SelectedIndexChanged(object sender, EventArgs e)
        {
            updatelecturername();
        }
        private void updatelecturername()
        {
            try
            {
                string session = cmbSession.Text;
                string program = cmbSelectProgram.Text;
                string semester = cmbselectSemester.Text;

                Console.WriteLine($"Debug: Session: {session}, Program: {program}, Semester: {semester}");

                if (!string.IsNullOrEmpty(session) && !string.IsNullOrEmpty(program) && !string.IsNullOrEmpty(semester))
                {
                    txtLecturerName.Text = $" {program} {session} {semester}";
                }
                else
                {
                    txtLecturerName.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
        

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FillGrid(txtSearch.Text.Trim());
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            ep.Clear();
            if (txtLecturerName.Text.Length == 0)
            {
                ep.SetError(txtLecturerName, "Please select again/Title is Empty!");
                txtLecturerName.Focus();
                txtLecturerName.SelectAll();
                return;
            }
            if (cmbSession.SelectedIndex == 0)
            {
                ep.SetError(cmbSession, "Please select session!");
                cmbSession.Focus();
                return;
            }
            if (cmbSelectProgram.SelectedIndex == 0)
            {
                ep.SetError(cmbSelectProgram, "Please select program!");
                cmbSelectProgram.Focus();
                return;
            }
            if (cmbselectSemester.SelectedIndex == 0)
            {
                ep.SetError(cmbselectSemester, "Please select semester!");
                cmbselectSemester.Focus();
                return;
            }
            if(txtCapacity.Text.Trim().Length==0)
            {
                ep.SetError(txtCapacity, "please enter semester capacity");
                txtCapacity.Focus();
                return;
            }
            DataTable checktitle = DatabaseLayer.Retrive("select * from ProgramSemesterTable where ProgramID= '" + cmbSelectProgram.SelectedValue + "' and SemesterID='" + cmbselectSemester.SelectedValue);
            if (checktitle != null)
            {
                if (checktitle.Rows.Count > 0)
                {
                    ep.SetError(txtLecturerName, "Already exist");
                    txtLecturerName.Focus();
                    txtLecturerName.SelectAll();
                    return;
                }
            }
            String insertquery = string.Format("insert into ProgramSemesterTable(Title,SessionID,ProgramID,SemesterID,IsActive,Capacity)values('{0}','{1}','{2}','{3}','{4}','{5}')",
                txtLecturerName.Text.Trim().ToUpper(),cmbSession.SelectedValue, cmbSelectProgram.SelectedValue, cmbselectSemester.SelectedValue,chkStatus.Checked,txtCapacity.Text.Trim());
            bool result = DatabaseLayer.Insert(insertquery);
            if (result == true)
            {
                MessageBox.Show("Save Successfully!");
                SaveClearForm();
            }
            else
            {
                MessageBox.Show("Please provide correct Details.Then Try Again!");
            }

        }
        public void ClearForm()
        {
            txtLecturerName.Clear();
            cmbselectSemester.SelectedIndex = 0;
            cmbSelectProgram.SelectedIndex = 0;
            cmbSession.SelectedIndex = 0;
            txtLecturerName.Clear();
            txtCapacity.Clear();
            chkStatus.Checked = false;
            FillGrid(string.Empty);
        }
        public void SaveClearForm()
        {
            txtLecturerName.Clear();
            cmbselectSemester.SelectedIndex = 0;
            chkStatus.Checked = true;
            FillGrid(string.Empty);
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
        public void EnableComponents()
        {
            dgvLecturers.Enabled = false;
            txtLecturerName.Enabled = false;
            btnClear.Visible = false;
            btnSave.Visible = false;
            btnCancel.Visible = true;
            btnUpdate.Visible = true;
            txtSearch.Enabled = false;
        }

        public void DisableComponents()
        {
            dgvLecturers.Enabled = true;
            txtLecturerName.Enabled = true;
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
            if (dgvLecturers != null)
            {
                if (dgvLecturers.Rows.Count > 0)
                {
                    if (dgvLecturers.SelectedRows.Count == 1)
                    {
                        txtLecturerName.Text = Convert.ToString(dgvLecturers.CurrentRow.Cells[1].Value);
                        txtCapacity.Text = Convert.ToString(dgvLecturers.CurrentRow.Cells[2].Value);
                        cmbSelectProgram.SelectedValue = Convert.ToString(dgvLecturers.CurrentRow.Cells[4].Value);//program ID
                        cmbselectSemester.SelectedValue = Convert.ToString(dgvLecturers.CurrentRow.Cells[5].Value);//Semester ID
                        cmbSession.SelectedValue = Convert.ToString(dgvLecturers.CurrentRow.Cells[6].Value);//session ID
                        chkStatus.Checked = Convert.ToBoolean(dgvLecturers.CurrentRow.Cells[3].Value);
                        if (dgvLecturers.Rows.Count > 0)
                        {
                            if (dgvLecturers.SelectedRows.Count == 1)
                            {
                                txtLecturerName.Text = Convert.ToString(dgvLecturers.CurrentRow.Cells[1].Value);
                                txtCapacity.Text = Convert.ToString(dgvLecturers.CurrentRow.Cells[2].Value);
                                chkStatus.Checked = Convert.ToBoolean(dgvLecturers.CurrentRow.Cells[3].Value);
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
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            ep.Clear();
            if (txtLecturerName.Text.Length == 0)
            {
                ep.SetError(txtLecturerName, "Please select again/Title is Empty!");
                txtLecturerName.Focus();
                txtLecturerName.SelectAll();
                return;
            }
            if (cmbSession.SelectedIndex == 0)
            {
                ep.SetError(cmbSession, "Please select session!");
                cmbSession.Focus();
                return;
            }

            if (cmbSelectProgram.SelectedIndex == 0)
            {
                ep.SetError(cmbSelectProgram, "Please select program!");
                cmbSelectProgram.Focus();
                return;
            }
            if (cmbselectSemester.SelectedIndex == 0)
            {
                ep.SetError(cmbselectSemester, "Please select semester!");
                cmbselectSemester.Focus();
                return;
            }
            if (cmbSession.SelectedIndex == 0)
            {
                ep.SetError(cmbSession, "Please select session!");
                cmbSession.Focus();
                return;
            }
            DataTable checktitle = DatabaseLayer.Retrive("select * from ProgramSemesterTable where SessionID='" + cmbSession.SelectedValue+"'and ProgramID= '" + cmbSelectProgram.SelectedValue + "' and SemesterID='" + cmbselectSemester.SelectedValue+"'and ProgramSemesterID!='"+Convert.ToString(dgvLecturers.CurrentRow.Cells[0].Value)+"'");
            if (checktitle != null)
            {
                if (checktitle.Rows.Count > 0)
                {
                    ep.SetError(txtLecturerName, "Already exist");
                    txtLecturerName.Focus();
                    txtLecturerName.SelectAll();
                    return;
                }
            }

            String updatequery = string.Format("update ProgramSemesterTable set Title='{0}',SessionID='{1}',ProgramID='{2}',SemesterID='{3}',IsActive='{4}',Capacity='{5}' where ProgramSemesterID='{6}'",
                txtLecturerName.Text.Trim().ToUpper(),cmbSession.SelectedValue, cmbSelectProgram.SelectedValue, cmbselectSemester.SelectedValue, chkStatus.Checked,txtCapacity.Text.Trim(),Convert.ToString(dgvLecturers.CurrentRow.Cells[0].Value));
            bool result = DatabaseLayer.Update(updatequery);
            if (result == true)
            {
                MessageBox.Show("Updated Successfully!");
                DisableComponents();
            }
            else
            {
                MessageBox.Show("Please provide correct Details.Then Try Again!!!");
            }

        }

        private void txtCapacity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
       (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

    
    }
}