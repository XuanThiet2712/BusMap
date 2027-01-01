namespace BusMap_LTDT.Forms
{
    partial class CompareModelForm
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
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.lblIntro = new System.Windows.Forms.Label();
            this.tlpColumns = new System.Windows.Forms.TableLayoutPanel();
            this.pnlColA = new System.Windows.Forms.Panel();
            this.tlpA = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitleA = new System.Windows.Forms.Label();
            this.pnlBodyA = new System.Windows.Forms.Panel();
            this.canvasA = new BusMap_LTDT.Forms.ModelCanvas();
            this.lblEmptyA = new System.Windows.Forms.Label();
            this.lblSummaryA = new System.Windows.Forms.Label();
            this.pnlColB = new System.Windows.Forms.Panel();
            this.tlpB = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitleB = new System.Windows.Forms.Label();
            this.pnlBodyB = new System.Windows.Forms.Panel();
            this.canvasB = new BusMap_LTDT.Forms.ModelCanvas();
            this.lblEmptyB = new System.Windows.Forms.Label();
            this.lblSummaryB = new System.Windows.Forms.Label();
            this.tlpRoot.SuspendLayout();
            this.tlpColumns.SuspendLayout();
            this.pnlColA.SuspendLayout();
            this.tlpA.SuspendLayout();
            this.pnlBodyA.SuspendLayout();
            this.pnlColB.SuspendLayout();
            this.tlpB.SuspendLayout();
            this.pnlBodyB.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpRoot
            // 
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.lblIntro, 0, 0);
            this.tlpRoot.Controls.Add(this.tlpColumns, 0, 1);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(14);
            this.tlpRoot.RowCount = 2;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.TabIndex = 0;
            // 
            // lblIntro
            // 
            this.lblIntro.BackColor = System.Drawing.Color.White;
            this.lblIntro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIntro.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblIntro.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblIntro.Margin = new System.Windows.Forms.Padding(0);
            this.lblIntro.Name = "lblIntro";
            this.lblIntro.Padding = new System.Windows.Forms.Padding(16);
            this.lblIntro.Tag = "keep";
            this.lblIntro.TabIndex = 0;
            this.lblIntro.Text = "SO SÁNH LỘ TRÌNH XE BUÝT\r\nCột trái là phương án có tổng thời gian thấp hơn; cột phải là phương án thay thế.";
            this.lblIntro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlpColumns
            // 
            this.tlpColumns.ColumnCount = 2;
            this.tlpColumns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpColumns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpColumns.Controls.Add(this.pnlColA, 0, 0);
            this.tlpColumns.Controls.Add(this.pnlColB, 1, 0);
            this.tlpColumns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpColumns.Margin = new System.Windows.Forms.Padding(0);
            this.tlpColumns.Name = "tlpColumns";
            this.tlpColumns.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tlpColumns.RowCount = 1;
            this.tlpColumns.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpColumns.TabIndex = 1;
            // 
            // pnlColA
            // 
            this.pnlColA.BackColor = System.Drawing.Color.White;
            this.pnlColA.Controls.Add(this.tlpA);
            this.pnlColA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlColA.Margin = new System.Windows.Forms.Padding(6);
            this.pnlColA.Name = "pnlColA";
            this.pnlColA.Padding = new System.Windows.Forms.Padding(10);
            this.pnlColA.TabIndex = 0;
            // 
            // tlpA
            // 
            this.tlpA.BackColor = System.Drawing.Color.White;
            this.tlpA.ColumnCount = 1;
            this.tlpA.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpA.Controls.Add(this.lblTitleA, 0, 0);
            this.tlpA.Controls.Add(this.pnlBodyA, 0, 1);
            this.tlpA.Controls.Add(this.lblSummaryA, 0, 2);
            this.tlpA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpA.Name = "tlpA";
            this.tlpA.RowCount = 3;
            this.tlpA.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpA.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpA.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpA.TabIndex = 0;
            // 
            // lblTitleA
            // 
            this.lblTitleA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitleA.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitleA.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblTitleA.Name = "lblTitleA";
            this.lblTitleA.Tag = "keep";
            this.lblTitleA.TabIndex = 0;
            this.lblTitleA.Text = "PHƯƠNG ÁN A · THỜI GIAN THẤP";
            this.lblTitleA.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlBodyA
            // 
            this.pnlBodyA.BackColor = System.Drawing.Color.White;
            this.pnlBodyA.Controls.Add(this.canvasA);
            this.pnlBodyA.Controls.Add(this.lblEmptyA);
            this.pnlBodyA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBodyA.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBodyA.Name = "pnlBodyA";
            this.pnlBodyA.TabIndex = 1;
            // 
            // canvasA  (sơ đồ cách đi)
            // 
            this.canvasA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvasA.Name = "canvasA";
            this.canvasA.TabIndex = 0;
            // 
            // lblEmptyA  (hiện khi không có phương án)
            // 
            this.lblEmptyA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmptyA.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblEmptyA.ForeColor = System.Drawing.Color.DimGray;
            this.lblEmptyA.Name = "lblEmptyA";
            this.lblEmptyA.Tag = "keep";
            this.lblEmptyA.TabIndex = 1;
            this.lblEmptyA.Text = "Chưa có phương án thứ hai.\r\nHãy chọn điểm A và B khác nhau hoặc nới điều kiện tìm kiếm để có thêm cách đi.";
            this.lblEmptyA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmptyA.Visible = false;
            // 
            // lblSummaryA
            // 
            this.lblSummaryA.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lblSummaryA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSummaryA.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSummaryA.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblSummaryA.Margin = new System.Windows.Forms.Padding(0);
            this.lblSummaryA.Name = "lblSummaryA";
            this.lblSummaryA.Padding = new System.Windows.Forms.Padding(8);
            this.lblSummaryA.Tag = "keep";
            this.lblSummaryA.TabIndex = 2;
            this.lblSummaryA.Text = "TỔNG THỜI GIAN: ... phút\r\nSố chặng xe: ...  |  Chặng đi bộ: ...\r\nChờ xe: ...  |  Đi xe: ...  |  Đi bộ: ...";
            // 
            // pnlColB
            // 
            this.pnlColB.BackColor = System.Drawing.Color.White;
            this.pnlColB.Controls.Add(this.tlpB);
            this.pnlColB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlColB.Margin = new System.Windows.Forms.Padding(6);
            this.pnlColB.Name = "pnlColB";
            this.pnlColB.Padding = new System.Windows.Forms.Padding(10);
            this.pnlColB.TabIndex = 1;
            // 
            // tlpB
            // 
            this.tlpB.BackColor = System.Drawing.Color.White;
            this.tlpB.ColumnCount = 1;
            this.tlpB.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpB.Controls.Add(this.lblTitleB, 0, 0);
            this.tlpB.Controls.Add(this.pnlBodyB, 0, 1);
            this.tlpB.Controls.Add(this.lblSummaryB, 0, 2);
            this.tlpB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpB.Name = "tlpB";
            this.tlpB.RowCount = 3;
            this.tlpB.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpB.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpB.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpB.TabIndex = 0;
            // 
            // lblTitleB
            // 
            this.lblTitleB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitleB.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitleB.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblTitleB.Name = "lblTitleB";
            this.lblTitleB.Tag = "keep";
            this.lblTitleB.TabIndex = 0;
            this.lblTitleB.Text = "PHƯƠNG ÁN B · TUYẾN THAY THẾ";
            this.lblTitleB.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlBodyB
            // 
            this.pnlBodyB.BackColor = System.Drawing.Color.White;
            this.pnlBodyB.Controls.Add(this.canvasB);
            this.pnlBodyB.Controls.Add(this.lblEmptyB);
            this.pnlBodyB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBodyB.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBodyB.Name = "pnlBodyB";
            this.pnlBodyB.TabIndex = 1;
            // 
            // canvasB  (sơ đồ cách đi)
            // 
            this.canvasB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvasB.Name = "canvasB";
            this.canvasB.TabIndex = 0;
            // 
            // lblEmptyB  (hiện khi không có phương án)
            // 
            this.lblEmptyB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmptyB.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblEmptyB.ForeColor = System.Drawing.Color.DimGray;
            this.lblEmptyB.Name = "lblEmptyB";
            this.lblEmptyB.Tag = "keep";
            this.lblEmptyB.TabIndex = 1;
            this.lblEmptyB.Text = "Chưa có phương án thứ hai.\r\nHãy chọn điểm A và B khác nhau hoặc nới điều kiện tìm kiếm để có thêm cách đi.";
            this.lblEmptyB.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmptyB.Visible = false;
            // 
            // lblSummaryB
            // 
            this.lblSummaryB.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lblSummaryB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSummaryB.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSummaryB.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblSummaryB.Margin = new System.Windows.Forms.Padding(0);
            this.lblSummaryB.Name = "lblSummaryB";
            this.lblSummaryB.Padding = new System.Windows.Forms.Padding(8);
            this.lblSummaryB.Tag = "keep";
            this.lblSummaryB.TabIndex = 2;
            this.lblSummaryB.Text = "TỔNG THỜI GIAN: ... phút\r\nSố chặng xe: ...  |  Chặng đi bộ: ...\r\nChờ xe: ...  |  Đi xe: ...  |  Đi bộ: ...";
            // 
            // CompareModelForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1240, 780);
            this.Controls.Add(this.tlpRoot);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(900, 660);
            this.Name = "CompareModelForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "So sánh hai phương án xe buýt";
            this.tlpRoot.ResumeLayout(false);
            this.tlpColumns.ResumeLayout(false);
            this.pnlColA.ResumeLayout(false);
            this.tlpA.ResumeLayout(false);
            this.pnlBodyA.ResumeLayout(false);
            this.pnlColB.ResumeLayout(false);
            this.tlpB.ResumeLayout(false);
            this.pnlBodyB.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.Label lblIntro;
        private System.Windows.Forms.TableLayoutPanel tlpColumns;
        private System.Windows.Forms.Panel pnlColA;
        private System.Windows.Forms.TableLayoutPanel tlpA;
        private System.Windows.Forms.Label lblTitleA;
        private System.Windows.Forms.Panel pnlBodyA;
        private BusMap_LTDT.Forms.ModelCanvas canvasA;
        private System.Windows.Forms.Label lblEmptyA;
        private System.Windows.Forms.Label lblSummaryA;
        private System.Windows.Forms.Panel pnlColB;
        private System.Windows.Forms.TableLayoutPanel tlpB;
        private System.Windows.Forms.Label lblTitleB;
        private System.Windows.Forms.Panel pnlBodyB;
        private BusMap_LTDT.Forms.ModelCanvas canvasB;
        private System.Windows.Forms.Label lblEmptyB;
        private System.Windows.Forms.Label lblSummaryB;
    }
}
