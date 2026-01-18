
namespace TimeTableGenerator.Forms
{
    partial class Frmgeneratetimetable
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dptStartDate = new System.Windows.Forms.DateTimePicker();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dptEndDate = new System.Windows.Forms.DateTimePicker();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btngenerateTimetbl = new System.Windows.Forms.Button();
            this.ep = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ep)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dptStartDate);
            this.groupBox1.Location = new System.Drawing.Point(72, 31);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(536, 90);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Select Start Date";
            // 
            // dptStartDate
            // 
            this.dptStartDate.CustomFormat = "ddMMMMyyyy";
            this.dptStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dptStartDate.Location = new System.Drawing.Point(23, 40);
            this.dptStartDate.Name = "dptStartDate";
            this.dptStartDate.Size = new System.Drawing.Size(491, 22);
            this.dptStartDate.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dptEndDate);
            this.groupBox2.Location = new System.Drawing.Point(72, 127);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(536, 90);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Select End Date";
            // 
            // dptEndDate
            // 
            this.dptEndDate.CustomFormat = "ddMMMMyyyy";
            this.dptEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dptEndDate.Location = new System.Drawing.Point(23, 39);
            this.dptEndDate.Name = "dptEndDate";
            this.dptEndDate.Size = new System.Drawing.Size(491, 22);
            this.dptEndDate.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Location = new System.Drawing.Point(72, 224);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(536, 24);
            this.panel1.TabIndex = 2;
            // 
            // btngenerateTimetbl
            // 
            this.btngenerateTimetbl.BackColor = System.Drawing.Color.SkyBlue;
            this.btngenerateTimetbl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btngenerateTimetbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btngenerateTimetbl.ForeColor = System.Drawing.Color.Black;
            this.btngenerateTimetbl.Location = new System.Drawing.Point(72, 275);
            this.btngenerateTimetbl.Name = "btngenerateTimetbl";
            this.btngenerateTimetbl.Size = new System.Drawing.Size(536, 85);
            this.btngenerateTimetbl.TabIndex = 3;
            this.btngenerateTimetbl.Text = "Generate Time Table";
            this.btngenerateTimetbl.UseVisualStyleBackColor = false;
            this.btngenerateTimetbl.Click += new System.EventHandler(this.btngenerateTimetbl_Click);
            // 
            // ep
            // 
            this.ep.ContainerControl = this;
            // 
            // Frmgeneratetimetable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(687, 470);
            this.Controls.Add(this.btngenerateTimetbl);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Frmgeneratetimetable";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Generate Timetable";
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ep)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DateTimePicker dptStartDate;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DateTimePicker dptEndDate;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btngenerateTimetbl;
        private System.Windows.Forms.ErrorProvider ep;
    }
}