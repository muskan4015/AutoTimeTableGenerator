using System.Data;
using System.Windows.Forms;

namespace TimeTableGenerator.SourceCode
{
    public class ComboHelper
    {
        public static void Semesters(ComboBox cmb)
        {
            DataTable dtSemesters = new DataTable();
            dtSemesters.Columns.Add("SemesterID");
            dtSemesters.Columns.Add("SemesterName");
            dtSemesters.Rows.Add("0", "---Select---");
            try
            {
                DataTable dt = DatabaseLayer.Retrive(" select SemesterID,SemesterName from SemesterTable where IsActive=1 ");
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow semester in dt.Rows)
                        {
                            dtSemesters.Rows.Add(semester["SemesterID"], semester["SemesterName"]);
                        }
                    }
                }
                cmb.DataSource = dtSemesters;
                cmb.ValueMember = "SemesterID";
                cmb.DisplayMember = "SemesterName";
            }
            catch
            {
                cmb.DataSource = dtSemesters;
            }
        }
        public static void Programs(ComboBox cmb)
        {
            DataTable dtPrograms = new DataTable();
            dtPrograms.Columns.Add("ProgramID");
            dtPrograms.Columns.Add("Name");
            dtPrograms.Rows.Add("0", "---Select---");
            try
            {
                DataTable dt = DatabaseLayer.Retrive(" select ProgramID,Name from ProgramTable where IsActive=1 ");
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow program in dt.Rows)
                        {
                            dtPrograms.Rows.Add(program["ProgramID"], program["Name"]);
                        }
                    }
                }
                cmb.DataSource = dtPrograms;
                cmb.ValueMember = "ProgramID";
                cmb.DisplayMember = "Name";
            }
            catch
            {
                cmb.DataSource = dtPrograms;
            }
        }
        public static void RoomTypes(ComboBox cmb)
        {
            DataTable dtTypes = new DataTable();
            dtTypes.Columns.Add("RoomTypeID");
            dtTypes.Columns.Add("TypeName");
            dtTypes.Rows.Add("0", "---Select---");
            try
            {
                DataTable dt = DatabaseLayer.Retrive(" select RoomTypeID,TypeName from RoomTypeTable ");
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow type in dt.Rows)
                        {
                            dtTypes.Rows.Add(type["RoomTypeID"], type["TypeName"]);
                        }
                    }
                }
                cmb.DataSource = dtTypes;
                cmb.ValueMember = "RoomTypeID";
                cmb.DisplayMember = "TypeName";
            }
            catch
            {
                cmb.DataSource = dtTypes;
            }
        }
        public static void AllDays(ComboBox cmb)
        {
            DataTable dtlist = new DataTable();
            dtlist.Columns.Add("DayID");
            dtlist.Columns.Add("Name");
            dtlist.Rows.Add("0", "---Select---");
            try
            {
                DataTable dt = DatabaseLayer.Retrive(" select DayID,Name from DayTable where IsActive=1 ");
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow day in dt.Rows)
                        {
                            dtlist.Rows.Add(day["DayID"], day["Name"]);
                        }
                    }
                }
                cmb.DataSource = dtlist;
                cmb.ValueMember = "DayID";
                cmb.DisplayMember = "Name";
            }
            catch
            {
                cmb.DataSource = dtlist;
            }
        }
        public static void TimeslotNumber(ComboBox cmb)
        {
            DataTable dtSemesters = new DataTable();
            dtSemesters.Columns.Add("ID");
            dtSemesters.Columns.Add("Number");
            dtSemesters.Rows.Add("0", "---Select---");
            dtSemesters.Rows.Add("1", "1");
            dtSemesters.Rows.Add("2", "2");
            dtSemesters.Rows.Add("3", "3");
            dtSemesters.Rows.Add("4", "4");
            dtSemesters.Rows.Add("5", "5");
            dtSemesters.Rows.Add("6", "6");
            dtSemesters.Rows.Add("7", "7");
            dtSemesters.Rows.Add("8", "8");
            dtSemesters.Rows.Add("9", "9");
            dtSemesters.Rows.Add("10", "10");
            dtSemesters.Rows.Add("11", "11");
            dtSemesters.Rows.Add("12", "12");
            dtSemesters.Rows.Add("13", "13");
            dtSemesters.Rows.Add("14", "14");
            dtSemesters.Rows.Add("15", "15");
            dtSemesters.Rows.Add("16", "16");
            dtSemesters.Rows.Add("17", "17");
            dtSemesters.Rows.Add("18", "18");
            dtSemesters.Rows.Add("19", "19");
            dtSemesters.Rows.Add("20", "20");
            dtSemesters.Rows.Add("21", "21");
            dtSemesters.Rows.Add("22", "22");
            dtSemesters.Rows.Add("23", "23");
            dtSemesters.Rows.Add("24", "24");
            dtSemesters.Rows.Add("25", "25");
            dtSemesters.Rows.Add("26", "26");
            dtSemesters.Rows.Add("27", "27");
            dtSemesters.Rows.Add("28", "28");
            dtSemesters.Rows.Add("29", "29");
            dtSemesters.Rows.Add("30", "30");
            dtSemesters.Rows.Add("31", "31");
            dtSemesters.Rows.Add("32", "32");
            dtSemesters.Rows.Add("33", "33");
            dtSemesters.Rows.Add("34", "34");
            dtSemesters.Rows.Add("35", "35");
            dtSemesters.Rows.Add("36", "36");
            dtSemesters.Rows.Add("37", "37");
            dtSemesters.Rows.Add("38", "38");
            dtSemesters.Rows.Add("39", "39");
            dtSemesters.Rows.Add("40", "40");
            cmb.DataSource = dtSemesters;
            cmb.ValueMember = "ID";
            cmb.DisplayMember = "Number";
        }
        public static void AllTeachers(ComboBox cmb)
        {
            DataTable dtSemesters = new DataTable();
            dtSemesters.Columns.Add("LecturerID");
            dtSemesters.Columns.Add("FullName");
            dtSemesters.Rows.Add("0", "---Select---");
            try
            {
                DataTable dt = DatabaseLayer.Retrive(" select LecturerID,FullName from LectureTable where IsActive=1 ");
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow semester in dt.Rows)
                        {
                            dtSemesters.Rows.Add(semester["LecturerID"], semester["FullName"]);
                        }
                    }
                }
                cmb.DataSource = dtSemesters;
                cmb.ValueMember = "LecturerID";
                cmb.DisplayMember = "FullName";
            }
            catch
            {
                cmb.DataSource = dtSemesters;
            }
        }
        public static void Allsubject(ComboBox cmb)
        {
            DataTable dtSemesters = new DataTable();
            dtSemesters.Columns.Add("CourseID");
            dtSemesters.Columns.Add("Title");
            dtSemesters.Rows.Add("0", "---Select---");
            try
            {
                DataTable dt = DatabaseLayer.Retrive(" select CourseID,Title from CourseTable where IsActive=1 ");
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow semester in dt.Rows)
                        {
                            dtSemesters.Rows.Add(semester["CourseID"], semester["Title"]);
                        }
                    }
                }
                cmb.DataSource = dtSemesters;
                cmb.ValueMember = "CourseID";
                cmb.DisplayMember = "Title";
            }
            catch
            {
                cmb.DataSource = dtSemesters;
            }
        }
        public static void AllProgramSemesters(ComboBox cmb)
        {
            DataTable dtSemesters = new DataTable();
            dtSemesters.Columns.Add("ProgramSemesterID");
            dtSemesters.Columns.Add("Title");
            dtSemesters.Rows.Add("0", "---Select---");
            try
            {
                DataTable dt = DatabaseLayer.Retrive(" select ProgramSemesterID,Title from v_ProgramSemesterIsActiveList where ProgramSemesterIsActive=1 ");
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow semester in dt.Rows)
                        {
                            dtSemesters.Rows.Add(semester["ProgramSemesterID"], semester["Title"]);
                        }
                    }
                }
                cmb.DataSource = dtSemesters;
                cmb.ValueMember = "ProgramSemesterID";
                cmb.DisplayMember = "Title";
            }
            catch
            {
                cmb.DataSource = dtSemesters;
            }
        }
        public static void AllTeacherSubject(ComboBox cmb)
        {
            DataTable dtSemesters = new DataTable();
            dtSemesters.Columns.Add("LectureSubjectID");
            dtSemesters.Columns.Add("SubjectTitle");
            dtSemesters.Rows.Add("0", "---Select---");
            try
            {
                DataTable dt = DatabaseLayer.Retrive(" select LectureSubjectID,SubjectTitle from V_AllSubjectTeachers where IsActive=1 ");
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow semester in dt.Rows)
                        {
                            dtSemesters.Rows.Add(semester["LectureSubjectID"], semester["SubjectTitle"]);
                        }
                    }
                }
                cmb.DataSource = dtSemesters;
                cmb.ValueMember = "LectureSubjectID";
                cmb.DisplayMember = "SubjectTitle";
            }
            catch
            {
                cmb.DataSource = dtSemesters;
            }
        }
        public static void session(ComboBox cmb)
        {
            DataTable dtSession = new DataTable();
            dtSession.Columns.Add("SessionID");
            dtSession.Columns.Add("Title");
            dtSession.Rows.Add("0", "---Select---");
            try
            {
                DataTable dt = DatabaseLayer.Retrive(" select SessionID,Title from SessionTable where IsActive=1 ");
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow Session in dt.Rows)
                        {
                            dtSession.Rows.Add(Session["SessionID"], Session["Title"]);
                        }
                    }
                }
                cmb.DataSource = dtSession;
                cmb.ValueMember = "SessionID";
                cmb.DisplayMember = "Title";
            }
            catch
            {
                cmb.DataSource = dtSession;
            }
        }
    }
}
