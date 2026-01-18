using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TimeTableGenerator.Forms.ConfigurationForms;
using TimeTableGenerator.Forms.LecturerSubjectForms;
using TimeTableGenerator.Forms.ProgramSemesterForm;
using TimeTableGenerator.Forms.Timeslotform;
using TimeTableGenerator.Reports;

namespace TimeTableGenerator.Forms
{
    public partial class HomeForm : Form
    {
        formcourse CoursesForm;
        Formday DaysForm;
        formlab LabsForm;
        formlecturer LecturesForm;
        formprogram ProgramForm;
        formroom RoomForm;
        formsemester SemestersForm;
        formsession SessionForm;
        formlecturersubject LecturesSubjectForm;
        formprogramsemester ProgramSemestersForm;
        formprogramsemestersubject ProgramSemesterSubjectForm;
        formdaytimeslots1 DayTimeSlotsForm;
        frmSemesterSections SemesterSectionsForm;
        Frmgeneratetimetable AutoGenerateTimeTableForm;
        frmPrintAllSemesterTimeTable PrintAllTimeTablesForm;
        frmPrintTeacherWiseTimeTable PrintAllTeacherTimeTablesForm;
        public HomeForm()
        {
            InitializeComponent();
            tsslbldatetime.Text = DateTime.Now.ToString("dd MMMM yyyy   HH:mm:ss");
        }

        private void HomeForm_Load(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            if (ProgramForm == null)
            {
                ProgramForm = new formprogram();
            }
            ProgramForm.ShowDialog();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (SessionForm == null)
            {
                SessionForm = new formsession();
            }
            SessionForm.ShowDialog();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (CoursesForm == null)
            {
                CoursesForm = new formcourse();
            }
            CoursesForm.ShowDialog();
        }

        private void newLectureToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (LecturesForm == null)
            {
                LecturesForm = new formlecturer();
            }
            LecturesForm.ShowDialog();
        }

        private void assignSubjectsToLectureToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (LecturesSubjectForm == null)
            {
                LecturesSubjectForm = new formlecturersubject();
            }
            LecturesSubjectForm.ShowDialog();
        }

        private void roomsLabsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (RoomForm == null)
            {
                RoomForm = new formroom();
            }
            RoomForm.ShowDialog();
        }

        private void addLabToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (LabsForm == null)
            {
                LabsForm = new formlab();
            }
            LabsForm.ShowDialog();
        }

        private void newSemestersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SemestersForm == null)
            {
                SemestersForm = new formsemester();
            }
            SemestersForm.ShowDialog();
        }

        private void addSemesterSectionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SemesterSectionsForm == null)
            {
                SemesterSectionsForm = new frmSemesterSections();
            }
            SemesterSectionsForm.ShowDialog();
        }

        private void assignSemesterToProgramToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ProgramSemestersForm == null)
            {
                ProgramSemestersForm = new formprogramsemester();
            }
            ProgramSemestersForm.ShowDialog();
        }

        private void assignSubjectToSemesterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ProgramSemesterSubjectForm == null)
            {
                ProgramSemesterSubjectForm = new formprogramsemestersubject();
            }
            ProgramSemesterSubjectForm.ShowDialog();
        }

        private void addDayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DaysForm == null)
            {
                DaysForm = new Formday();
            }
            DaysForm.ShowDialog();
        }

        private void dayTimeSlotToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DayTimeSlotsForm == null)
            {
                DayTimeSlotsForm = new formdaytimeslots1();
            }
            DayTimeSlotsForm.ShowDialog();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            if (AutoGenerateTimeTableForm == null)
            {
                AutoGenerateTimeTableForm = new Frmgeneratetimetable();
            }
            AutoGenerateTimeTableForm.ShowDialog();
        }

        private void printAllTimetableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PrintAllTimeTablesForm == null)
            {
                PrintAllTimeTablesForm = new frmPrintAllSemesterTimeTable();
            }
            PrintAllTimeTablesForm.TopLevel = false;
            panelHeader.Controls.Add(PrintAllTimeTablesForm);
            PrintAllTimeTablesForm.Dock = DockStyle.Fill;
            PrintAllTimeTablesForm.FormBorderStyle = FormBorderStyle.None;
            PrintAllTimeTablesForm.BringToFront();
            PrintAllTimeTablesForm.Show();
        }

        private void printAllTeacherTimetableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PrintAllTeacherTimeTablesForm == null)
            {
                PrintAllTeacherTimeTablesForm = new frmPrintTeacherWiseTimeTable();
            }
            PrintAllTeacherTimeTablesForm.TopLevel = false;
            panelHeader.Controls.Add(PrintAllTeacherTimeTablesForm);
            PrintAllTeacherTimeTablesForm.Dock = DockStyle.Fill;
            PrintAllTeacherTimeTablesForm.FormBorderStyle = FormBorderStyle.None;
            PrintAllTeacherTimeTablesForm.BringToFront();
            PrintAllTeacherTimeTablesForm.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
