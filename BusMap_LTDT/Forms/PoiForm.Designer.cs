namespace BusMap_LTDT.Forms
{
    partial class PoiForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlTopP = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblKinds = new System.Windows.Forms.Label();
            this.flowKinds = new System.Windows.Forms.FlowLayoutPanel();
            this.chkHospital = new System.Windows.Forms.CheckBox();
            this.chkSchool = new System.Windows.Forms.CheckBox();
            this.chkUniversity = new System.Windows.Forms.CheckBox();
            this.chkMarket = new System.Windows.Forms.CheckBox();
            this.chkPark = new System.Windows.Forms.CheckBox();
            this.chkLandmark = new System.Windows.Forms.CheckBox();
            this.btnKindAll = new System.Windows.Forms.Button();
            this.pnlBottomP = new System.Windows.Forms.Panel();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnPoiView = new System.Windows.Forms.Button();
            this.btnPoiA = new System.Windows.Forms.Button();
            this.btnPoiB = new System.Windows.Forms.Button();
            this.lblPoiHint = new System.Windows.Forms.Label();
            this.lstPois = new System.Windows.Forms.ListBox();
            this.pnlTopP.SuspendLayout();
            this.flowKinds.SuspendLayout();
            this.pnlBottomP.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopP
            // 
            this.pnlTopP.Controls.Add(this.lblSearch);
            this.pnlTopP.Controls.Add(this.txtSearch);
            this.pnlTopP.Controls.Add(this.lblKinds);
            this.pnlTopP.Controls.Add(this.flowKinds);
            this.pnlTopP.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlTopP.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopP.Name = "pnlTopP";
            this.pnlTopP.Size = new System.Drawing.Size(380, 150);
            this.pnlTopP.TabIndex = 2;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = false;
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(12, 10);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(200, 18);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Tìm theo tên";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(12, 30);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(356, 23);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblKinds
            // 
            this.lblKinds.AutoSize = false;
            this.lblKinds.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblKinds.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKinds.Location = new System.Drawing.Point(12, 62);
            this.lblKinds.Name = "lblKinds";
            this.lblKinds.Size = new System.Drawing.Size(200, 18);
            this.lblKinds.TabIndex = 2;
            this.lblKinds.Text = "Lọc theo loại (cũng lọc trên bản đồ)";
            // 
            // flowKinds
            // 
            this.flowKinds.Controls.Add(this.chkHospital);
            this.flowKinds.Controls.Add(this.chkSchool);
            this.flowKinds.Controls.Add(this.chkUniversity);
            this.flowKinds.Controls.Add(this.chkMarket);
            this.flowKinds.Controls.Add(this.chkPark);
            this.flowKinds.Controls.Add(this.chkLandmark);
            this.flowKinds.Controls.Add(this.btnKindAll);
            this.flowKinds.Location = new System.Drawing.Point(12, 84);
            this.flowKinds.Name = "flowKinds";
            this.flowKinds.Size = new System.Drawing.Size(356, 58);
            this.flowKinds.TabIndex = 3;
            // 
            // chkHospital
            // 
            this.chkHospital.Name = "chkHospital";
            this.chkHospital.Size = new System.Drawing.Size(100, 22);
            this.chkHospital.TabIndex = 0;
            this.chkHospital.Text = "Bệnh viện";
            this.chkHospital.AutoSize = true;
            this.chkHospital.Checked = true;
            this.chkHospital.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHospital.Margin = new System.Windows.Forms.Padding(0, 0, 8, 2);
            this.chkHospital.CheckedChanged += new System.EventHandler(this.chkKind_CheckedChanged);
            // 
            // chkSchool
            // 
            this.chkSchool.Name = "chkSchool";
            this.chkSchool.Size = new System.Drawing.Size(100, 22);
            this.chkSchool.TabIndex = 1;
            this.chkSchool.Text = "Trường học";
            this.chkSchool.AutoSize = true;
            this.chkSchool.Checked = true;
            this.chkSchool.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSchool.Margin = new System.Windows.Forms.Padding(0, 0, 8, 2);
            this.chkSchool.CheckedChanged += new System.EventHandler(this.chkKind_CheckedChanged);
            // 
            // chkUniversity
            // 
            this.chkUniversity.Name = "chkUniversity";
            this.chkUniversity.Size = new System.Drawing.Size(100, 22);
            this.chkUniversity.TabIndex = 2;
            this.chkUniversity.Text = "Đại học";
            this.chkUniversity.AutoSize = true;
            this.chkUniversity.Checked = true;
            this.chkUniversity.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUniversity.Margin = new System.Windows.Forms.Padding(0, 0, 8, 2);
            this.chkUniversity.CheckedChanged += new System.EventHandler(this.chkKind_CheckedChanged);
            // 
            // chkMarket
            // 
            this.chkMarket.Name = "chkMarket";
            this.chkMarket.Size = new System.Drawing.Size(100, 22);
            this.chkMarket.TabIndex = 3;
            this.chkMarket.Text = "Chợ / TTTM";
            this.chkMarket.AutoSize = true;
            this.chkMarket.Checked = true;
            this.chkMarket.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMarket.Margin = new System.Windows.Forms.Padding(0, 0, 8, 2);
            this.chkMarket.CheckedChanged += new System.EventHandler(this.chkKind_CheckedChanged);
            // 
            // chkPark
            // 
            this.chkPark.Name = "chkPark";
            this.chkPark.Size = new System.Drawing.Size(100, 22);
            this.chkPark.TabIndex = 4;
            this.chkPark.Text = "Công viên";
            this.chkPark.AutoSize = true;
            this.chkPark.Checked = true;
            this.chkPark.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPark.Margin = new System.Windows.Forms.Padding(0, 0, 8, 2);
            this.chkPark.CheckedChanged += new System.EventHandler(this.chkKind_CheckedChanged);
            // 
            // chkLandmark
    }
    }
}
