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
    }
    }
}
