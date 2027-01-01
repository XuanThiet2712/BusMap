namespace BusMap_LTDT
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.busTimer = new System.Windows.Forms.Timer(this.components);
            this.liveTimer = new System.Windows.Forms.Timer(this.components);
            this.driverTimer = new System.Windows.Forms.Timer(this.components);
            this.progressTimer = new System.Windows.Forms.Timer(this.components);
            this.pnlProgress = new System.Windows.Forms.Panel();
            this.lblProgress = new System.Windows.Forms.Label();
            this.chkDemo = new System.Windows.Forms.CheckBox();
            this.btnTable = new System.Windows.Forms.Button();
            this.chkNodes = new System.Windows.Forms.CheckBox();
            this.chkWeights = new System.Windows.Forms.CheckBox();
            this.chkDirections = new System.Windows.Forms.CheckBox();
            this.chkNames = new System.Windows.Forms.CheckBox();
            this.menuMain = new System.Windows.Forms.MenuStrip();
            this.mnuOverview = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAdmin = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuShortest = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLines = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCompare = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSim = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHiddenTools = new System.Windows.Forms.Panel();
            this.btnAccount = new System.Windows.Forms.Button();
            this.lblAccount = new System.Windows.Forms.Label();
            this.btnAdmin = new System.Windows.Forms.Button();
            this.btnLoadLines = new System.Windows.Forms.Button();
            this.btnLoadPoi = new System.Windows.Forms.Button();
            this.btnReload = new System.Windows.Forms.Button();
            this.btnPoiFilter = new System.Windows.Forms.Button();
            this.chkPoi = new System.Windows.Forms.CheckBox();
            this.chkBuses = new System.Windows.Forms.CheckBox();
            this.btnLocate = new System.Windows.Forms.Button();
            this.pnlTabs = new System.Windows.Forms.Panel();
            this.btnTabBus = new System.Windows.Forms.Button();
            this.btnTabShortest = new System.Windows.Forms.Button();
            this.btnTabLines = new System.Windows.Forms.Button();
            this.btnTabDriver = new System.Windows.Forms.Button();
            this.btnCompare = new System.Windows.Forms.Button();
            this.btnSim = new System.Windows.Forms.Button();
            this.cboFav = new System.Windows.Forms.ComboBox();
            this.btnFavAdd = new System.Windows.Forms.Button();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.flowTop = new System.Windows.Forms.FlowLayoutPanel();
            this.cboArea = new System.Windows.Forms.ComboBox();
            this.cboAlgo = new System.Windows.Forms.ComboBox();
            this.chkStops = new System.Windows.Forms.CheckBox();
            this.chkLines = new System.Windows.Forms.CheckBox();
            this.chkSearch = new System.Windows.Forms.CheckBox();
            this.lblInfo = new System.Windows.Forms.Label();
            this.pnlSide = new System.Windows.Forms.Panel();
            this.pnlBus = new System.Windows.Forms.Panel();
            this.lstItins = new System.Windows.Forms.ListBox();
            this.pnlSteps = new System.Windows.Forms.Panel();
            this.lstSteps = new System.Windows.Forms.ListBox();
            this.pnlStepsHeader = new System.Windows.Forms.Panel();
            this.lblStepsTitle = new System.Windows.Forms.Label();
            this.lnkCopyBus = new System.Windows.Forms.LinkLabel();
            this.lblItinMsg = new System.Windows.Forms.Label();
            this.pnlItinFilter = new System.Windows.Forms.Panel();
            this.lblSort = new System.Windows.Forms.Label();
            this.cboItinSort = new System.Windows.Forms.ComboBox();
            this.btnKindFast = new System.Windows.Forms.Button();
            this.btnKindFew = new System.Windows.Forms.Button();
            this.btnKindCheap = new System.Windows.Forms.Button();
            this.btnKindWalk = new System.Windows.Forms.Button();
            this.lblItinCount = new System.Windows.Forms.Label();
            this.lblWalkLimit = new System.Windows.Forms.Label();
            this.cboWalkLimit = new System.Windows.Forms.ComboBox();
            this.chkWalkSuggest = new System.Windows.Forms.CheckBox();
            this.lblDemoBus = new System.Windows.Forms.Label();
            this.pnlShortest = new System.Windows.Forms.Panel();
            this.lstStops = new System.Windows.Forms.ListBox();
            this.pnlListTitle = new System.Windows.Forms.Panel();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.lnkCopy = new System.Windows.Forms.LinkLabel();
            this.pnlStats = new System.Windows.Forms.Panel();
            this.lblDist = new System.Windows.Forms.Label();
            this.lblDistCap = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblTimeCap = new System.Windows.Forms.Label();
            this.lblStopCount = new System.Windows.Forms.Label();
            this.lblStopCountCap = new System.Windows.Forms.Label();
            this.lblVisited = new System.Windows.Forms.Label();
            this.btnBus = new System.Windows.Forms.Button();
            this.pnlLines = new System.Windows.Forms.Panel();
            this.lstLines = new System.Windows.Forms.ListBox();
            this.lblDemoLines = new System.Windows.Forms.Label();
            this.pnlDriver = new System.Windows.Forms.Panel();
            this.lstDriverStops = new System.Windows.Forms.ListBox();
            this.pnlDriverTop = new System.Windows.Forms.Panel();
            this.lblDriverTitle = new System.Windows.Forms.Label();
            this.cboDriverLine = new System.Windows.Forms.ComboBox();
            this.btnShift = new System.Windows.Forms.Button();
            this.lblDriverInfo = new System.Windows.Forms.Label();
            this.pnlPlan = new System.Windows.Forms.Panel();
            this.lblPlanTitle = new System.Windows.Forms.Label();
            this.lblA = new System.Windows.Forms.Label();
            this.lblB = new System.Windows.Forms.Label();
            this.cboFrom = new System.Windows.Forms.ComboBox();
            this.cboTo = new System.Windows.Forms.ComboBox();
            this.btnSwap = new System.Windows.Forms.Button();
            this.cboRides = new System.Windows.Forms.ComboBox();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.pnlMap = new System.Windows.Forms.Panel();
            this.btnZoomIn = new System.Windows.Forms.Button();
            this.btnZoomOut = new System.Windows.Forms.Button();
            this.mapCanvas = new BusMap_LTDT.Mapping.MapCanvas();
            this.pbLoad = new BusMap_LTDT.Forms.PercentBar();
            this.pnlProgress.SuspendLayout();
            this.menuMain.SuspendLayout();
            this.pnlHiddenTools.SuspendLayout();
            this.pnlTabs.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.flowTop.SuspendLayout();
            this.pnlSide.SuspendLayout();
            this.pnlBus.SuspendLayout();
            this.pnlSteps.SuspendLayout();
            this.pnlStepsHeader.SuspendLayout();
            this.pnlItinFilter.SuspendLayout();
            this.pnlShortest.SuspendLayout();
            this.pnlListTitle.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.pnlLines.SuspendLayout();
            this.pnlDriver.SuspendLayout();
            this.pnlDriverTop.SuspendLayout();
            this.pnlPlan.SuspendLayout();
            this.pnlMap.SuspendLayout();
            this.SuspendLayout();
            // 
            // timer
            // 
            this.timer.Interval = 30;
            this.timer.Tick += new System.EventHandler(this.Timer_Tick);
            // 
            // busTimer
            // 
            this.busTimer.Interval = 30;
            this.busTimer.Tick += new System.EventHandler(this.BusTimer_Tick);
            // 
            // liveTimer
            // 
            this.liveTimer.Interval = 80;
            this.liveTimer.Tick += new System.EventHandler(this.LiveTimer_Tick);
            // 
            // driverTimer
            // 
            this.driverTimer.Tick += new System.EventHandler(this.DriverTimer_Tick);
            // 
            // progressTimer
            // 
            this.progressTimer.Interval = 1500;
            this.progressTimer.Tick += new System.EventHandler(this.progressTimer_Tick);
            // 
            // pnlProgress
            // 
            this.pnlProgress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlProgress.Controls.Add(this.pbLoad);
            this.pnlProgress.Controls.Add(this.lblProgress);
            this.pnlProgress.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlProgress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlProgress.Location = new System.Drawing.Point(0, 708);
            this.pnlProgress.Name = "pnlProgress";
            this.pnlProgress.Padding = new System.Windows.Forms.Padding(12, 4, 12, 4);
            this.pnlProgress.Size = new System.Drawing.Size(1366, 30);
            this.pnlProgress.TabIndex = 4;
            // 
            // lblProgress
            // 
            this.lblProgress.BackColor = System.Drawing.Color.Transparent;
            this.lblProgress.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblProgress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblProgress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblProgress.Location = new System.Drawing.Point(934, 4);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblProgress.Size = new System.Drawing.Size(420, 22);
            this.lblProgress.TabIndex = 1;
            this.lblProgress.Text = "Sẵn sàng";
            this.lblProgress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkDemo
            // 
            this.chkDemo.AutoSize = true;
            this.chkDemo.BackColor = System.Drawing.Color.Transparent;
            this.chkDemo.Checked = true;
            this.chkDemo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDemo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkDemo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkDemo.Location = new System.Drawing.Point(12, 16);
            this.chkDemo.Margin = new System.Windows.Forms.Padding(0, 6, 14, 0);
            this.chkDemo.Name = "chkDemo";
            this.chkDemo.Size = new System.Drawing.Size(121, 24);
            this.chkDemo.TabIndex = 13;
            this.chkDemo.Text = "Chế độ demo";
            this.chkDemo.UseVisualStyleBackColor = false;
            this.chkDemo.Visible = false;
            this.chkDemo.CheckedChanged += new System.EventHandler(this.chkDemo_CheckedChanged);
            // 
            // btnTable
            // 
            this.btnTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnTable.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTable.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnTable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTable.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnTable.Location = new System.Drawing.Point(657, 6);
            this.btnTable.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnTable.Name = "btnTable";
            this.btnTable.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnTable.Size = new System.Drawing.Size(130, 32);
            this.btnTable.TabIndex = 14;
            this.btnTable.Text = "▦ Bảng Dijkstra";
            this.btnTable.UseVisualStyleBackColor = false;
            this.btnTable.Click += new System.EventHandler(this.btnTable_Click);
            // 
            // chkNodes
            // 
            this.chkNodes.AutoSize = true;
            this.chkNodes.BackColor = System.Drawing.Color.Transparent;
            this.chkNodes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkNodes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkNodes.Location = new System.Drawing.Point(795, 12);
            this.chkNodes.Margin = new System.Windows.Forms.Padding(0, 6, 10, 0);
            this.chkNodes.Name = "chkNodes";
            this.chkNodes.Size = new System.Drawing.Size(75, 24);
            this.chkNodes.TabIndex = 10;
            this.chkNodes.Text = "● Đỉnh";
            this.chkNodes.UseVisualStyleBackColor = false;
            this.chkNodes.CheckedChanged += new System.EventHandler(this.chkNodes_CheckedChanged);
            // 
            // chkWeights
            // 
            this.chkWeights.AutoSize = true;
            this.chkWeights.BackColor = System.Drawing.Color.Transparent;
            this.chkWeights.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkWeights.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkWeights.Location = new System.Drawing.Point(880, 12);
            this.chkWeights.Margin = new System.Windows.Forms.Padding(0, 6, 10, 0);
            this.chkWeights.Name = "chkWeights";
            this.chkWeights.Size = new System.Drawing.Size(113, 24);
            this.chkWeights.TabIndex = 11;
            this.chkWeights.Text = "⚖ Trọng số";
            this.chkWeights.UseVisualStyleBackColor = false;
            this.chkWeights.CheckedChanged += new System.EventHandler(this.chkWeights_CheckedChanged);
            // 
            // chkDirections
            // 
            this.chkDirections.AutoSize = true;
            this.chkDirections.BackColor = System.Drawing.Color.Transparent;
            this.chkDirections.Checked = true;
            this.chkDirections.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDirections.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkDirections.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkDirections.Location = new System.Drawing.Point(1003, 12);
            this.chkDirections.Margin = new System.Windows.Forms.Padding(0, 6, 10, 0);
            this.chkDirections.Name = "chkDirections";
            this.chkDirections.Size = new System.Drawing.Size(113, 24);
            this.chkDirections.TabIndex = 15;
            this.chkDirections.Text = "➜ Hướng đi";
            this.chkDirections.UseVisualStyleBackColor = false;
            this.chkDirections.CheckedChanged += new System.EventHandler(this.chkDirections_CheckedChanged);
            // 
            // chkNames
            // 
            this.chkNames.AutoSize = true;
            this.chkNames.BackColor = System.Drawing.Color.Transparent;
            this.chkNames.Checked = true;
            this.chkNames.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkNames.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkNames.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkNames.Location = new System.Drawing.Point(1126, 12);
            this.chkNames.Margin = new System.Windows.Forms.Padding(0, 6, 10, 0);
            this.chkNames.Name = "chkNames";
            this.chkNames.Size = new System.Drawing.Size(117, 24);
            this.chkNames.TabIndex = 12;
            this.chkNames.Text = "🏷 Địa điểm";
            this.chkNames.UseVisualStyleBackColor = false;
            this.chkNames.CheckedChanged += new System.EventHandler(this.chkNames_CheckedChanged);
            // 
            // menuMain
            // 
            this.menuMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(34)))), ((int)(((byte)(58)))));
            this.menuMain.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.menuMain.ForeColor = System.Drawing.Color.White;
            this.menuMain.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuOverview,
            this.mnuAdmin,
            this.mnuShortest,
            this.mnuLines,
            this.mnuCompare,
            this.mnuSim,
            this.mnuHelp});
            this.menuMain.Location = new System.Drawing.Point(0, 0);
            this.menuMain.Name = "menuMain";
            this.menuMain.Padding = new System.Windows.Forms.Padding(12, 4, 0, 4);
            this.menuMain.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.menuMain.ShowItemToolTips = true;
            this.menuMain.Size = new System.Drawing.Size(1366, 32);
            this.menuMain.TabIndex = 0;
            // 
            // mnuOverview
            // 
            this.mnuOverview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(34)))), ((int)(((byte)(58)))));
            this.mnuOverview.ForeColor = System.Drawing.Color.White;
            this.mnuOverview.Margin = new System.Windows.Forms.Padding(3, 0, 10, 0);
            this.mnuOverview.Name = "mnuOverview";
            this.mnuOverview.Size = new System.Drawing.Size(109, 24);
            this.mnuOverview.Text = "TỔNG QUAN";
            this.mnuOverview.Click += new System.EventHandler(this.mnuOverview_Click);
            // 
            // mnuAdmin
            // 
            this.mnuAdmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(34)))), ((int)(((byte)(58)))));
            this.mnuAdmin.ForeColor = System.Drawing.Color.White;
            this.mnuAdmin.Margin = new System.Windows.Forms.Padding(3, 0, 10, 0);
            this.mnuAdmin.Name = "mnuAdmin";
            this.mnuAdmin.Size = new System.Drawing.Size(186, 24);
            this.mnuAdmin.Text = "🔒 QUẢN LÝ TUYẾN / TRẠM";
            this.mnuAdmin.Click += new System.EventHandler(this.mnuAdmin_Click);
            // 
            // mnuShortest
            // 
            this.mnuShortest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(34)))), ((int)(((byte)(58)))));
            this.mnuShortest.ForeColor = System.Drawing.Color.White;
            this.mnuShortest.Margin = new System.Windows.Forms.Padding(3, 0, 10, 0);
            this.mnuShortest.Name = "mnuShortest";
            this.mnuShortest.Size = new System.Drawing.Size(196, 24);
            this.mnuShortest.Text = "TÌM ĐƯỜNG NGẮN NHẤT";
            this.mnuShortest.Click += new System.EventHandler(this.mnuShortest_Click);
            // 
            // mnuLines
            // 
            this.mnuLines.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(34)))), ((int)(((byte)(58)))));
            this.mnuLines.ForeColor = System.Drawing.Color.White;
            this.mnuLines.Margin = new System.Windows.Forms.Padding(3, 0, 10, 0);
            this.mnuLines.Name = "mnuLines";
            this.mnuLines.Size = new System.Drawing.Size(157, 24);
            this.mnuLines.Text = "DANH SÁCH TUYẾN";
            this.mnuLines.Click += new System.EventHandler(this.mnuLines_Click);
            // 
            // mnuCompare
            // 
            this.mnuCompare.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(34)))), ((int)(((byte)(58)))));
            this.mnuCompare.ForeColor = System.Drawing.Color.White;
            this.mnuCompare.Margin = new System.Windows.Forms.Padding(3, 0, 10, 0);
            this.mnuCompare.Name = "mnuCompare";
            this.mnuCompare.Size = new System.Drawing.Size(180, 24);
            this.mnuCompare.Text = "SO SÁNH THUẬT TOÁN";
            this.mnuCompare.Click += new System.EventHandler(this.mnuCompare_Click);
            // 
            // mnuSim
            // 
            this.mnuSim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(34)))), ((int)(((byte)(58)))));
            this.mnuSim.ForeColor = System.Drawing.Color.White;
            this.mnuSim.Margin = new System.Windows.Forms.Padding(3, 0, 10, 0);
            this.mnuSim.Name = "mnuSim";
            this.mnuSim.Size = new System.Drawing.Size(123, 24);
            this.mnuSim.Text = "MÔ PHỎNG XE";
            this.mnuSim.Click += new System.EventHandler(this.mnuSim_Click);
            // 
            // mnuHelp
            // 
            this.mnuHelp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(34)))), ((int)(((byte)(58)))));
            this.mnuHelp.ForeColor = System.Drawing.Color.White;
            this.mnuHelp.Margin = new System.Windows.Forms.Padding(3, 0, 10, 0);
            this.mnuHelp.Name = "mnuHelp";
            this.mnuHelp.Size = new System.Drawing.Size(113, 24);
            this.mnuHelp.Text = "HƯỚNG DẪN";
            this.mnuHelp.Click += new System.EventHandler(this.mnuHelp_Click);
            // 
            // pnlHiddenTools
            // 
            this.pnlHiddenTools.Controls.Add(this.btnAccount);
            this.pnlHiddenTools.Controls.Add(this.lblAccount);
            this.pnlHiddenTools.Controls.Add(this.btnAdmin);
            this.pnlHiddenTools.Controls.Add(this.chkDemo);
            this.pnlHiddenTools.Controls.Add(this.btnLoadLines);
            this.pnlHiddenTools.Controls.Add(this.btnLoadPoi);
            this.pnlHiddenTools.Controls.Add(this.btnReload);
            this.pnlHiddenTools.Controls.Add(this.btnPoiFilter);
            this.pnlHiddenTools.Controls.Add(this.chkPoi);
            this.pnlHiddenTools.Controls.Add(this.chkBuses);
            this.pnlHiddenTools.Controls.Add(this.btnLocate);
            this.pnlHiddenTools.Controls.Add(this.pnlTabs);
            this.pnlHiddenTools.Controls.Add(this.btnCompare);
            this.pnlHiddenTools.Controls.Add(this.btnSim);
            this.pnlHiddenTools.Controls.Add(this.cboFav);
            this.pnlHiddenTools.Controls.Add(this.btnFavAdd);
            this.pnlHiddenTools.Location = new System.Drawing.Point(-4000, -4000);
            this.pnlHiddenTools.Name = "pnlHiddenTools";
            this.pnlHiddenTools.Size = new System.Drawing.Size(1200, 200);
            this.pnlHiddenTools.TabIndex = 9;
            this.pnlHiddenTools.Visible = false;
            // 
            // btnAccount
            // 
            this.btnAccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccount.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnAccount.Location = new System.Drawing.Point(12, 50);
            this.btnAccount.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnAccount.Name = "btnAccount";
            this.btnAccount.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnAccount.Size = new System.Drawing.Size(120, 32);
            this.btnAccount.TabIndex = 7;
            this.btnAccount.Text = "Đăng nhập";
            this.btnAccount.UseVisualStyleBackColor = false;
            this.btnAccount.Visible = false;
            this.btnAccount.Click += new System.EventHandler(this.btnAccount_Click);
            // 
            // lblAccount
            // 
            this.lblAccount.BackColor = System.Drawing.Color.Transparent;
            this.lblAccount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblAccount.Location = new System.Drawing.Point(140, 50);
            this.lblAccount.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblAccount.Name = "lblAccount";
            this.lblAccount.Size = new System.Drawing.Size(300, 32);
            this.lblAccount.TabIndex = 9;
            this.lblAccount.Text = "Chưa đăng nhập (dùng với tư cách khách)";
            this.lblAccount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAccount.Visible = false;
            // 
            // btnAdmin
            // 
            this.btnAdmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnAdmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdmin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdmin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdmin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnAdmin.Location = new System.Drawing.Point(508, 50);
            this.btnAdmin.Margin = new System.Windows.Forms.Padding(0);
            this.btnAdmin.Name = "btnAdmin";
            this.btnAdmin.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnAdmin.Size = new System.Drawing.Size(92, 32);
            this.btnAdmin.TabIndex = 9;
            this.btnAdmin.Text = "Quản trị";
            this.btnAdmin.UseVisualStyleBackColor = false;
            this.btnAdmin.Visible = false;
            this.btnAdmin.Click += new System.EventHandler(this.btnAdmin_Click);
            // 
            // btnLoadLines
            // 
            this.btnLoadLines.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnLoadLines.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoadLines.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnLoadLines.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadLines.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLoadLines.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnLoadLines.Location = new System.Drawing.Point(782, 10);
            this.btnLoadLines.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnLoadLines.Name = "btnLoadLines";
            this.btnLoadLines.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnLoadLines.Size = new System.Drawing.Size(110, 32);
            this.btnLoadLines.TabIndex = 7;
            this.btnLoadLines.Text = "Tải tuyến thật";
            this.btnLoadLines.UseVisualStyleBackColor = false;
            this.btnLoadLines.Visible = false;
            this.btnLoadLines.Click += new System.EventHandler(this.btnLoadLines_Click);
            // 
            // btnLoadPoi
            // 
            this.btnLoadPoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnLoadPoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoadPoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnLoadPoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadPoi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLoadPoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnLoadPoi.Location = new System.Drawing.Point(900, 10);
            this.btnLoadPoi.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnLoadPoi.Name = "btnLoadPoi";
            this.btnLoadPoi.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnLoadPoi.Size = new System.Drawing.Size(118, 32);
            this.btnLoadPoi.TabIndex = 7;
            this.btnLoadPoi.Text = "Tải địa điểm";
            this.btnLoadPoi.UseVisualStyleBackColor = false;
            this.btnLoadPoi.Visible = false;
            this.btnLoadPoi.Click += new System.EventHandler(this.btnLoadPoi_Click);
            // 
            // btnReload
            // 
            this.btnReload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnReload.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReload.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnReload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReload.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReload.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnReload.Location = new System.Drawing.Point(900, 10);
            this.btnReload.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnReload.Name = "btnReload";
            this.btnReload.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnReload.Size = new System.Drawing.Size(116, 32);
            this.btnReload.TabIndex = 8;
            this.btnReload.Text = "Tải lại dữ liệu";
            this.btnReload.UseVisualStyleBackColor = false;
            this.btnReload.Visible = false;
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // btnPoiFilter
            // 
            this.btnPoiFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnPoiFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPoiFilter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnPoiFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPoiFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPoiFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnPoiFilter.Location = new System.Drawing.Point(0, 0);
            this.btnPoiFilter.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnPoiFilter.Name = "btnPoiFilter";
            this.btnPoiFilter.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnPoiFilter.Size = new System.Drawing.Size(118, 32);
            this.btnPoiFilter.TabIndex = 10;
            this.btnPoiFilter.Text = "Lọc địa điểm";
            this.btnPoiFilter.UseVisualStyleBackColor = false;
            this.btnPoiFilter.Visible = false;
            this.btnPoiFilter.Click += new System.EventHandler(this.btnPoiFilter_Click);
            // 
            // chkPoi
            // 
            this.chkPoi.AutoSize = true;
            this.chkPoi.BackColor = System.Drawing.Color.Transparent;
            this.chkPoi.Checked = true;
            this.chkPoi.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPoi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkPoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkPoi.Location = new System.Drawing.Point(575, 16);
            this.chkPoi.Margin = new System.Windows.Forms.Padding(0, 6, 10, 0);
            this.chkPoi.Name = "chkPoi";
            this.chkPoi.Size = new System.Drawing.Size(125, 24);
            this.chkPoi.TabIndex = 5;
            this.chkPoi.Text = "Hiện địa điểm";
            this.chkPoi.UseVisualStyleBackColor = false;
            this.chkPoi.Visible = false;
            this.chkPoi.CheckedChanged += new System.EventHandler(this.chkPoi_CheckedChanged);
            // 
            // chkBuses
            // 
            this.chkBuses.AutoSize = true;
            this.chkBuses.BackColor = System.Drawing.Color.Transparent;
            this.chkBuses.Checked = true;
            this.chkBuses.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBuses.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkBuses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkBuses.Location = new System.Drawing.Point(495, 16);
            this.chkBuses.Margin = new System.Windows.Forms.Padding(0, 6, 10, 0);
            this.chkBuses.Name = "chkBuses";
            this.chkBuses.Size = new System.Drawing.Size(82, 24);
            this.chkBuses.TabIndex = 4;
            this.chkBuses.Text = "Xe chạy";
            this.chkBuses.UseVisualStyleBackColor = false;
            this.chkBuses.Visible = false;
            this.chkBuses.CheckedChanged += new System.EventHandler(this.chkView_CheckedChanged);
            // 
            // btnLocate
            // 
            this.btnLocate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnLocate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLocate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnLocate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLocate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLocate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnLocate.Location = new System.Drawing.Point(200, 6);
            this.btnLocate.Name = "btnLocate";
            this.btnLocate.Size = new System.Drawing.Size(184, 26);
            this.btnLocate.TabIndex = 10;
            this.btnLocate.Text = "📍 Vị trí của tôi";
            this.btnLocate.UseVisualStyleBackColor = false;
            this.btnLocate.Visible = false;
            this.btnLocate.Click += new System.EventHandler(this.btnLocate_Click);
            // 
            // pnlTabs
            // 
            this.pnlTabs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlTabs.Controls.Add(this.btnTabBus);
            this.pnlTabs.Controls.Add(this.btnTabShortest);
            this.pnlTabs.Controls.Add(this.btnTabLines);
            this.pnlTabs.Controls.Add(this.btnTabDriver);
            this.pnlTabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTabs.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlTabs.Location = new System.Drawing.Point(0, 0);
            this.pnlTabs.Name = "pnlTabs";
            this.pnlTabs.Size = new System.Drawing.Size(1200, 46);
            this.pnlTabs.TabIndex = 3;
            this.pnlTabs.Visible = false;
            // 
            // btnTabBus
            // 
            this.btnTabBus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnTabBus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabBus.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnTabBus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabBus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTabBus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnTabBus.Location = new System.Drawing.Point(16, 8);
            this.btnTabBus.Name = "btnTabBus";
            this.btnTabBus.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnTabBus.Size = new System.Drawing.Size(92, 30);
            this.btnTabBus.TabIndex = 0;
            this.btnTabBus.Text = "Gợi ý xe buýt";
            this.btnTabBus.UseVisualStyleBackColor = false;
            this.btnTabBus.Click += new System.EventHandler(this.btnTabBus_Click);
            // 
            // btnTabShortest
            // 
            this.btnTabShortest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnTabShortest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabShortest.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnTabShortest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabShortest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTabShortest.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnTabShortest.Location = new System.Drawing.Point(112, 8);
            this.btnTabShortest.Name = "btnTabShortest";
            this.btnTabShortest.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnTabShortest.Size = new System.Drawing.Size(92, 30);
            this.btnTabShortest.TabIndex = 1;
            this.btnTabShortest.Text = "Đường ngắn nhất";
            this.btnTabShortest.UseVisualStyleBackColor = false;
            this.btnTabShortest.Click += new System.EventHandler(this.btnTabShortest_Click);
            // 
            // btnTabLines
            // 
            this.btnTabLines.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnTabLines.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabLines.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnTabLines.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabLines.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTabLines.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnTabLines.Location = new System.Drawing.Point(208, 8);
            this.btnTabLines.Name = "btnTabLines";
            this.btnTabLines.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnTabLines.Size = new System.Drawing.Size(92, 30);
            this.btnTabLines.TabIndex = 2;
            this.btnTabLines.Text = "Danh sách tuyến";
            this.btnTabLines.UseVisualStyleBackColor = false;
            this.btnTabLines.Click += new System.EventHandler(this.btnTabLines_Click);
            // 
            // btnTabDriver
            // 
            this.btnTabDriver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnTabDriver.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabDriver.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnTabDriver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabDriver.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTabDriver.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnTabDriver.Location = new System.Drawing.Point(304, 8);
            this.btnTabDriver.Name = "btnTabDriver";
            this.btnTabDriver.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnTabDriver.Size = new System.Drawing.Size(80, 30);
            this.btnTabDriver.TabIndex = 3;
            this.btnTabDriver.Text = "Tài xế";
            this.btnTabDriver.UseVisualStyleBackColor = false;
            this.btnTabDriver.Visible = false;
            this.btnTabDriver.Click += new System.EventHandler(this.btnTabDriver_Click);
            // 
            // btnCompare
            // 
            this.btnCompare.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(233)))), ((int)(((byte)(254)))));
            this.btnCompare.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCompare.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnCompare.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompare.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCompare.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.btnCompare.Location = new System.Drawing.Point(698, 10);
            this.btnCompare.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnCompare.Name = "btnCompare";
            this.btnCompare.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnCompare.Size = new System.Drawing.Size(76, 32);
            this.btnCompare.TabIndex = 6;
            this.btnCompare.Text = "So sánh";
            this.btnCompare.UseVisualStyleBackColor = false;
            this.btnCompare.Visible = false;
            this.btnCompare.Click += new System.EventHandler(this.btnCompare_Click);
            // 
            // btnSim
            // 
            this.btnSim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(233)))), ((int)(((byte)(254)))));
            this.btnSim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSim.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnSim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSim.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.btnSim.Location = new System.Drawing.Point(0, 0);
            this.btnSim.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSim.Name = "btnSim";
            this.btnSim.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnSim.Size = new System.Drawing.Size(118, 32);
            this.btnSim.TabIndex = 10;
            this.btnSim.Text = "⚙ Mô phỏng";
            this.btnSim.UseVisualStyleBackColor = false;
            this.btnSim.Visible = false;
            this.btnSim.Click += new System.EventHandler(this.btnSim_Click);
            // 
            // cboFav
            // 
            this.cboFav.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFav.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboFav.FormattingEnabled = true;
            this.cboFav.Items.AddRange(new object[] {
            "★ Yêu thích..."});
            this.cboFav.Location = new System.Drawing.Point(190, 106);
            this.cboFav.Name = "cboFav";
            this.cboFav.Size = new System.Drawing.Size(140, 29);
            this.cboFav.TabIndex = 11;
            this.cboFav.Visible = false;
            this.cboFav.SelectionChangeCommitted += new System.EventHandler(this.cboFav_SelectionChangeCommitted);
            // 
            // btnFavAdd
            // 
            this.btnFavAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnFavAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFavAdd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnFavAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFavAdd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnFavAdd.Location = new System.Drawing.Point(336, 105);
            this.btnFavAdd.Name = "btnFavAdd";
            this.btnFavAdd.Size = new System.Drawing.Size(48, 27);
            this.btnFavAdd.TabIndex = 12;
            this.btnFavAdd.Text = "☆ Lưu";
            this.btnFavAdd.UseVisualStyleBackColor = false;
            this.btnFavAdd.Visible = false;
            this.btnFavAdd.Click += new System.EventHandler(this.btnFavAdd_Click);
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlTop.Controls.Add(this.menuMain);
            this.pnlTop.Controls.Add(this.flowTop);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1366, 96);
            this.pnlTop.TabIndex = 3;
            // 
            // flowTop
            // 
            this.flowTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.flowTop.Controls.Add(this.cboArea);
            this.flowTop.Controls.Add(this.cboAlgo);
            this.flowTop.Controls.Add(this.chkStops);
            this.flowTop.Controls.Add(this.chkLines);
            this.flowTop.Controls.Add(this.chkSearch);
            this.flowTop.Controls.Add(this.btnTable);
            this.flowTop.Controls.Add(this.chkNodes);
            this.flowTop.Controls.Add(this.chkWeights);
            this.flowTop.Controls.Add(this.chkDirections);
            this.flowTop.Controls.Add(this.chkNames);
            this.flowTop.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowTop.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.flowTop.Location = new System.Drawing.Point(0, 38);
            this.flowTop.Name = "flowTop";
            this.flowTop.Padding = new System.Windows.Forms.Padding(14, 6, 8, 0);
            this.flowTop.Size = new System.Drawing.Size(1366, 58);
            this.flowTop.TabIndex = 0;
            // 
            // cboArea
            // 
            this.cboArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboArea.FormattingEnabled = true;
            this.cboArea.Location = new System.Drawing.Point(14, 9);
            this.cboArea.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.cboArea.Name = "cboArea";
            this.cboArea.Size = new System.Drawing.Size(180, 28);
            this.cboArea.TabIndex = 0;
            this.cboArea.SelectionChangeCommitted += new System.EventHandler(this.cboArea_SelectionChangeCommitted);
            // 
            // cboAlgo
            // 
            this.cboAlgo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAlgo.FormattingEnabled = true;
            this.cboAlgo.Items.AddRange(new object[] {
            "Dijkstra",
            "A*"});
            this.cboAlgo.Location = new System.Drawing.Point(208, 9);
            this.cboAlgo.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.cboAlgo.Name = "cboAlgo";
            this.cboAlgo.Size = new System.Drawing.Size(90, 28);
            this.cboAlgo.TabIndex = 1;
            // 
            // chkStops
            // 
            this.chkStops.AutoSize = true;
            this.chkStops.BackColor = System.Drawing.Color.Transparent;
            this.chkStops.Checked = true;
            this.chkStops.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkStops.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkStops.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkStops.Location = new System.Drawing.Point(312, 12);
            this.chkStops.Margin = new System.Windows.Forms.Padding(0, 6, 10, 0);
            this.chkStops.Name = "chkStops";
            this.chkStops.Size = new System.Drawing.Size(89, 24);
            this.chkStops.TabIndex = 2;
            this.chkStops.Text = "🚏 Trạm";
            this.chkStops.UseVisualStyleBackColor = false;
            this.chkStops.CheckedChanged += new System.EventHandler(this.chkStops_CheckedChanged);
            // 
            // chkLines
            // 
            this.chkLines.AutoSize = true;
            this.chkLines.BackColor = System.Drawing.Color.Transparent;
            this.chkLines.Checked = true;
            this.chkLines.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkLines.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkLines.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkLines.Location = new System.Drawing.Point(411, 12);
            this.chkLines.Margin = new System.Windows.Forms.Padding(0, 6, 10, 0);
            this.chkLines.Name = "chkLines";
            this.chkLines.Size = new System.Drawing.Size(95, 24);
            this.chkLines.TabIndex = 3;
            this.chkLines.Text = "🚌 Tuyến";
            this.chkLines.UseVisualStyleBackColor = false;
            this.chkLines.CheckedChanged += new System.EventHandler(this.chkView_CheckedChanged);
            // 
            // chkSearch
            // 
            this.chkSearch.AutoSize = true;
            this.chkSearch.BackColor = System.Drawing.Color.Transparent;
            this.chkSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkSearch.Location = new System.Drawing.Point(516, 12);
            this.chkSearch.Margin = new System.Windows.Forms.Padding(0, 6, 14, 0);
            this.chkSearch.Name = "chkSearch";
            this.chkSearch.Size = new System.Drawing.Size(127, 24);
            this.chkSearch.TabIndex = 5;
            this.chkSearch.Text = "⚙ Thuật toán";
            this.chkSearch.UseVisualStyleBackColor = false;
            // 
            // lblInfo
            // 
            this.lblInfo.AutoEllipsis = true;
            this.lblInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblInfo.Location = new System.Drawing.Point(0, 738);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblInfo.Size = new System.Drawing.Size(1366, 30);
            this.lblInfo.TabIndex = 2;
            this.lblInfo.Text = "Đang khởi động...";
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlSide
            // 
            this.pnlSide.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlSide.Controls.Add(this.pnlBus);
            this.pnlSide.Controls.Add(this.pnlShortest);
            this.pnlSide.Controls.Add(this.pnlLines);
            this.pnlSide.Controls.Add(this.pnlDriver);
            this.pnlSide.Controls.Add(this.pnlPlan);
            this.pnlSide.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSide.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlSide.Location = new System.Drawing.Point(966, 96);
            this.pnlSide.Name = "pnlSide";
            this.pnlSide.Size = new System.Drawing.Size(400, 612);
            this.pnlSide.TabIndex = 1;
            // 
            // pnlBus
            // 
            this.pnlBus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlBus.Controls.Add(this.lstItins);
            this.pnlBus.Controls.Add(this.pnlSteps);
            this.pnlBus.Controls.Add(this.lblItinMsg);
            this.pnlBus.Controls.Add(this.pnlItinFilter);
            this.pnlBus.Controls.Add(this.lblDemoBus);
            this.pnlBus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlBus.Location = new System.Drawing.Point(0, 192);
            this.pnlBus.Name = "pnlBus";
            this.pnlBus.Size = new System.Drawing.Size(400, 420);
            this.pnlBus.TabIndex = 4;
            // 
            // lstItins
            // 
            this.lstItins.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lstItins.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstItins.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstItins.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstItins.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstItins.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lstItins.FormattingEnabled = true;
            this.lstItins.IntegralHeight = false;
            this.lstItins.ItemHeight = 204;
            this.lstItins.Location = new System.Drawing.Point(0, 166);
            this.lstItins.Name = "lstItins";
            this.lstItins.Size = new System.Drawing.Size(400, 54);
            this.lstItins.TabIndex = 0;
            this.lstItins.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstItins_DrawItem);
            this.lstItins.SelectedIndexChanged += new System.EventHandler(this.lstItins_SelectedIndexChanged);
            // 
            // pnlSteps
            // 
            this.pnlSteps.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlSteps.Controls.Add(this.lstSteps);
            this.pnlSteps.Controls.Add(this.pnlStepsHeader);
            this.pnlSteps.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSteps.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlSteps.Location = new System.Drawing.Point(0, 220);
            this.pnlSteps.Name = "pnlSteps";
            this.pnlSteps.Size = new System.Drawing.Size(400, 200);
            this.pnlSteps.TabIndex = 1;
            // 
            // lstSteps
            // 
            this.lstSteps.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lstSteps.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstSteps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstSteps.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstSteps.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstSteps.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lstSteps.FormattingEnabled = true;
            this.lstSteps.IntegralHeight = false;
            this.lstSteps.ItemHeight = 50;
            this.lstSteps.Location = new System.Drawing.Point(0, 28);
            this.lstSteps.Name = "lstSteps";
            this.lstSteps.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.lstSteps.Size = new System.Drawing.Size(400, 172);
            this.lstSteps.TabIndex = 0;
            this.lstSteps.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstSteps_DrawItem);
            // 
            // pnlStepsHeader
            // 
            this.pnlStepsHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlStepsHeader.Controls.Add(this.lblStepsTitle);
            this.pnlStepsHeader.Controls.Add(this.lnkCopyBus);
            this.pnlStepsHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStepsHeader.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlStepsHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlStepsHeader.Name = "pnlStepsHeader";
            this.pnlStepsHeader.Size = new System.Drawing.Size(400, 28);
            this.pnlStepsHeader.TabIndex = 1;
            // 
            // lblStepsTitle
            // 
            this.lblStepsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblStepsTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStepsTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStepsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(34)))), ((int)(((byte)(58)))));
            this.lblStepsTitle.Location = new System.Drawing.Point(0, 0);
            this.lblStepsTitle.Name = "lblStepsTitle";
            this.lblStepsTitle.Size = new System.Drawing.Size(322, 28);
            this.lblStepsTitle.TabIndex = 1;
            this.lblStepsTitle.Text = "  📋 CHI TIẾT CÁCH ĐI";
            this.lblStepsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lnkCopyBus
            // 
            this.lnkCopyBus.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lnkCopyBus.BackColor = System.Drawing.Color.Transparent;
            this.lnkCopyBus.Dock = System.Windows.Forms.DockStyle.Right;
            this.lnkCopyBus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lnkCopyBus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lnkCopyBus.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lnkCopyBus.Location = new System.Drawing.Point(322, 0);
            this.lnkCopyBus.Name = "lnkCopyBus";
            this.lnkCopyBus.Size = new System.Drawing.Size(78, 28);
            this.lnkCopyBus.TabIndex = 0;
            this.lnkCopyBus.TabStop = true;
            this.lnkCopyBus.Text = "Sao chép";
            this.lnkCopyBus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnkCopyBus.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkCopyBus_LinkClicked);
            // 
            // lblItinMsg
            // 
            this.lblItinMsg.BackColor = System.Drawing.Color.Transparent;
            this.lblItinMsg.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblItinMsg.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblItinMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblItinMsg.Location = new System.Drawing.Point(0, 126);
            this.lblItinMsg.Name = "lblItinMsg";
            this.lblItinMsg.Padding = new System.Windows.Forms.Padding(16, 8, 16, 0);
            this.lblItinMsg.Size = new System.Drawing.Size(400, 40);
            this.lblItinMsg.TabIndex = 2;
            this.lblItinMsg.Text = "Chọn điểm đi và điểm đến (bấm vào trạm trên bản đồ) để xem các cách đi bằng xe bu" +
    "ýt.";
            // 
            // pnlItinFilter
            // 
            this.pnlItinFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlItinFilter.Controls.Add(this.lblSort);
            this.pnlItinFilter.Controls.Add(this.cboItinSort);
            this.pnlItinFilter.Controls.Add(this.btnKindFast);
            this.pnlItinFilter.Controls.Add(this.btnKindFew);
            this.pnlItinFilter.Controls.Add(this.btnKindCheap);
            this.pnlItinFilter.Controls.Add(this.btnKindWalk);
            this.pnlItinFilter.Controls.Add(this.lblItinCount);
            this.pnlItinFilter.Controls.Add(this.lblWalkLimit);
            this.pnlItinFilter.Controls.Add(this.cboWalkLimit);
            this.pnlItinFilter.Controls.Add(this.chkWalkSuggest);
            this.pnlItinFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlItinFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlItinFilter.Location = new System.Drawing.Point(0, 58);
            this.pnlItinFilter.Name = "pnlItinFilter";
            this.pnlItinFilter.Size = new System.Drawing.Size(400, 68);
            this.pnlItinFilter.TabIndex = 4;
            // 
            // lblSort
            // 
            this.lblSort.BackColor = System.Drawing.Color.Transparent;
            this.lblSort.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSort.Location = new System.Drawing.Point(14, 11);
            this.lblSort.Name = "lblSort";
            this.lblSort.Size = new System.Drawing.Size(54, 20);
            this.lblSort.TabIndex = 0;
            this.lblSort.Text = "Kiểu đi";
            // 
            // cboItinSort
            // 
            this.cboItinSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboItinSort.FormattingEnabled = true;
            this.cboItinSort.Items.AddRange(new object[] {
            "Nhanh nhất",
            "Ít đổi tuyến nhất",
            "Rẻ nhất",
            "Ít đi bộ nhất"});
            this.cboItinSort.Location = new System.Drawing.Point(90, 6);
            this.cboItinSort.Name = "cboItinSort";
            this.cboItinSort.Size = new System.Drawing.Size(140, 28);
            this.cboItinSort.TabIndex = 1;
            this.cboItinSort.Visible = false;
            this.cboItinSort.SelectedIndexChanged += new System.EventHandler(this.cboItinSort_SelectedIndexChanged);
            // 
            // btnKindFast
            // 
            this.btnKindFast.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnKindFast.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKindFast.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnKindFast.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKindFast.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnKindFast.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnKindFast.Location = new System.Drawing.Point(70, 6);
            this.btnKindFast.Name = "btnKindFast";
            this.btnKindFast.Size = new System.Drawing.Size(76, 26);
            this.btnKindFast.TabIndex = 7;
            this.btnKindFast.Text = "Nhanh nhất";
            this.btnKindFast.UseVisualStyleBackColor = false;
            this.btnKindFast.Click += new System.EventHandler(this.btnKindFast_Click);
            // 
            // btnKindFew
            // 
            this.btnKindFew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnKindFew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKindFew.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnKindFew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKindFew.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnKindFew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnKindFew.Location = new System.Drawing.Point(150, 6);
            this.btnKindFew.Name = "btnKindFew";
            this.btnKindFew.Size = new System.Drawing.Size(76, 26);
            this.btnKindFew.TabIndex = 7;
            this.btnKindFew.Text = "Ít đổi";
            this.btnKindFew.UseVisualStyleBackColor = false;
            this.btnKindFew.Click += new System.EventHandler(this.btnKindFew_Click);
            // 
            // btnKindCheap
            // 
            this.btnKindCheap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnKindCheap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKindCheap.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnKindCheap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKindCheap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnKindCheap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnKindCheap.Location = new System.Drawing.Point(230, 6);
            this.btnKindCheap.Name = "btnKindCheap";
            this.btnKindCheap.Size = new System.Drawing.Size(76, 26);
            this.btnKindCheap.TabIndex = 7;
            this.btnKindCheap.Text = "Rẻ nhất";
            this.btnKindCheap.UseVisualStyleBackColor = false;
            this.btnKindCheap.Click += new System.EventHandler(this.btnKindCheap_Click);
            // 
            // btnKindWalk
            // 
            this.btnKindWalk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnKindWalk.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKindWalk.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnKindWalk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKindWalk.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnKindWalk.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnKindWalk.Location = new System.Drawing.Point(310, 6);
            this.btnKindWalk.Name = "btnKindWalk";
            this.btnKindWalk.Size = new System.Drawing.Size(76, 26);
            this.btnKindWalk.TabIndex = 7;
            this.btnKindWalk.Text = "Ít đi bộ";
            this.btnKindWalk.UseVisualStyleBackColor = false;
            this.btnKindWalk.Click += new System.EventHandler(this.btnKindWalk_Click);
            // 
            // lblItinCount
            // 
            this.lblItinCount.BackColor = System.Drawing.Color.Transparent;
            this.lblItinCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblItinCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblItinCount.Location = new System.Drawing.Point(272, 39);
            this.lblItinCount.Name = "lblItinCount";
            this.lblItinCount.Size = new System.Drawing.Size(112, 20);
            this.lblItinCount.TabIndex = 2;
            this.lblItinCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblWalkLimit
            // 
            this.lblWalkLimit.BackColor = System.Drawing.Color.Transparent;
            this.lblWalkLimit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblWalkLimit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblWalkLimit.Location = new System.Drawing.Point(16, 39);
            this.lblWalkLimit.Name = "lblWalkLimit";
            this.lblWalkLimit.Size = new System.Drawing.Size(56, 20);
            this.lblWalkLimit.TabIndex = 3;
            this.lblWalkLimit.Text = "Đi bộ ≤";
            // 
            // cboWalkLimit
            // 
            this.cboWalkLimit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWalkLimit.FormattingEnabled = true;
            this.cboWalkLimit.Items.AddRange(new object[] {
            "Tùy ý",
            "300 m",
            "500 m",
            "800 m",
            "1200 m"});
            this.cboWalkLimit.Location = new System.Drawing.Point(74, 36);
            this.cboWalkLimit.Name = "cboWalkLimit";
            this.cboWalkLimit.Size = new System.Drawing.Size(80, 28);
            this.cboWalkLimit.TabIndex = 4;
            this.cboWalkLimit.SelectedIndexChanged += new System.EventHandler(this.cboWalkLimit_SelectedIndexChanged);
            // 
            // chkWalkSuggest
            // 
            this.chkWalkSuggest.AutoSize = true;
            this.chkWalkSuggest.BackColor = System.Drawing.Color.Transparent;
            this.chkWalkSuggest.Checked = true;
            this.chkWalkSuggest.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkWalkSuggest.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkWalkSuggest.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkWalkSuggest.Location = new System.Drawing.Point(162, 38);
            this.chkWalkSuggest.Name = "chkWalkSuggest";
            this.chkWalkSuggest.Size = new System.Drawing.Size(159, 24);
            this.chkWalkSuggest.TabIndex = 5;
            this.chkWalkSuggest.Text = "🚶 Cho phép đi bộ";
            this.chkWalkSuggest.UseVisualStyleBackColor = false;
            this.chkWalkSuggest.CheckedChanged += new System.EventHandler(this.chkWalkSuggest_CheckedChanged);
            // 
            // lblDemoBus
            // 
            this.lblDemoBus.BackColor = System.Drawing.Color.Transparent;
            this.lblDemoBus.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDemoBus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDemoBus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDemoBus.Location = new System.Drawing.Point(0, 0);
            this.lblDemoBus.Name = "lblDemoBus";
            this.lblDemoBus.Padding = new System.Windows.Forms.Padding(14, 8, 14, 6);
            this.lblDemoBus.Size = new System.Drawing.Size(400, 58);
            this.lblDemoBus.TabIndex = 3;
            this.lblDemoBus.Text = "Đang dùng tuyến DEMO (tự tạo, số tuyến D1, D2...). Bấm \"Tải tuyến thật\" ở thanh t" +
    "rên để lấy tuyến xe buýt thật từ OpenStreetMap.";
            this.lblDemoBus.Visible = false;
            // 
            // pnlShortest
            // 
            this.pnlShortest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlShortest.Controls.Add(this.lstStops);
            this.pnlShortest.Controls.Add(this.pnlListTitle);
            this.pnlShortest.Controls.Add(this.pnlStats);
            this.pnlShortest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlShortest.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlShortest.Location = new System.Drawing.Point(0, 192);
            this.pnlShortest.Name = "pnlShortest";
            this.pnlShortest.Size = new System.Drawing.Size(400, 420);
            this.pnlShortest.TabIndex = 5;
            // 
            // lstStops
            // 
            this.lstStops.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lstStops.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstStops.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstStops.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstStops.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstStops.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lstStops.FormattingEnabled = true;
            this.lstStops.IntegralHeight = false;
            this.lstStops.ItemHeight = 46;
            this.lstStops.Location = new System.Drawing.Point(0, 172);
            this.lstStops.Name = "lstStops";
            this.lstStops.Size = new System.Drawing.Size(400, 248);
            this.lstStops.TabIndex = 0;
            this.lstStops.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstStops_DrawItem);
            this.lstStops.SelectedIndexChanged += new System.EventHandler(this.lstStops_SelectedIndexChanged);
            // 
            // pnlListTitle
            // 
            this.pnlListTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlListTitle.Controls.Add(this.lblListTitle);
            this.pnlListTitle.Controls.Add(this.lnkCopy);
            this.pnlListTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlListTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlListTitle.Location = new System.Drawing.Point(0, 142);
            this.pnlListTitle.Name = "pnlListTitle";
            this.pnlListTitle.Size = new System.Drawing.Size(400, 30);
            this.pnlListTitle.TabIndex = 1;
            // 
            // lblListTitle
            // 
            this.lblListTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblListTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblListTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblListTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(34)))), ((int)(((byte)(58)))));
            this.lblListTitle.Location = new System.Drawing.Point(0, 0);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(322, 30);
            this.lblListTitle.TabIndex = 1;
            this.lblListTitle.Text = "  CÁC TRẠM ĐI QUA";
            this.lblListTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lnkCopy
            // 
            this.lnkCopy.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lnkCopy.BackColor = System.Drawing.Color.Transparent;
            this.lnkCopy.Dock = System.Windows.Forms.DockStyle.Right;
            this.lnkCopy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lnkCopy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lnkCopy.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lnkCopy.Location = new System.Drawing.Point(322, 0);
            this.lnkCopy.Name = "lnkCopy";
            this.lnkCopy.Size = new System.Drawing.Size(78, 30);
            this.lnkCopy.TabIndex = 0;
            this.lnkCopy.TabStop = true;
            this.lnkCopy.Text = "Sao chép";
            this.lnkCopy.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnkCopy.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkCopy_LinkClicked);
            // 
            // pnlStats
            // 
            this.pnlStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlStats.Controls.Add(this.lblDist);
            this.pnlStats.Controls.Add(this.lblDistCap);
            this.pnlStats.Controls.Add(this.lblTime);
            this.pnlStats.Controls.Add(this.lblTimeCap);
            this.pnlStats.Controls.Add(this.lblStopCount);
            this.pnlStats.Controls.Add(this.lblStopCountCap);
            this.pnlStats.Controls.Add(this.lblVisited);
            this.pnlStats.Controls.Add(this.btnBus);
            this.pnlStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStats.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlStats.Location = new System.Drawing.Point(0, 0);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Size = new System.Drawing.Size(400, 142);
            this.pnlStats.TabIndex = 2;
            // 
            // lblDist
            // 
            this.lblDist.BackColor = System.Drawing.Color.Transparent;
            this.lblDist.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDist.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(34)))), ((int)(((byte)(58)))));
            this.lblDist.Location = new System.Drawing.Point(16, 10);
            this.lblDist.Name = "lblDist";
            this.lblDist.Size = new System.Drawing.Size(104, 32);
            this.lblDist.TabIndex = 0;
            this.lblDist.Text = "—";
            // 
            // lblDistCap
            // 
            this.lblDistCap.BackColor = System.Drawing.Color.Transparent;
            this.lblDistCap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDistCap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDistCap.Location = new System.Drawing.Point(16, 42);
            this.lblDistCap.Name = "lblDistCap";
            this.lblDistCap.Size = new System.Drawing.Size(104, 20);
            this.lblDistCap.TabIndex = 1;
            this.lblDistCap.Text = "Quãng đường";
            // 
            // lblTime
            // 
            this.lblTime.BackColor = System.Drawing.Color.Transparent;
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(34)))), ((int)(((byte)(58)))));
            this.lblTime.Location = new System.Drawing.Point(126, 10);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(104, 32);
            this.lblTime.TabIndex = 2;
            this.lblTime.Text = "—";
            // 
            // lblTimeCap
            // 
            this.lblTimeCap.BackColor = System.Drawing.Color.Transparent;
            this.lblTimeCap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTimeCap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTimeCap.Location = new System.Drawing.Point(126, 42);
            this.lblTimeCap.Name = "lblTimeCap";
            this.lblTimeCap.Size = new System.Drawing.Size(104, 20);
            this.lblTimeCap.TabIndex = 3;
            this.lblTimeCap.Text = "Thời gian";
            // 
            // lblStopCount
            // 
            this.lblStopCount.BackColor = System.Drawing.Color.Transparent;
            this.lblStopCount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStopCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(34)))), ((int)(((byte)(58)))));
            this.lblStopCount.Location = new System.Drawing.Point(236, 10);
            this.lblStopCount.Name = "lblStopCount";
            this.lblStopCount.Size = new System.Drawing.Size(104, 32);
            this.lblStopCount.TabIndex = 4;
            this.lblStopCount.Text = "—";
            // 
            // lblStopCountCap
            // 
            this.lblStopCountCap.BackColor = System.Drawing.Color.Transparent;
            this.lblStopCountCap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStopCountCap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblStopCountCap.Location = new System.Drawing.Point(236, 42);
            this.lblStopCountCap.Name = "lblStopCountCap";
            this.lblStopCountCap.Size = new System.Drawing.Size(104, 20);
            this.lblStopCountCap.TabIndex = 5;
            this.lblStopCountCap.Text = "Số trạm";
            // 
            // lblVisited
            // 
            this.lblVisited.BackColor = System.Drawing.Color.Transparent;
            this.lblVisited.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVisited.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblVisited.Location = new System.Drawing.Point(16, 66);
            this.lblVisited.Name = "lblVisited";
            this.lblVisited.Size = new System.Drawing.Size(320, 20);
            this.lblVisited.TabIndex = 6;
            // 
            // btnBus
            // 
            this.btnBus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnBus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBus.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnBus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnBus.Location = new System.Drawing.Point(16, 96);
            this.btnBus.Name = "btnBus";
            this.btnBus.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnBus.Size = new System.Drawing.Size(130, 34);
            this.btnBus.TabIndex = 7;
            this.btnBus.Text = "► Chạy thử";
            this.btnBus.UseVisualStyleBackColor = false;
            this.btnBus.Click += new System.EventHandler(this.btnBus_Click);
            // 
            // pnlLines
            // 
            this.pnlLines.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlLines.Controls.Add(this.lstLines);
            this.pnlLines.Controls.Add(this.lblDemoLines);
            this.pnlLines.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLines.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlLines.Location = new System.Drawing.Point(0, 192);
            this.pnlLines.Name = "pnlLines";
            this.pnlLines.Size = new System.Drawing.Size(400, 420);
            this.pnlLines.TabIndex = 6;
            // 
            // lstLines
            // 
            this.lstLines.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lstLines.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstLines.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstLines.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstLines.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstLines.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lstLines.FormattingEnabled = true;
            this.lstLines.IntegralHeight = false;
            this.lstLines.ItemHeight = 66;
            this.lstLines.Location = new System.Drawing.Point(0, 58);
            this.lstLines.Name = "lstLines";
            this.lstLines.Size = new System.Drawing.Size(400, 362);
            this.lstLines.TabIndex = 0;
            this.lstLines.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstLines_DrawItem);
            this.lstLines.SelectedIndexChanged += new System.EventHandler(this.lstLines_SelectedIndexChanged);
            // 
            // lblDemoLines
            // 
            this.lblDemoLines.BackColor = System.Drawing.Color.Transparent;
            this.lblDemoLines.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDemoLines.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDemoLines.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDemoLines.Location = new System.Drawing.Point(0, 0);
            this.lblDemoLines.Name = "lblDemoLines";
            this.lblDemoLines.Padding = new System.Windows.Forms.Padding(14, 8, 14, 6);
            this.lblDemoLines.Size = new System.Drawing.Size(400, 58);
            this.lblDemoLines.TabIndex = 1;
            this.lblDemoLines.Text = "Đang dùng tuyến DEMO (tự tạo, số tuyến D1, D2...). Bấm \"Tải tuyến thật\" ở thanh t" +
    "rên để lấy tuyến xe buýt thật từ OpenStreetMap.";
            this.lblDemoLines.Visible = false;
            // 
            // pnlDriver
            // 
            this.pnlDriver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlDriver.Controls.Add(this.lstDriverStops);
            this.pnlDriver.Controls.Add(this.pnlDriverTop);
            this.pnlDriver.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDriver.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlDriver.Location = new System.Drawing.Point(0, 192);
            this.pnlDriver.Name = "pnlDriver";
            this.pnlDriver.Size = new System.Drawing.Size(400, 420);
            this.pnlDriver.TabIndex = 7;
            // 
            // lstDriverStops
            // 
            this.lstDriverStops.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lstDriverStops.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstDriverStops.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstDriverStops.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstDriverStops.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lstDriverStops.FormattingEnabled = true;
            this.lstDriverStops.IntegralHeight = false;
            this.lstDriverStops.ItemHeight = 20;
            this.lstDriverStops.Location = new System.Drawing.Point(0, 196);
            this.lstDriverStops.Name = "lstDriverStops";
            this.lstDriverStops.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.lstDriverStops.Size = new System.Drawing.Size(400, 224);
            this.lstDriverStops.TabIndex = 0;
            // 
            // pnlDriverTop
            // 
            this.pnlDriverTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlDriverTop.Controls.Add(this.lblDriverTitle);
            this.pnlDriverTop.Controls.Add(this.cboDriverLine);
            this.pnlDriverTop.Controls.Add(this.btnShift);
            this.pnlDriverTop.Controls.Add(this.lblDriverInfo);
            this.pnlDriverTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDriverTop.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlDriverTop.Location = new System.Drawing.Point(0, 0);
            this.pnlDriverTop.Name = "pnlDriverTop";
            this.pnlDriverTop.Size = new System.Drawing.Size(400, 196);
            this.pnlDriverTop.TabIndex = 1;
            // 
            // lblDriverTitle
            // 
            this.lblDriverTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblDriverTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDriverTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(34)))), ((int)(((byte)(58)))));
            this.lblDriverTitle.Location = new System.Drawing.Point(16, 12);
            this.lblDriverTitle.Name = "lblDriverTitle";
            this.lblDriverTitle.Size = new System.Drawing.Size(368, 20);
            this.lblDriverTitle.TabIndex = 0;
            this.lblDriverTitle.Text = "CA LÀM VIỆC CỦA TÀI XẾ";
            // 
            // cboDriverLine
            // 
            this.cboDriverLine.DropDownHeight = 320;
            this.cboDriverLine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDriverLine.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboDriverLine.FormattingEnabled = true;
            this.cboDriverLine.IntegralHeight = false;
            this.cboDriverLine.Location = new System.Drawing.Point(16, 38);
            this.cboDriverLine.Name = "cboDriverLine";
            this.cboDriverLine.Size = new System.Drawing.Size(368, 29);
            this.cboDriverLine.TabIndex = 1;
            // 
            // btnShift
            // 
            this.btnShift.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnShift.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShift.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnShift.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShift.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnShift.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnShift.Location = new System.Drawing.Point(16, 72);
            this.btnShift.Name = "btnShift";
            this.btnShift.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnShift.Size = new System.Drawing.Size(368, 36);
            this.btnShift.TabIndex = 2;
            this.btnShift.Text = "▶ Bắt đầu ca";
            this.btnShift.UseVisualStyleBackColor = false;
            this.btnShift.Click += new System.EventHandler(this.btnShift_Click);
            // 
            // lblDriverInfo
            // 
            this.lblDriverInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblDriverInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDriverInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDriverInfo.Location = new System.Drawing.Point(16, 118);
            this.lblDriverInfo.Name = "lblDriverInfo";
            this.lblDriverInfo.Size = new System.Drawing.Size(368, 70);
            this.lblDriverInfo.TabIndex = 3;
            this.lblDriverInfo.Text = "Chọn tuyến được phân công rồi bấm \"Bắt đầu ca\". Xe của bạn sẽ chạy dọc tuyến và d" +
    "ừng ở từng trạm.";
            // 
            // pnlPlan
            // 
            this.pnlPlan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlPlan.Controls.Add(this.lblPlanTitle);
            this.pnlPlan.Controls.Add(this.lblA);
            this.pnlPlan.Controls.Add(this.lblB);
            this.pnlPlan.Controls.Add(this.cboFrom);
            this.pnlPlan.Controls.Add(this.cboTo);
            this.pnlPlan.Controls.Add(this.btnSwap);
            this.pnlPlan.Controls.Add(this.cboRides);
            this.pnlPlan.Controls.Add(this.btnRun);
            this.pnlPlan.Controls.Add(this.btnReset);
            this.pnlPlan.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPlan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlPlan.Location = new System.Drawing.Point(0, 0);
            this.pnlPlan.Name = "pnlPlan";
            this.pnlPlan.Size = new System.Drawing.Size(400, 192);
            this.pnlPlan.TabIndex = 4;
            // 
            // lblPlanTitle
            // 
            this.lblPlanTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPlanTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPlanTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(34)))), ((int)(((byte)(58)))));
            this.lblPlanTitle.Location = new System.Drawing.Point(16, 12);
            this.lblPlanTitle.Name = "lblPlanTitle";
            this.lblPlanTitle.Size = new System.Drawing.Size(120, 20);
            this.lblPlanTitle.TabIndex = 0;
            this.lblPlanTitle.Text = "🗺 LỘ TRÌNH";
            // 
            // lblA
            // 
            this.lblA.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblA.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblA.ForeColor = System.Drawing.Color.White;
            this.lblA.Location = new System.Drawing.Point(14, 38);
            this.lblA.Name = "lblA";
            this.lblA.Size = new System.Drawing.Size(26, 26);
            this.lblA.TabIndex = 1;
            this.lblA.Tag = "keep";
            this.lblA.Text = "A";
            this.lblA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblB
            // 
            this.lblB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblB.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblB.ForeColor = System.Drawing.Color.White;
            this.lblB.Location = new System.Drawing.Point(14, 70);
            this.lblB.Name = "lblB";
            this.lblB.Size = new System.Drawing.Size(26, 26);
            this.lblB.TabIndex = 2;
            this.lblB.Tag = "keep";
            this.lblB.Text = "B";
            this.lblB.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cboFrom
            // 
            this.cboFrom.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboFrom.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboFrom.DropDownHeight = 320;
            this.cboFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboFrom.FormattingEnabled = true;
            this.cboFrom.IntegralHeight = false;
            this.cboFrom.Location = new System.Drawing.Point(42, 38);
            this.cboFrom.Name = "cboFrom";
            this.cboFrom.Size = new System.Drawing.Size(292, 29);
            this.cboFrom.TabIndex = 3;
            this.cboFrom.SelectedIndexChanged += new System.EventHandler(this.cboFrom_SelectedIndexChanged);
            // 
            // cboTo
            // 
            this.cboTo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboTo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboTo.DropDownHeight = 320;
            this.cboTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboTo.FormattingEnabled = true;
            this.cboTo.IntegralHeight = false;
            this.cboTo.Location = new System.Drawing.Point(42, 70);
            this.cboTo.Name = "cboTo";
            this.cboTo.Size = new System.Drawing.Size(292, 29);
            this.cboTo.TabIndex = 4;
            this.cboTo.SelectedIndexChanged += new System.EventHandler(this.cboTo_SelectedIndexChanged);
            // 
            // btnSwap
            // 
            this.btnSwap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnSwap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSwap.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnSwap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSwap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSwap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnSwap.Location = new System.Drawing.Point(340, 38);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnSwap.Size = new System.Drawing.Size(44, 56);
            this.btnSwap.TabIndex = 5;
            this.btnSwap.Text = "⇅";
            this.btnSwap.UseVisualStyleBackColor = false;
            this.btnSwap.Click += new System.EventHandler(this.btnSwap_Click);
            // 
            // cboRides
            // 
            this.cboRides.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRides.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboRides.FormattingEnabled = true;
            this.cboRides.Items.AddRange(new object[] {
            "Tối đa 1 chuyến",
            "Tối đa 2 chuyến",
            "Tối đa 3 chuyến"});
            this.cboRides.Location = new System.Drawing.Point(42, 106);
            this.cboRides.Name = "cboRides";
            this.cboRides.Size = new System.Drawing.Size(140, 29);
            this.cboRides.TabIndex = 7;
            this.cboRides.SelectedIndexChanged += new System.EventHandler(this.cboRides_SelectedIndexChanged);
            // 
            // btnRun
            // 
            this.btnRun.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnRun.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRun.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnRun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRun.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRun.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnRun.Location = new System.Drawing.Point(16, 144);
            this.btnRun.Name = "btnRun";
            this.btnRun.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnRun.Size = new System.Drawing.Size(240, 36);
            this.btnRun.TabIndex = 8;
            this.btnRun.Text = "🔍 Tìm đường";
            this.btnRun.UseVisualStyleBackColor = false;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnReset.Location = new System.Drawing.Point(264, 144);
            this.btnReset.Name = "btnReset";
            this.btnReset.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnReset.Size = new System.Drawing.Size(120, 36);
            this.btnReset.TabIndex = 9;
            this.btnReset.Text = "✖ Xóa";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // pnlMap
            // 
            this.pnlMap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlMap.Controls.Add(this.btnZoomIn);
            this.pnlMap.Controls.Add(this.btnZoomOut);
            this.pnlMap.Controls.Add(this.mapCanvas);
            this.pnlMap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlMap.Location = new System.Drawing.Point(0, 96);
            this.pnlMap.Name = "pnlMap";
            this.pnlMap.Size = new System.Drawing.Size(966, 612);
            this.pnlMap.TabIndex = 0;
            // 
            // btnZoomIn
            // 
            this.btnZoomIn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnZoomIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnZoomIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnZoomIn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnZoomIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZoomIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnZoomIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnZoomIn.Location = new System.Drawing.Point(918, 524);
            this.btnZoomIn.Name = "btnZoomIn";
            this.btnZoomIn.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnZoomIn.Size = new System.Drawing.Size(34, 34);
            this.btnZoomIn.TabIndex = 0;
            this.btnZoomIn.TabStop = false;
            this.btnZoomIn.Text = "+";
            this.btnZoomIn.UseVisualStyleBackColor = false;
            this.btnZoomIn.Click += new System.EventHandler(this.btnZoomIn_Click);
            // 
            // btnZoomOut
            // 
            this.btnZoomOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnZoomOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.btnZoomOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnZoomOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(227)))), ((int)(((byte)(237)))));
            this.btnZoomOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZoomOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnZoomOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnZoomOut.Location = new System.Drawing.Point(918, 564);
            this.btnZoomOut.Name = "btnZoomOut";
            this.btnZoomOut.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnZoomOut.Size = new System.Drawing.Size(34, 34);
            this.btnZoomOut.TabIndex = 1;
            this.btnZoomOut.TabStop = false;
            this.btnZoomOut.Text = "−";
            this.btnZoomOut.UseVisualStyleBackColor = false;
            this.btnZoomOut.Click += new System.EventHandler(this.btnZoomOut_Click);
            // 
            // mapCanvas
            // 
            this.mapCanvas.Bearing = 0F;
            this.mapCanvas.CanDragMap = true;
            this.mapCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mapCanvas.EmptyTileColor = System.Drawing.Color.Navy;
            this.mapCanvas.GrayScaleMode = false;
            this.mapCanvas.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            this.mapCanvas.LevelsKeepInMemory = 5;
            this.mapCanvas.Location = new System.Drawing.Point(0, 0);
            this.mapCanvas.MarkersEnabled = true;
            this.mapCanvas.MaxZoom = 2;
            this.mapCanvas.MinZoom = 2;
            this.mapCanvas.MouseWheelZoomEnabled = true;
            this.mapCanvas.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            this.mapCanvas.Name = "mapCanvas";
            this.mapCanvas.NegativeMode = false;
            this.mapCanvas.PolygonsEnabled = true;
            this.mapCanvas.RetryLoadTile = 0;
            this.mapCanvas.RoutesEnabled = true;
            this.mapCanvas.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            this.mapCanvas.SelectedAreaFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(225)))));
            this.mapCanvas.ShowTileGridLines = false;
            this.mapCanvas.Size = new System.Drawing.Size(966, 612);
            this.mapCanvas.TabIndex = 2;
            this.mapCanvas.Zoom = 0D;
            this.mapCanvas.Load += new System.EventHandler(this.mapCanvas_Load);
            this.mapCanvas.MouseClick += new System.Windows.Forms.MouseEventHandler(this.MapCanvas_MouseClick);
            // 
            // pbLoad
            // 
            this.pbLoad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbLoad.Location = new System.Drawing.Point(12, 4);
            this.pbLoad.Name = "pbLoad";
            this.pbLoad.Size = new System.Drawing.Size(922, 22);
            this.pbLoad.TabIndex = 0;
            // 
            // frmMain
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(1366, 768);
            this.Controls.Add(this.pnlHiddenTools);
            this.Controls.Add(this.pnlMap);
            this.Controls.Add(this.pnlSide);
            this.Controls.Add(this.pnlProgress);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1024, 680);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BUS MAP - Mô phỏng và tìm đường xe buýt";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.Shown += new System.EventHandler(this.frmMain_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmMain_KeyDown);
            this.pnlProgress.ResumeLayout(false);
            this.menuMain.ResumeLayout(false);
            this.menuMain.PerformLayout();
            this.pnlHiddenTools.ResumeLayout(false);
            this.pnlHiddenTools.PerformLayout();
            this.pnlTabs.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.flowTop.ResumeLayout(false);
            this.flowTop.PerformLayout();
            this.pnlSide.ResumeLayout(false);
            this.pnlBus.ResumeLayout(false);
            this.pnlSteps.ResumeLayout(false);
            this.pnlStepsHeader.ResumeLayout(false);
            this.pnlItinFilter.ResumeLayout(false);
            this.pnlItinFilter.PerformLayout();
            this.pnlShortest.ResumeLayout(false);
            this.pnlListTitle.ResumeLayout(false);
            this.pnlStats.ResumeLayout(false);
            this.pnlLines.ResumeLayout(false);
            this.pnlDriver.ResumeLayout(false);
            this.pnlDriverTop.ResumeLayout(false);
            this.pnlPlan.ResumeLayout(false);
            this.pnlMap.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        // ----- Điều khiển (khai báo ở đây, kéo thả trong frmMain.cs [Design]) -----
        private System.Windows.Forms.Timer timer;       // hoạt ảnh thuật toán và hoạt ảnh vẽ tuyến
        private System.Windows.Forms.Timer busTimer;    // xe chạy thử dọc đường ngắn nhất
        private System.Windows.Forms.Timer liveTimer;   // xe buýt đang chạy (mô phỏng) trên các tuyến
        private System.Windows.Forms.Timer driverTimer; // xe của tài xế đang chạy ca
        private System.Windows.Forms.Timer progressTimer; // sau khi tải xong, đưa thanh tiến trình về "Sẵn sàng"
        private System.Windows.Forms.MenuStrip menuMain;
        private System.Windows.Forms.ToolStripMenuItem mnuOverview;
        private System.Windows.Forms.ToolStripMenuItem mnuAdmin;
        private System.Windows.Forms.ToolStripMenuItem mnuShortest;
        private System.Windows.Forms.ToolStripMenuItem mnuLines;
        private System.Windows.Forms.ToolStripMenuItem mnuCompare;
        private System.Windows.Forms.ToolStripMenuItem mnuSim;
        private System.Windows.Forms.ToolStripMenuItem mnuHelp;
        private System.Windows.Forms.Panel pnlHiddenTools;
        private System.Windows.Forms.Panel pnlProgress;
        private BusMap_LTDT.Forms.PercentBar pbLoad;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.CheckBox chkDemo;
        private System.Windows.Forms.Button btnTable;
        private System.Windows.Forms.CheckBox chkNodes;
        private System.Windows.Forms.CheckBox chkWeights;
        private System.Windows.Forms.CheckBox chkDirections;
        private System.Windows.Forms.CheckBox chkNames;

        private System.Windows.Forms.Panel pnlMap;
        private BusMap_LTDT.Mapping.MapCanvas mapCanvas;
        private System.Windows.Forms.Button btnZoomIn;
        private System.Windows.Forms.Button btnZoomOut;

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.FlowLayoutPanel flowTop;
        private System.Windows.Forms.ComboBox cboArea;
        private System.Windows.Forms.ComboBox cboAlgo;
        private System.Windows.Forms.CheckBox chkStops;
        private System.Windows.Forms.CheckBox chkLines;
        private System.Windows.Forms.CheckBox chkBuses;
        private System.Windows.Forms.CheckBox chkPoi;
        private System.Windows.Forms.Button btnLoadPoi;
        private System.Windows.Forms.Button btnAccount;
        private System.Windows.Forms.Button btnPoiFilter;
        private System.Windows.Forms.Button btnSim;
        private System.Windows.Forms.Label lblAccount;
        private System.Windows.Forms.CheckBox chkSearch;
        private System.Windows.Forms.Button btnCompare;
        private System.Windows.Forms.Button btnLoadLines;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnAdmin;

        private System.Windows.Forms.Label lblInfo;

        private System.Windows.Forms.Panel pnlSide;
        private System.Windows.Forms.Panel pnlPlan;
        private System.Windows.Forms.Label lblPlanTitle;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.ComboBox cboFrom;
        private System.Windows.Forms.ComboBox cboTo;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.ComboBox cboRides;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnLocate;
        private System.Windows.Forms.ComboBox cboFav;
        private System.Windows.Forms.Button btnFavAdd;

        private System.Windows.Forms.Panel pnlTabs;
        private System.Windows.Forms.Button btnTabBus;
        private System.Windows.Forms.Button btnTabShortest;
        private System.Windows.Forms.Button btnTabLines;
        private System.Windows.Forms.Button btnTabDriver;

        private System.Windows.Forms.Panel pnlDriver;
        private System.Windows.Forms.ListBox lstDriverStops;
        private System.Windows.Forms.Panel pnlDriverTop;
        private System.Windows.Forms.Label lblDriverTitle;
        private System.Windows.Forms.ComboBox cboDriverLine;
        private System.Windows.Forms.Button btnShift;
        private System.Windows.Forms.Label lblDriverInfo;

        private System.Windows.Forms.Panel pnlBus;
        private System.Windows.Forms.ListBox lstItins;
        private System.Windows.Forms.Panel pnlSteps;
        private System.Windows.Forms.ListBox lstSteps;
        private System.Windows.Forms.Panel pnlStepsHeader;
        private System.Windows.Forms.Label lblStepsTitle;
        private System.Windows.Forms.LinkLabel lnkCopyBus;
        private System.Windows.Forms.Label lblItinMsg;
        private System.Windows.Forms.Panel pnlItinFilter;
        private System.Windows.Forms.Label lblSort;
        private System.Windows.Forms.ComboBox cboItinSort;
        private System.Windows.Forms.Button btnKindFast;
        private System.Windows.Forms.Button btnKindFew;
        private System.Windows.Forms.Button btnKindCheap;
        private System.Windows.Forms.Button btnKindWalk;
        private System.Windows.Forms.Label lblItinCount;
        private System.Windows.Forms.Label lblWalkLimit;
        private System.Windows.Forms.ComboBox cboWalkLimit;
        private System.Windows.Forms.CheckBox chkWalkSuggest;
        private System.Windows.Forms.Label lblDemoBus;

        private System.Windows.Forms.Panel pnlShortest;
        private System.Windows.Forms.ListBox lstStops;
        private System.Windows.Forms.Panel pnlListTitle;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.LinkLabel lnkCopy;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Label lblDist;
        private System.Windows.Forms.Label lblDistCap;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblTimeCap;
        private System.Windows.Forms.Label lblStopCount;
        private System.Windows.Forms.Label lblStopCountCap;
        private System.Windows.Forms.Label lblVisited;
        private System.Windows.Forms.Button btnBus;

        private System.Windows.Forms.Panel pnlLines;
        private System.Windows.Forms.ListBox lstLines;
        private System.Windows.Forms.Label lblDemoLines;
    }
}
