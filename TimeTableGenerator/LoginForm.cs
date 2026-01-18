using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using TimeTableGenerator.Forms;

namespace TimeTableGenerator
{
    public partial class LoginForm : Form
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\project\Time Table Generator Desktop\Database\Timetable.mdf;Integrated Security=True;Connect Timeout=30");
        public LoginForm()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            if(username.Text==""||password.Text=="")
            {
                MessageBox.Show("please fill all blank fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    connect.Open();

                    string selectDate = "SELECT *FROM users WHERE username=@username AND password=@password";

                    using (SqlCommand cmd = new SqlCommand(selectDate, connect))
                    {
                        cmd.Parameters.AddWithValue("@username", username.Text.Trim());
                        cmd.Parameters.AddWithValue("@password", password.Text.Trim());
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        if (table.Rows.Count >= 1)
                        {
                            MessageBox.Show("Login Successfully!!!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            HomeForm hform = new HomeForm();
                            hform.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Incorrect username /password", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show("Error Connection Database"+ex,"Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                finally
                {
                    connect.Close();
                }
                
            }
        }

        private void showpass_CheckedChanged(object sender, EventArgs e)
        {
            password.PasswordChar = showpass.Checked ? '\0' : '*';
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
