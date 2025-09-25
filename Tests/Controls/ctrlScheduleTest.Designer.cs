namespace DVLD.Controls
{
    partial class ctrlScheduleTest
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.gbRetakeTestInfo = new System.Windows.Forms.GroupBox();
            this.lblTotalFees = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.lblRTAppID = new System.Windows.Forms.Label();
            this.RTAppID = new System.Windows.Forms.Label();
            this.lblRetakeTestFees = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.lblTrials = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.dtpScheduleDate = new System.Windows.Forms.DateTimePicker();
            this.lblDLClass = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblTestFees = new System.Windows.Forms.Label();
            this.lblDLAppID = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gbScheduleTest = new System.Windows.Forms.GroupBox();
            this.airSeparator2 = new ReaLTaiizor.Controls.AirSeparator();
            this.airSeparator1 = new ReaLTaiizor.Controls.AirSeparator();
            this.lblErrMesage = new System.Windows.Forms.Label();
            this.BlinkTimer = new System.Windows.Forms.Timer(this.components);
            this.gbRetakeTestInfo.SuspendLayout();
            this.gbScheduleTest.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Malgun Gothic", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Maroon;
            this.lblTitle.Location = new System.Drawing.Point(82, 38);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblTitle.Size = new System.Drawing.Size(226, 40);
            this.lblTitle.TabIndex = 48;
            this.lblTitle.Text = "Scheduled Test";
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnSave.Location = new System.Drawing.Point(342, 502);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(85, 35);
            this.btnSave.TabIndex = 63;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // gbRetakeTestInfo
            // 
            this.gbRetakeTestInfo.Controls.Add(this.lblTotalFees);
            this.gbRetakeTestInfo.Controls.Add(this.label18);
            this.gbRetakeTestInfo.Controls.Add(this.lblRTAppID);
            this.gbRetakeTestInfo.Controls.Add(this.RTAppID);
            this.gbRetakeTestInfo.Controls.Add(this.lblRetakeTestFees);
            this.gbRetakeTestInfo.Controls.Add(this.label14);
            this.gbRetakeTestInfo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbRetakeTestInfo.Location = new System.Drawing.Point(3, 372);
            this.gbRetakeTestInfo.Name = "gbRetakeTestInfo";
            this.gbRetakeTestInfo.Size = new System.Drawing.Size(421, 125);
            this.gbRetakeTestInfo.TabIndex = 62;
            this.gbRetakeTestInfo.TabStop = false;
            this.gbRetakeTestInfo.Text = "Retake Test Info";
            // 
            // lblTotalFees
            // 
            this.lblTotalFees.AutoSize = true;
            this.lblTotalFees.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalFees.ForeColor = System.Drawing.Color.Purple;
            this.lblTotalFees.Location = new System.Drawing.Point(332, 35);
            this.lblTotalFees.Name = "lblTotalFees";
            this.lblTotalFees.Size = new System.Drawing.Size(50, 21);
            this.lblTotalFees.TabIndex = 24;
            this.lblTotalFees.Text = "[????]";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(233, 35);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(93, 21);
            this.label18.TabIndex = 23;
            this.label18.Text = "Total Fees :";
            // 
            // lblRTAppID
            // 
            this.lblRTAppID.AutoSize = true;
            this.lblRTAppID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRTAppID.ForeColor = System.Drawing.Color.Purple;
            this.lblRTAppID.Location = new System.Drawing.Point(157, 35);
            this.lblRTAppID.Name = "lblRTAppID";
            this.lblRTAppID.Size = new System.Drawing.Size(50, 21);
            this.lblRTAppID.TabIndex = 22;
            this.lblRTAppID.Text = "[????]";
            // 
            // RTAppID
            // 
            this.RTAppID.AutoSize = true;
            this.RTAppID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RTAppID.Location = new System.Drawing.Point(51, 35);
            this.RTAppID.Name = "RTAppID";
            this.RTAppID.Size = new System.Drawing.Size(100, 21);
            this.RTAppID.TabIndex = 21;
            this.RTAppID.Text = "R.T.App ID  :";
            // 
            // lblRetakeTestFees
            // 
            this.lblRetakeTestFees.AutoSize = true;
            this.lblRetakeTestFees.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRetakeTestFees.ForeColor = System.Drawing.Color.Purple;
            this.lblRetakeTestFees.Location = new System.Drawing.Point(157, 79);
            this.lblRetakeTestFees.Name = "lblRetakeTestFees";
            this.lblRetakeTestFees.Size = new System.Drawing.Size(50, 21);
            this.lblRetakeTestFees.TabIndex = 20;
            this.lblRetakeTestFees.Text = "[????]";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(10, 79);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(141, 21);
            this.label14.TabIndex = 19;
            this.label14.Text = "Retake Test Fees :";
            // 
            // lblTrials
            // 
            this.lblTrials.AutoSize = true;
            this.lblTrials.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTrials.ForeColor = System.Drawing.Color.Purple;
            this.lblTrials.Location = new System.Drawing.Point(172, 325);
            this.lblTrials.Name = "lblTrials";
            this.lblTrials.Size = new System.Drawing.Size(50, 21);
            this.lblTrials.TabIndex = 61;
            this.lblTrials.Text = "[????]";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(116, 325);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(51, 21);
            this.label12.TabIndex = 60;
            this.label12.Text = "Trial :";
            // 
            // dtpScheduleDate
            // 
            this.dtpScheduleDate.CustomFormat = "dd/MM/yyyy";
            this.dtpScheduleDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.dtpScheduleDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpScheduleDate.Location = new System.Drawing.Point(175, 284);
            this.dtpScheduleDate.Name = "dtpScheduleDate";
            this.dtpScheduleDate.Size = new System.Drawing.Size(120, 29);
            this.dtpScheduleDate.TabIndex = 59;
            this.dtpScheduleDate.Value = new System.DateTime(2025, 9, 3, 0, 0, 0, 0);
            // 
            // lblDLClass
            // 
            this.lblDLClass.AutoSize = true;
            this.lblDLClass.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDLClass.ForeColor = System.Drawing.Color.Purple;
            this.lblDLClass.Location = new System.Drawing.Point(176, 170);
            this.lblDLClass.Name = "lblDLClass";
            this.lblDLClass.Size = new System.Drawing.Size(50, 21);
            this.lblDLClass.TabIndex = 58;
            this.lblDLClass.Text = "[????]";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.Purple;
            this.lblName.Location = new System.Drawing.Point(176, 209);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(50, 21);
            this.lblName.TabIndex = 57;
            this.lblName.Text = "[????]";
            // 
            // lblTestFees
            // 
            this.lblTestFees.AutoSize = true;
            this.lblTestFees.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTestFees.ForeColor = System.Drawing.Color.Purple;
            this.lblTestFees.Location = new System.Drawing.Point(176, 248);
            this.lblTestFees.Name = "lblTestFees";
            this.lblTestFees.Size = new System.Drawing.Size(50, 21);
            this.lblTestFees.TabIndex = 56;
            this.lblTestFees.Text = "[????]";
            // 
            // lblDLAppID
            // 
            this.lblDLAppID.AutoSize = true;
            this.lblDLAppID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDLAppID.ForeColor = System.Drawing.Color.Purple;
            this.lblDLAppID.Location = new System.Drawing.Point(176, 131);
            this.lblDLAppID.Name = "lblDLAppID";
            this.lblDLAppID.Size = new System.Drawing.Size(50, 21);
            this.lblDLAppID.TabIndex = 55;
            this.lblDLAppID.Text = "[????]";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(116, 287);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(54, 21);
            this.label6.TabIndex = 54;
            this.label6.Text = "Date :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(87, 170);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(83, 21);
            this.label5.TabIndex = 53;
            this.label5.Text = "D.L Class :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(106, 209);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 21);
            this.label4.TabIndex = 52;
            this.label4.Text = "Name :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(85, 248);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 21);
            this.label3.TabIndex = 51;
            this.label3.Text = "Test Fees :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(15, 131);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(155, 21);
            this.label2.TabIndex = 50;
            this.label2.Text = "D.L Application ID :";
            // 
            // gbScheduleTest
            // 
            this.gbScheduleTest.Controls.Add(this.airSeparator2);
            this.gbScheduleTest.Controls.Add(this.airSeparator1);
            this.gbScheduleTest.Controls.Add(this.lblErrMesage);
            this.gbScheduleTest.Controls.Add(this.lblTitle);
            this.gbScheduleTest.Controls.Add(this.label2);
            this.gbScheduleTest.Controls.Add(this.label3);
            this.gbScheduleTest.Controls.Add(this.lblTrials);
            this.gbScheduleTest.Controls.Add(this.label4);
            this.gbScheduleTest.Controls.Add(this.label12);
            this.gbScheduleTest.Controls.Add(this.label5);
            this.gbScheduleTest.Controls.Add(this.dtpScheduleDate);
            this.gbScheduleTest.Controls.Add(this.label6);
            this.gbScheduleTest.Controls.Add(this.lblDLClass);
            this.gbScheduleTest.Controls.Add(this.lblDLAppID);
            this.gbScheduleTest.Controls.Add(this.lblName);
            this.gbScheduleTest.Controls.Add(this.lblTestFees);
            this.gbScheduleTest.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbScheduleTest.Location = new System.Drawing.Point(3, 4);
            this.gbScheduleTest.Name = "gbScheduleTest";
            this.gbScheduleTest.Size = new System.Drawing.Size(421, 362);
            this.gbScheduleTest.TabIndex = 64;
            this.gbScheduleTest.TabStop = false;
            this.gbScheduleTest.Text = "Test Type";
            // 
            // airSeparator2
            // 
            this.airSeparator2.BackColor = System.Drawing.Color.Olive;
            this.airSeparator2.Colors = new ReaLTaiizor.Util.BloomAir[0];
            this.airSeparator2.Customization = "";
            this.airSeparator2.Font = new System.Drawing.Font("Verdana", 8F);
            this.airSeparator2.Image = null;
            this.airSeparator2.Location = new System.Drawing.Point(38, 80);
            this.airSeparator2.Name = "airSeparator2";
            this.airSeparator2.NoRounding = false;
            this.airSeparator2.Size = new System.Drawing.Size(328, 1);
            this.airSeparator2.TabIndex = 64;
            this.airSeparator2.Text = "airSeparator2";
            this.airSeparator2.Transparent = false;
            // 
            // airSeparator1
            // 
            this.airSeparator1.BackColor = System.Drawing.Color.Olive;
            this.airSeparator1.Colors = new ReaLTaiizor.Util.BloomAir[0];
            this.airSeparator1.Customization = "";
            this.airSeparator1.Font = new System.Drawing.Font("Verdana", 8F);
            this.airSeparator1.Image = null;
            this.airSeparator1.Location = new System.Drawing.Point(39, 41);
            this.airSeparator1.Name = "airSeparator1";
            this.airSeparator1.NoRounding = false;
            this.airSeparator1.Size = new System.Drawing.Size(328, 1);
            this.airSeparator1.TabIndex = 63;
            this.airSeparator1.Text = "airSeparator1";
            this.airSeparator1.Transparent = false;
            // 
            // lblErrMesage
            // 
            this.lblErrMesage.AutoSize = true;
            this.lblErrMesage.Font = new System.Drawing.Font("Monospac821 BT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblErrMesage.ForeColor = System.Drawing.Color.Red;
            this.lblErrMesage.Location = new System.Drawing.Point(88, 86);
            this.lblErrMesage.Name = "lblErrMesage";
            this.lblErrMesage.Size = new System.Drawing.Size(207, 16);
            this.lblErrMesage.TabIndex = 62;
            this.lblErrMesage.Text = "error constraints message";
            // 
            // BlinkTimer
            // 
            this.BlinkTimer.Tick += new System.EventHandler(this.BlinkTimer_Tick);
            // 
            // ctrlScheduleTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.gbScheduleTest);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.gbRetakeTestInfo);
            this.Name = "ctrlScheduleTest";
            this.Size = new System.Drawing.Size(430, 548);
            this.gbRetakeTestInfo.ResumeLayout(false);
            this.gbRetakeTestInfo.PerformLayout();
            this.gbScheduleTest.ResumeLayout(false);
            this.gbScheduleTest.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.GroupBox gbRetakeTestInfo;
        private System.Windows.Forms.Label lblTotalFees;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label lblRTAppID;
        private System.Windows.Forms.Label RTAppID;
        private System.Windows.Forms.Label lblRetakeTestFees;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label lblTrials;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker dtpScheduleDate;
        private System.Windows.Forms.Label lblDLClass;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblTestFees;
        private System.Windows.Forms.Label lblDLAppID;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox gbScheduleTest;
        private System.Windows.Forms.Label lblErrMesage;
        private ReaLTaiizor.Controls.AirSeparator airSeparator1;
        private ReaLTaiizor.Controls.AirSeparator airSeparator2;
        private System.Windows.Forms.Timer BlinkTimer;
    }
}
