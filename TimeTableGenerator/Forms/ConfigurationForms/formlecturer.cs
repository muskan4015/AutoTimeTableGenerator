using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TimeTableGenerator.Forms.ConfigurationForms
{
    public partial class formlecturer : Form
    {
        public formlecturer()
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
                    query = "select LecturerID[ID],FullName[Lecturer],ContactNO,IsActive[Status] from LectureTable";
                }
                else
                {
                    query = "select LecturerID[ID],FullName[Lecturer],ContactNO,IsActive[Status] from LectureTable where (FullName+' '+ContactNO)like'%" + searchvalue.Trim() + "%'";
                }
                DataTable Lecturerlist = DatabaseLayer.Retrive(query);
                dgvLecturers.DataSource = Lecturerlist;
                if (dgvLecturers.Rows.Count > 0)
                {
                    dgvLecturers.Columns[0].Width = 30;
                    dgvLecturers.Columns[0].Width = 100;
                    dgvLecturers.Columns[1].Width = 150;
                    dgvLecturers.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            }
            catch
            {

                MessageBox.Show("Some unexpected issue occur,please try again");
            }
        }
        private void formlecturer_Load(object sender, EventArgs e)
        {
            FillGrid(string.Empty);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FillGrid(txtSearch.Text.Trim());
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ep.Clear();
            if (txtLecturerName.Text.Length == 0 || txtLecturerName.Text.Length > 31)
            {
                ep.SetError(txtLecturerName, "Please enter correct FullName!");
                txtLecturerName.Focus();
                txtLecturerName.SelectAll();
                return;
            }

            if (txtContactNo.Text.Length <12)
            {
                ep.SetError(txtContactNo, "Please enter correct Contact Number!");
                txtContactNo.Focus();
                txtContactNo.SelectAll();
                return;
            }

            DataTable checktitle = DatabaseLayer.Retrive("select * from LectureTable where FullName= '" + txtLecturerName.Text.Trim().ToUpper()+ "' and ContactNO='"+txtContactNo.Text.Trim());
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
            String insertquery = string.Format("insert into LectureTable(FullName,ContactNO,IsActive)values('{0}','{1}','{2}')", txtLecturerName.Text.Trim().ToUpper(), txtContactNo.Text.Trim(), chkStatus.Checked);
            bool result = DatabaseLayer.Insert(insertquery);
            if (result == true)
            {
                MessageBox.Show("Save Successfully!");
                DisableComponents();
            }
            else
            {
                MessageBox.Show("Please provide correct Lecturer Details.Then Try Again!");
            }
        }
        public void ClearForm()
        {
            txtLecturerName.Clear();
            txtContactNo.Clear();
            chkStatus.Checked = false;
            FillGrid(string.Empty);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
        public void EnableComponents()
        {
            dgvLecturers.Enabled = false;
            btnClear.Visible = false;
            btnSave.Visible = false;
            btnCancel.Visible = true;
            btnUpdate.Visible = true;
            txtSearch.Enabled = false;
        }

        public void DisableComponents()
        {
            dgvLecturers.Enabled = true;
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
                        txtContactNo.Text = Convert.ToString(dgvLecturers.CurrentRow.Cells[2].Value);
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

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            ep.Clear();
            if (txtLecturerName.Text.Length == 0 || txtLecturerName.Text.Length > 31)
            {
                ep.SetError(txtLecturerName, "Please enter correct FullName!");
                txtLecturerName.Focus();
                txtLecturerName.SelectAll();
                return;
            }

            if (txtContactNo.Text.Length < 12)
            {
                ep.SetError(txtContactNo, "Please enter correct Contact Number!");
                txtContactNo.Focus();
                txtContactNo.SelectAll();
                return;
            }

            DataTable checktitle = DatabaseLayer.Retrive("select * from LectureTable where FullName= '" + txtLecturerName.Text.Trim().ToUpper()
                + "'and ContactNO='"+txtContactNo.Text.Trim()+ "' and LecturerID !='" + Convert.ToString(dgvLecturers.CurrentRow.Cells[0].Value + "'"));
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
            String updatequery = string.Format("update LectureTable set FullName='{0}',ContactNO='{1}',IsActive='{2}'where LecturerID='{3}'",
                txtLecturerName.Text.Trim().ToUpper(), txtContactNo.Text.Trim(), chkStatus.Checked, Convert.ToString(dgvLecturers.CurrentRow.Cells[0].Value));
            bool result = DatabaseLayer.Update(updatequery);
            if (result == true)
            {
                MessageBox.Show("Update Successfully!");
                DisableComponents();
            }
            else
            {
                MessageBox.Show("Please provide correct Lecturer Details.Then Try Again!");
            }
        }
    }
}
