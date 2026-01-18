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
using TimeTableGenerator.AllModels;

namespace TimeTableGenerator.Forms.Timeslotform
{
    public partial class formdaytimeslots1 : Form
    {
        public formdaytimeslots1()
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
                    query = "select DayTimeSlotID,ROW_NUMBER() over(order by DayTimeSlotID) as SrNo,DayID,Name[Day],SlotTitle[Slot title],StartTime[Start Time],EndTime[End Time],SlotStatus[Status] from v_AllActiveTimeSlots WHERE SlotStatus=1";
                }
                else
                {
                    query = "select DayTimeSlotID,ROW_NUMBER() over(order by DayTimeSlotID) as SrNo,DayID,Name[Day],SlotTitle[Slot title],StartTime[Start Time],EndTime[End Time],SlotStatus[Status] from v_AllActiveTimeSlots" + "" +
                        " WHERE SlotStatus=1 AND(Name+' '+SlotTitle) like '%" + searchvalue.Trim() + "%'";
                }
                DataTable slottimelist = DatabaseLayer.Retrive(query);
                dgvSlots.DataSource = slottimelist;
                if (dgvSlots.Rows.Count > 0)
                {
                    dgvSlots.Columns[0].Visible = false;//DayTimeSlotID
                    dgvSlots.Columns[1].Width = 80;//Sr.No
                    dgvSlots.Columns[2].Visible = false;//DayID
                    dgvSlots.Columns[3].Width = 130;// Name
                    dgvSlots.Columns[4].Width = 150;//SlotTitle
                    dgvSlots.Columns[5].Width = 100;//StartTime
                    dgvSlots.Columns[6].Width = 100;//EndTime
                    dgvSlots.Columns[7].Width = 80;//IsActive
                }
            }
            catch
            {

                MessageBox.Show("Some unexpected issue occur,please try again");
            }
        }

        private void formdaytimeslots1_Load(object sender, EventArgs e)
        {
            dtpStartTime.Value = new DateTime(2020, 12, 12, 8, 0, 0);
            dtpEndTime.Value = new DateTime(2020, 12, 12, 15, 0, 0);
            ComboHelper.AllDays(cmbOfDays);
            ComboHelper.TimeslotNumber(cmbnooftimeslot);
            FillGrid(string.Empty);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FillGrid(txtSearch.Text.Trim());
        }
        public void ClearForm()
        {
            cmbOfDays.SelectedIndex = 0;
            cmbnooftimeslot.SelectedIndex = 0;
            chkStatus.Checked = true;
        }
        public void SaveClearForm()
        {
            cmbOfDays.SelectedIndex = 0;
            cmbnooftimeslot.SelectedIndex = 0;
            chkStatus.Checked = true;
            FillGrid(string.Empty);
        }
        public void EnableComponents()
        {
            dgvSlots.Enabled = false;
            btnClear.Visible = false;
            btnSave.Visible = false;
            btnCancel.Visible = true;
            btnUpdate.Visible = true;
            txtSearch.Enabled = false;
        }

        public void DisableComponents()
        {
            dgvSlots.Enabled = true;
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

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                ep.Clear();
                if (cmbOfDays.SelectedIndex == 0)
                {
                    ep.SetError(cmbOfDays, "Please Select days!");
                    cmbOfDays.Focus();
                    return;
                }
                ep.Clear();
                if (cmbnooftimeslot.SelectedIndex == 0)
                {
                    ep.SetError(cmbnooftimeslot, "Please Select Timeslots per day!");
                    cmbnooftimeslot.Focus();
                    return;
                }
                string updatequery = "update DayTimeSlotTable set IsActive=0 where DayID='" + cmbOfDays.SelectedValue + "'";
                bool updateresult = DatabaseLayer.Update(updatequery);
                if (updateresult == true)
                {
                    List<TimeSlotsMV> timeSlots = new List<TimeSlotsMV>();
                    TimeSpan time = dtpEndTime.Value - dtpStartTime.Value;
                    int totalminutes = (int)time.TotalMinutes;
                    int numberoftimeslot = Convert.ToInt32(cmbnooftimeslot.SelectedValue);
                    int slot = totalminutes / numberoftimeslot;
                    int i = 0;
                    do
                    {
                        var timeslot = new TimeSlotsMV();
                        var FromTime = (dtpStartTime.Value).AddMinutes(slot * i);
                        i++;
                        var ToTime = (dtpStartTime.Value).AddMinutes(slot * i);
                        string title = FromTime.ToString("HH:mm tt") + "-" + ToTime.ToString("HH:mm tt");
                        timeslot.FromTime = FromTime;
                        timeslot.ToTime = ToTime;
                        timeslot.SlotTitle = title;
                        timeSlots.Add(timeslot);
                    }
                    while (i < numberoftimeslot);
                    bool insertstatus = true;
                    foreach (TimeSlotsMV slottime in timeSlots)
                    {
                        string insertquery = string.Format("insert into DayTimeSlotTable(DayID,SlotTitle, StartTime, EndTime, IsActive)values ('{0}','{1}','{2}','{3}','{4}')",
                            cmbOfDays.SelectedValue, slottime.SlotTitle, slottime.FromTime, slottime.ToTime, chkStatus.Checked);

                        bool result = DatabaseLayer.Insert(insertquery);
                        if (result == false)
                        {
                            insertstatus = false;
                        }
                    }
                    if (insertstatus == true)
                    {
                        MessageBox.Show("slots created successfully");
                        DisableComponents();
                    }
                    else
                    {
                        MessageBox.Show("Please Provide Correct Details and Try Again!");
                    }
                }
                else
                {
                    MessageBox.Show("Please Provide Correct Details and Try Again!!!");
                }
            }
            catch
            {
                MessageBox.Show("Check Sql Server Agent Connectivity!");
            }
        }

        private void cmsedit_Click(object sender, EventArgs e)
        {
            if (dgvSlots != null)
            {
                if (dgvSlots.Rows.Count > 0)
                {
                    if (dgvSlots.SelectedRows.Count == 1)
                    {
                        string slot= Convert.ToString(dgvSlots.CurrentRow.Cells[0].Value);
                        string updatequery = "update DayTimeSlotTable set IsActive=0 where DayTimeSlotID='" + Convert.ToString(dgvSlots.CurrentRow.Cells[0].Value) + "'";
                        bool result = DatabaseLayer.Update(updatequery);
                        if (result == true)
                        {
                            MessageBox.Show("Break Time is Marked and Exclude from Timetable!");
                            DisableComponents();
                        }
                    }
                }

            }
        }
    }
}
