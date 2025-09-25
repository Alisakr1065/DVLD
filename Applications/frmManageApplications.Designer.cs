namespace DVLD.Applications
{
    partial class frmManageApplications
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageApplications));
            this.metroTabControl1 = new ReaLTaiizor.Controls.MetroTabControl();
            this.LDLApplicationPage = new ReaLTaiizor.Child.Metro.MetroTabPage();
            this.lblRecords_Count = new System.Windows.Forms.Label();
            this.tbFilter = new System.Windows.Forms.TextBox();
            this.ddd = new ReaLTaiizor.Controls.FoxLabel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnAddNewLocalLicense = new ReaLTaiizor.Controls.ParrotButton();
            this.foxLabel1 = new ReaLTaiizor.Controls.FoxLabel();
            this.cbFilters = new ReaLTaiizor.Controls.DungeonComboBox();
            this.dgvLDLApplications = new System.Windows.Forms.DataGridView();
            this.cmsLocalLicense = new ReaLTaiizor.Controls.CrownContextMenuStrip();
            this.ShowApplicationDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.Separator1 = new System.Windows.Forms.ToolStripSeparator();
            this.Update = new System.Windows.Forms.ToolStripMenuItem();
            this.Delete = new System.Windows.Forms.ToolStripMenuItem();
            this.Separator2 = new System.Windows.Forms.ToolStripSeparator();
            this.Cancel = new System.Windows.Forms.ToolStripMenuItem();
            this.Separator3 = new System.Windows.Forms.ToolStripSeparator();
            this.ScheduleTestsMenue = new System.Windows.Forms.ToolStripMenuItem();
            this.VisionTestMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.WrittenTestMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.PracticalTestMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Separator4 = new System.Windows.Forms.ToolStripSeparator();
            this.IssueLicenseFirstTime = new System.Windows.Forms.ToolStripMenuItem();
            this.ShowLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.LicenseHistory = new System.Windows.Forms.ToolStripMenuItem();
            this.IDLApplicationPage = new ReaLTaiizor.Child.Metro.MetroTabPage();
            this.lblIntLicRecordsCount = new ReaLTaiizor.Controls.FoxLabel();
            this.foxLabel4 = new ReaLTaiizor.Controls.FoxLabel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnAddNewInternationalLicense = new ReaLTaiizor.Controls.ParrotButton();
            this.foxLabel2 = new ReaLTaiizor.Controls.FoxLabel();
            this.cbINTAppFilter = new ReaLTaiizor.Controls.DungeonComboBox();
            this.dgvInternationalLicenses = new System.Windows.Forms.DataGridView();
            this.cmsInternationalLicense = new ReaLTaiizor.Controls.CrownContextMenuStrip();
            this.showPersonDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showPersonToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tbINTAppFilter = new System.Windows.Forms.TextBox();
            this.metroTabControl1.SuspendLayout();
            this.LDLApplicationPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLDLApplications)).BeginInit();
            this.cmsLocalLicense.SuspendLayout();
            this.IDLApplicationPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternationalLicenses)).BeginInit();
            this.cmsInternationalLicense.SuspendLayout();
            this.SuspendLayout();
            // 
            // metroTabControl1
            // 
            this.metroTabControl1.AnimateEasingType = ReaLTaiizor.Enum.Metro.EasingType.QuadOut;
            this.metroTabControl1.AnimateTime = 200;
            this.metroTabControl1.BackgroundColor = System.Drawing.Color.White;
            this.metroTabControl1.Controls.Add(this.LDLApplicationPage);
            this.metroTabControl1.Controls.Add(this.IDLApplicationPage);
            this.metroTabControl1.ControlsVisible = true;
            this.metroTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.metroTabControl1.IsDerivedStyle = true;
            this.metroTabControl1.ItemSize = new System.Drawing.Size(100, 38);
            this.metroTabControl1.Location = new System.Drawing.Point(0, 0);
            this.metroTabControl1.MCursor = System.Windows.Forms.Cursors.Hand;
            this.metroTabControl1.Name = "metroTabControl1";
            this.metroTabControl1.SelectedIndex = 1;
            this.metroTabControl1.SelectedTextColor = System.Drawing.Color.White;
            this.metroTabControl1.Size = new System.Drawing.Size(1000, 550);
            this.metroTabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.metroTabControl1.Speed = 100;
            this.metroTabControl1.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            this.metroTabControl1.StyleManager = null;
            this.metroTabControl1.TabIndex = 2;
            this.metroTabControl1.ThemeAuthor = "Taiizor";
            this.metroTabControl1.ThemeName = "MetroLight";
            this.metroTabControl1.UnselectedTextColor = System.Drawing.Color.Gray;
            this.metroTabControl1.UseAnimation = false;
            // 
            // LDLApplicationPage
            // 
            this.LDLApplicationPage.BaseColor = System.Drawing.Color.White;
            this.LDLApplicationPage.Controls.Add(this.lblRecords_Count);
            this.LDLApplicationPage.Controls.Add(this.tbFilter);
            this.LDLApplicationPage.Controls.Add(this.ddd);
            this.LDLApplicationPage.Controls.Add(this.pictureBox1);
            this.LDLApplicationPage.Controls.Add(this.btnAddNewLocalLicense);
            this.LDLApplicationPage.Controls.Add(this.foxLabel1);
            this.LDLApplicationPage.Controls.Add(this.cbFilters);
            this.LDLApplicationPage.Controls.Add(this.dgvLDLApplications);
            this.LDLApplicationPage.Font = null;
            this.LDLApplicationPage.ImageIndex = 0;
            this.LDLApplicationPage.ImageKey = null;
            this.LDLApplicationPage.IsDerivedStyle = true;
            this.LDLApplicationPage.Location = new System.Drawing.Point(4, 42);
            this.LDLApplicationPage.Name = "LDLApplicationPage";
            this.LDLApplicationPage.Size = new System.Drawing.Size(992, 504);
            this.LDLApplicationPage.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            this.LDLApplicationPage.StyleManager = null;
            this.LDLApplicationPage.TabIndex = 0;
            this.LDLApplicationPage.Text = "Local Driving License Application";
            this.LDLApplicationPage.ThemeAuthor = "Taiizor";
            this.LDLApplicationPage.ThemeName = "MetroLight";
            this.LDLApplicationPage.ToolTipText = null;
            this.LDLApplicationPage.Click += new System.EventHandler(this.LDLApplicationPage_Click);
            // 
            // lblRecords_Count
            // 
            this.lblRecords_Count.AutoSize = true;
            this.lblRecords_Count.BackColor = System.Drawing.Color.Transparent;
            this.lblRecords_Count.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblRecords_Count.ForeColor = System.Drawing.Color.Magenta;
            this.lblRecords_Count.Location = new System.Drawing.Point(104, 409);
            this.lblRecords_Count.Name = "lblRecords_Count";
            this.lblRecords_Count.Size = new System.Drawing.Size(22, 25);
            this.lblRecords_Count.TabIndex = 13;
            this.lblRecords_Count.Text = "0";
            // 
            // tbFilter
            // 
            this.tbFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(237)))), ((int)(((byte)(236)))));
            this.tbFilter.Location = new System.Drawing.Point(365, 185);
            this.tbFilter.Name = "tbFilter";
            this.tbFilter.Size = new System.Drawing.Size(142, 23);
            this.tbFilter.TabIndex = 12;
            this.tbFilter.TextChanged += new System.EventHandler(this.tbFilter_TextChanged);
            // 
            // ddd
            // 
            this.ddd.BackColor = System.Drawing.Color.Transparent;
            this.ddd.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.ddd.ForeColor = System.Drawing.Color.Maroon;
            this.ddd.Location = new System.Drawing.Point(8, 409);
            this.ddd.Name = "ddd";
            this.ddd.Size = new System.Drawing.Size(93, 26);
            this.ddd.TabIndex = 10;
            this.ddd.Text = "#Records :";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(380, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(200, 143);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // btnAddNewLocalLicense
            // 
            this.btnAddNewLocalLicense.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAddNewLocalLicense.ButtonImage = ((System.Drawing.Image)(resources.GetObject("btnAddNewLocalLicense.ButtonImage")));
            this.btnAddNewLocalLicense.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.Material;
            this.btnAddNewLocalLicense.ButtonText = "";
            this.btnAddNewLocalLicense.ClickBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(195)))), ((int)(((byte)(195)))), ((int)(((byte)(195)))));
            this.btnAddNewLocalLicense.ClickTextColor = System.Drawing.Color.DodgerBlue;
            this.btnAddNewLocalLicense.CornerRadius = 5;
            this.btnAddNewLocalLicense.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddNewLocalLicense.Horizontal_Alignment = System.Drawing.StringAlignment.Center;
            this.btnAddNewLocalLicense.HoverBackgroundColor = System.Drawing.Color.Transparent;
            this.btnAddNewLocalLicense.HoverTextColor = System.Drawing.Color.DodgerBlue;
            this.btnAddNewLocalLicense.ImagePosition = ReaLTaiizor.Controls.ParrotButton.ImgPosition.Left;
            this.btnAddNewLocalLicense.Location = new System.Drawing.Point(942, 167);
            this.btnAddNewLocalLicense.Name = "btnAddNewLocalLicense";
            this.btnAddNewLocalLicense.Size = new System.Drawing.Size(42, 41);
            this.btnAddNewLocalLicense.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.btnAddNewLocalLicense.TabIndex = 8;
            this.btnAddNewLocalLicense.TextColor = System.Drawing.Color.DodgerBlue;
            this.btnAddNewLocalLicense.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            this.btnAddNewLocalLicense.Vertical_Alignment = System.Drawing.StringAlignment.Center;
            this.btnAddNewLocalLicense.Click += new System.EventHandler(this.btnAddNew_Click);
            // 
            // foxLabel1
            // 
            this.foxLabel1.BackColor = System.Drawing.Color.Transparent;
            this.foxLabel1.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.foxLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(88)))), ((int)(((byte)(100)))));
            this.foxLabel1.Location = new System.Drawing.Point(8, 186);
            this.foxLabel1.Name = "foxLabel1";
            this.foxLabel1.Size = new System.Drawing.Size(83, 26);
            this.foxLabel1.TabIndex = 5;
            this.foxLabel1.Text = "Filter By:";
            // 
            // cbFilters
            // 
            this.cbFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.cbFilters.ColorA = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(132)))), ((int)(((byte)(85)))));
            this.cbFilters.ColorB = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(108)))), ((int)(((byte)(57)))));
            this.cbFilters.ColorC = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(241)))), ((int)(((byte)(240)))));
            this.cbFilters.ColorD = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.cbFilters.ColorE = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(237)))), ((int)(((byte)(236)))));
            this.cbFilters.ColorF = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.cbFilters.ColorG = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(119)))), ((int)(((byte)(118)))));
            this.cbFilters.ColorH = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(222)))), ((int)(((byte)(220)))));
            this.cbFilters.ColorI = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.cbFilters.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbFilters.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbFilters.DropDownHeight = 100;
            this.cbFilters.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilters.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFilters.ForeColor = System.Drawing.Color.Black;
            this.cbFilters.FormattingEnabled = true;
            this.cbFilters.HoverSelectionColor = System.Drawing.Color.Empty;
            this.cbFilters.IntegralHeight = false;
            this.cbFilters.ItemHeight = 20;
            this.cbFilters.Location = new System.Drawing.Point(95, 183);
            this.cbFilters.Name = "cbFilters";
            this.cbFilters.Size = new System.Drawing.Size(244, 26);
            this.cbFilters.StartIndex = 1;
            this.cbFilters.TabIndex = 2;
            this.cbFilters.SelectedIndexChanged += new System.EventHandler(this.cbFilters_SelectedIndexChanged_1);
            // 
            // dgvLDLApplications
            // 
            this.dgvLDLApplications.AllowUserToAddRows = false;
            this.dgvLDLApplications.AllowUserToDeleteRows = false;
            this.dgvLDLApplications.AllowUserToOrderColumns = true;
            this.dgvLDLApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLDLApplications.ContextMenuStrip = this.cmsLocalLicense;
            this.dgvLDLApplications.Location = new System.Drawing.Point(8, 216);
            this.dgvLDLApplications.Name = "dgvLDLApplications";
            this.dgvLDLApplications.ReadOnly = true;
            this.dgvLDLApplications.Size = new System.Drawing.Size(976, 184);
            this.dgvLDLApplications.TabIndex = 0;
            // 
            // cmsLocalLicense
            // 
            this.cmsLocalLicense.BackColor = System.Drawing.Color.White;
            this.cmsLocalLicense.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.cmsLocalLicense.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ShowApplicationDetails,
            this.Separator1,
            this.Update,
            this.Delete,
            this.Separator2,
            this.Cancel,
            this.Separator3,
            this.ScheduleTestsMenue,
            this.Separator4,
            this.IssueLicenseFirstTime,
            this.ShowLicense,
            this.LicenseHistory});
            this.cmsLocalLicense.Name = "cms";
            this.cmsLocalLicense.Size = new System.Drawing.Size(243, 208);
            this.cmsLocalLicense.Opening += new System.ComponentModel.CancelEventHandler(this.cms_Opening);
            // 
            // ShowApplicationDetails
            // 
            this.ShowApplicationDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.ShowApplicationDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.ShowApplicationDetails.Name = "ShowApplicationDetails";
            this.ShowApplicationDetails.Size = new System.Drawing.Size(242, 22);
            this.ShowApplicationDetails.Text = "Show Application Details";
            this.ShowApplicationDetails.Click += new System.EventHandler(this.ApplicationDetailstoolStripMenuItem1_Click);
            // 
            // Separator1
            // 
            this.Separator1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.Separator1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.Separator1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.Separator1.Name = "Separator1";
            this.Separator1.Size = new System.Drawing.Size(239, 6);
            // 
            // Update
            // 
            this.Update.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.Update.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.Update.Name = "Update";
            this.Update.Size = new System.Drawing.Size(242, 22);
            this.Update.Text = "Update";
            this.Update.Click += new System.EventHandler(this.updateToolStripMenuItem_Click);
            // 
            // Delete
            // 
            this.Delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.Delete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(242, 22);
            this.Delete.Text = "Delete";
            this.Delete.Click += new System.EventHandler(this.DeletetoolStripMenuItem1_Click);
            // 
            // Separator2
            // 
            this.Separator2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.Separator2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.Separator2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.Separator2.Name = "Separator2";
            this.Separator2.Size = new System.Drawing.Size(239, 6);
            // 
            // Cancel
            // 
            this.Cancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.Cancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.Cancel.Name = "Cancel";
            this.Cancel.Size = new System.Drawing.Size(242, 22);
            this.Cancel.Text = "Cancel";
            this.Cancel.Click += new System.EventHandler(this.cancelToolStripMenuItem_Click);
            // 
            // Separator3
            // 
            this.Separator3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.Separator3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.Separator3.Margin = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.Separator3.Name = "Separator3";
            this.Separator3.Size = new System.Drawing.Size(239, 6);
            // 
            // ScheduleTestsMenue
            // 
            this.ScheduleTestsMenue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.ScheduleTestsMenue.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.VisionTestMenuItem,
            this.WrittenTestMenuItem,
            this.PracticalTestMenuItem});
            this.ScheduleTestsMenue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.ScheduleTestsMenue.Name = "ScheduleTestsMenue";
            this.ScheduleTestsMenue.Size = new System.Drawing.Size(242, 22);
            this.ScheduleTestsMenue.Text = "Schedule Tests";
            // 
            // VisionTestMenuItem
            // 
            this.VisionTestMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.VisionTestMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.VisionTestMenuItem.Name = "VisionTestMenuItem";
            this.VisionTestMenuItem.Size = new System.Drawing.Size(201, 22);
            this.VisionTestMenuItem.Text = "Vision Test";
            this.VisionTestMenuItem.Click += new System.EventHandler(this.visionTestToolStripMenuItem_Click);
            // 
            // WrittenTestMenuItem
            // 
            this.WrittenTestMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.WrittenTestMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.WrittenTestMenuItem.Name = "WrittenTestMenuItem";
            this.WrittenTestMenuItem.Size = new System.Drawing.Size(201, 22);
            this.WrittenTestMenuItem.Text = "Writen (Theoretical) Test";
            this.WrittenTestMenuItem.Click += new System.EventHandler(this.writeToolStripMenuItem_Click);
            // 
            // PracticalTestMenuItem
            // 
            this.PracticalTestMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.PracticalTestMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.PracticalTestMenuItem.Name = "PracticalTestMenuItem";
            this.PracticalTestMenuItem.Size = new System.Drawing.Size(201, 22);
            this.PracticalTestMenuItem.Text = "Practical (Street) Test";
            this.PracticalTestMenuItem.Click += new System.EventHandler(this.streetTestToolStripMenuItem_Click);
            // 
            // Separator4
            // 
            this.Separator4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.Separator4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.Separator4.Margin = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.Separator4.Name = "Separator4";
            this.Separator4.Size = new System.Drawing.Size(239, 6);
            // 
            // IssueLicenseFirstTime
            // 
            this.IssueLicenseFirstTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.IssueLicenseFirstTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.IssueLicenseFirstTime.Name = "IssueLicenseFirstTime";
            this.IssueLicenseFirstTime.Size = new System.Drawing.Size(242, 22);
            this.IssueLicenseFirstTime.Text = "Issue Driving license (First Time)";
            this.IssueLicenseFirstTime.Click += new System.EventHandler(this.issueLicenseFirstTimeToolStripMenuItem_Click);
            // 
            // ShowLicense
            // 
            this.ShowLicense.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.ShowLicense.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.ShowLicense.Name = "ShowLicense";
            this.ShowLicense.Size = new System.Drawing.Size(242, 22);
            this.ShowLicense.Text = "Show License";
            this.ShowLicense.Click += new System.EventHandler(this.showLicensToolStripMenuItem_Click);
            // 
            // LicenseHistory
            // 
            this.LicenseHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.LicenseHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.LicenseHistory.Name = "LicenseHistory";
            this.LicenseHistory.Size = new System.Drawing.Size(242, 22);
            this.LicenseHistory.Text = "Show Person license history";
            this.LicenseHistory.Click += new System.EventHandler(this.licenseHistoryToolStripMenuItem_Click);
            // 
            // IDLApplicationPage
            // 
            this.IDLApplicationPage.BaseColor = System.Drawing.Color.White;
            this.IDLApplicationPage.Controls.Add(this.tbINTAppFilter);
            this.IDLApplicationPage.Controls.Add(this.lblIntLicRecordsCount);
            this.IDLApplicationPage.Controls.Add(this.foxLabel4);
            this.IDLApplicationPage.Controls.Add(this.pictureBox2);
            this.IDLApplicationPage.Controls.Add(this.btnAddNewInternationalLicense);
            this.IDLApplicationPage.Controls.Add(this.foxLabel2);
            this.IDLApplicationPage.Controls.Add(this.cbINTAppFilter);
            this.IDLApplicationPage.Controls.Add(this.dgvInternationalLicenses);
            this.IDLApplicationPage.Font = null;
            this.IDLApplicationPage.ImageIndex = 0;
            this.IDLApplicationPage.ImageKey = null;
            this.IDLApplicationPage.IsDerivedStyle = true;
            this.IDLApplicationPage.Location = new System.Drawing.Point(4, 42);
            this.IDLApplicationPage.Name = "IDLApplicationPage";
            this.IDLApplicationPage.Size = new System.Drawing.Size(992, 504);
            this.IDLApplicationPage.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            this.IDLApplicationPage.StyleManager = null;
            this.IDLApplicationPage.TabIndex = 1;
            this.IDLApplicationPage.Text = "International Driving License Application";
            this.IDLApplicationPage.ThemeAuthor = "Taiizor";
            this.IDLApplicationPage.ThemeName = "MetroLight";
            this.IDLApplicationPage.ToolTipText = null;
            // 
            // lblIntLicRecordsCount
            // 
            this.lblIntLicRecordsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblIntLicRecordsCount.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblIntLicRecordsCount.ForeColor = System.Drawing.Color.Magenta;
            this.lblIntLicRecordsCount.Location = new System.Drawing.Point(108, 408);
            this.lblIntLicRecordsCount.Name = "lblIntLicRecordsCount";
            this.lblIntLicRecordsCount.Size = new System.Drawing.Size(32, 26);
            this.lblIntLicRecordsCount.TabIndex = 17;
            this.lblIntLicRecordsCount.Text = "0";
            // 
            // foxLabel4
            // 
            this.foxLabel4.BackColor = System.Drawing.Color.Transparent;
            this.foxLabel4.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.foxLabel4.ForeColor = System.Drawing.Color.Maroon;
            this.foxLabel4.Location = new System.Drawing.Point(9, 408);
            this.foxLabel4.Name = "foxLabel4";
            this.foxLabel4.Size = new System.Drawing.Size(93, 26);
            this.foxLabel4.TabIndex = 16;
            this.foxLabel4.Text = "#Records :";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(404, 2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(200, 143);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 15;
            this.pictureBox2.TabStop = false;
            // 
            // btnAddNewInternationalLicense
            // 
            this.btnAddNewInternationalLicense.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAddNewInternationalLicense.ButtonImage = ((System.Drawing.Image)(resources.GetObject("btnAddNewInternationalLicense.ButtonImage")));
            this.btnAddNewInternationalLicense.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.Material;
            this.btnAddNewInternationalLicense.ButtonText = "";
            this.btnAddNewInternationalLicense.ClickBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(195)))), ((int)(((byte)(195)))), ((int)(((byte)(195)))));
            this.btnAddNewInternationalLicense.ClickTextColor = System.Drawing.Color.DodgerBlue;
            this.btnAddNewInternationalLicense.CornerRadius = 5;
            this.btnAddNewInternationalLicense.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddNewInternationalLicense.Horizontal_Alignment = System.Drawing.StringAlignment.Center;
            this.btnAddNewInternationalLicense.HoverBackgroundColor = System.Drawing.Color.Transparent;
            this.btnAddNewInternationalLicense.HoverTextColor = System.Drawing.Color.DodgerBlue;
            this.btnAddNewInternationalLicense.ImagePosition = ReaLTaiizor.Controls.ParrotButton.ImgPosition.Left;
            this.btnAddNewInternationalLicense.Location = new System.Drawing.Point(942, 163);
            this.btnAddNewInternationalLicense.Name = "btnAddNewInternationalLicense";
            this.btnAddNewInternationalLicense.Size = new System.Drawing.Size(42, 41);
            this.btnAddNewInternationalLicense.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.btnAddNewInternationalLicense.TabIndex = 14;
            this.btnAddNewInternationalLicense.TextColor = System.Drawing.Color.DodgerBlue;
            this.btnAddNewInternationalLicense.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            this.btnAddNewInternationalLicense.Vertical_Alignment = System.Drawing.StringAlignment.Center;
            this.btnAddNewInternationalLicense.Click += new System.EventHandler(this.btnAddNewInternationalLicense_Click);
            // 
            // foxLabel2
            // 
            this.foxLabel2.BackColor = System.Drawing.Color.Transparent;
            this.foxLabel2.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.foxLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(88)))), ((int)(((byte)(100)))));
            this.foxLabel2.Location = new System.Drawing.Point(8, 185);
            this.foxLabel2.Name = "foxLabel2";
            this.foxLabel2.Size = new System.Drawing.Size(83, 26);
            this.foxLabel2.TabIndex = 12;
            this.foxLabel2.Text = "Filter By:";
            // 
            // cbINTAppFilter
            // 
            this.cbINTAppFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.cbINTAppFilter.ColorA = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(132)))), ((int)(((byte)(85)))));
            this.cbINTAppFilter.ColorB = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(108)))), ((int)(((byte)(57)))));
            this.cbINTAppFilter.ColorC = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(241)))), ((int)(((byte)(240)))));
            this.cbINTAppFilter.ColorD = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.cbINTAppFilter.ColorE = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(237)))), ((int)(((byte)(236)))));
            this.cbINTAppFilter.ColorF = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.cbINTAppFilter.ColorG = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(119)))), ((int)(((byte)(118)))));
            this.cbINTAppFilter.ColorH = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(222)))), ((int)(((byte)(220)))));
            this.cbINTAppFilter.ColorI = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.cbINTAppFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbINTAppFilter.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbINTAppFilter.DropDownHeight = 100;
            this.cbINTAppFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbINTAppFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbINTAppFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(97)))));
            this.cbINTAppFilter.FormattingEnabled = true;
            this.cbINTAppFilter.HoverSelectionColor = System.Drawing.Color.Empty;
            this.cbINTAppFilter.IntegralHeight = false;
            this.cbINTAppFilter.ItemHeight = 20;
            this.cbINTAppFilter.Location = new System.Drawing.Point(95, 185);
            this.cbINTAppFilter.Name = "cbINTAppFilter";
            this.cbINTAppFilter.Size = new System.Drawing.Size(196, 26);
            this.cbINTAppFilter.StartIndex = 0;
            this.cbINTAppFilter.TabIndex = 11;
            this.cbINTAppFilter.SelectedIndexChanged += new System.EventHandler(this.cbINTAppFilter_SelectedIndexChanged);
            // 
            // dgvInternationalLicenses
            // 
            this.dgvInternationalLicenses.AllowUserToAddRows = false;
            this.dgvInternationalLicenses.AllowUserToDeleteRows = false;
            this.dgvInternationalLicenses.AllowUserToOrderColumns = true;
            this.dgvInternationalLicenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInternationalLicenses.ContextMenuStrip = this.cmsInternationalLicense;
            this.dgvInternationalLicenses.Location = new System.Drawing.Point(8, 216);
            this.dgvInternationalLicenses.Name = "dgvInternationalLicenses";
            this.dgvInternationalLicenses.ReadOnly = true;
            this.dgvInternationalLicenses.Size = new System.Drawing.Size(976, 184);
            this.dgvInternationalLicenses.TabIndex = 10;
            // 
            // cmsInternationalLicense
            // 
            this.cmsInternationalLicense.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.cmsInternationalLicense.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.cmsInternationalLicense.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showPersonDetailsToolStripMenuItem,
            this.showLToolStripMenuItem,
            this.showPersonToolStripMenuItem});
            this.cmsInternationalLicense.Name = "cmsInternationalLicense";
            this.cmsInternationalLicense.Size = new System.Drawing.Size(226, 70);
            // 
            // showPersonDetailsToolStripMenuItem
            // 
            this.showPersonDetailsToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.showPersonDetailsToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.showPersonDetailsToolStripMenuItem.Name = "showPersonDetailsToolStripMenuItem";
            this.showPersonDetailsToolStripMenuItem.Size = new System.Drawing.Size(225, 22);
            this.showPersonDetailsToolStripMenuItem.Text = "Show Person Details";
            this.showPersonDetailsToolStripMenuItem.Click += new System.EventHandler(this.showPersonDetailsToolStripMenuItem_Click);
            // 
            // showLToolStripMenuItem
            // 
            this.showLToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.showLToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.showLToolStripMenuItem.Name = "showLToolStripMenuItem";
            this.showLToolStripMenuItem.Size = new System.Drawing.Size(225, 22);
            this.showLToolStripMenuItem.Text = "Show License Details";
            this.showLToolStripMenuItem.Click += new System.EventHandler(this.showLToolStripMenuItem_Click);
            // 
            // showPersonToolStripMenuItem
            // 
            this.showPersonToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.showPersonToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.showPersonToolStripMenuItem.Name = "showPersonToolStripMenuItem";
            this.showPersonToolStripMenuItem.Size = new System.Drawing.Size(225, 22);
            this.showPersonToolStripMenuItem.Text = "Show Person License History";
            this.showPersonToolStripMenuItem.Click += new System.EventHandler(this.showPersonToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(65)))));
            this.toolStripSeparator1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.toolStripSeparator1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(202, 6);
            // 
            // tbINTAppFilter
            // 
            this.tbINTAppFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(237)))), ((int)(((byte)(236)))));
            this.tbINTAppFilter.Location = new System.Drawing.Point(339, 186);
            this.tbINTAppFilter.Name = "tbINTAppFilter";
            this.tbINTAppFilter.Size = new System.Drawing.Size(142, 23);
            this.tbINTAppFilter.TabIndex = 18;
            this.tbINTAppFilter.TextChanged += new System.EventHandler(this.tbINTAppFilter_TextChanged);
            this.tbINTAppFilter.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbINTAppFilter_KeyPress);
            // 
            // frmManageApplications
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 550);
            this.Controls.Add(this.metroTabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmManageApplications";
            this.ShowIcon = false;
            this.Text = "frmManageApplications";
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.Load += new System.EventHandler(this.frmManageApplications_Load);
            this.metroTabControl1.ResumeLayout(false);
            this.LDLApplicationPage.ResumeLayout(false);
            this.LDLApplicationPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLDLApplications)).EndInit();
            this.cmsLocalLicense.ResumeLayout(false);
            this.IDLApplicationPage.ResumeLayout(false);
            this.IDLApplicationPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternationalLicenses)).EndInit();
            this.cmsInternationalLicense.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private ReaLTaiizor.Controls.MetroTabControl metroTabControl1;
        private ReaLTaiizor.Child.Metro.MetroTabPage LDLApplicationPage;
        private ReaLTaiizor.Child.Metro.MetroTabPage IDLApplicationPage;
        private System.Windows.Forms.DataGridView dgvLDLApplications;
        private ReaLTaiizor.Controls.DungeonComboBox cbFilters;
        private ReaLTaiizor.Controls.FoxLabel foxLabel1;
        private ReaLTaiizor.Controls.ParrotButton btnAddNewLocalLicense;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private ReaLTaiizor.Controls.ParrotButton btnAddNewInternationalLicense;
        private ReaLTaiizor.Controls.FoxLabel foxLabel2;
        private ReaLTaiizor.Controls.DungeonComboBox cbINTAppFilter;
        private System.Windows.Forms.DataGridView dgvInternationalLicenses;
        private ReaLTaiizor.Controls.FoxLabel ddd;
        private ReaLTaiizor.Controls.FoxLabel lblIntLicRecordsCount;
        private ReaLTaiizor.Controls.FoxLabel foxLabel4;
        private System.Windows.Forms.TextBox tbFilter;
        private System.Windows.Forms.Label lblRecords_Count;
        private ReaLTaiizor.Controls.CrownContextMenuStrip cmsLocalLicense;
        private System.Windows.Forms.ToolStripMenuItem Cancel;
        private System.Windows.Forms.ToolStripMenuItem Update;
        private System.Windows.Forms.ToolStripMenuItem Delete;
        private System.Windows.Forms.ToolStripMenuItem ShowApplicationDetails;
        private System.Windows.Forms.ToolStripSeparator Separator1;
        private System.Windows.Forms.ToolStripSeparator Separator2;
        private System.Windows.Forms.ToolStripMenuItem ScheduleTestsMenue;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator Separator3;
        private System.Windows.Forms.ToolStripMenuItem ShowLicense;
        private System.Windows.Forms.ToolStripMenuItem LicenseHistory;
        private System.Windows.Forms.ToolStripSeparator Separator4;
        private System.Windows.Forms.ToolStripMenuItem VisionTestMenuItem;
        private System.Windows.Forms.ToolStripMenuItem WrittenTestMenuItem;
        private System.Windows.Forms.ToolStripMenuItem PracticalTestMenuItem;
        private System.Windows.Forms.ToolStripMenuItem IssueLicenseFirstTime;
        private ReaLTaiizor.Controls.CrownContextMenuStrip cmsInternationalLicense;
        private System.Windows.Forms.ToolStripMenuItem showPersonDetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showPersonToolStripMenuItem;
        private System.Windows.Forms.TextBox tbINTAppFilter;
    }
}