namespace BusMap_LTDT.Forms
{
    partial class AlgorithmCompareForm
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlConclusion = new System.Windows.Forms.Panel();
            this.lblConclusionTitle = new System.Windows.Forms.Label();
            this.lblDistance = new System.Windows.Forms.Label();
            this.lblConclusion = new System.Windows.Forms.Label();
            this.chartDistance = new BusMap_LTDT.Forms.BarChartPanel();
            this.chartVisited = new BusMap_LTDT.Forms.BarChartPanel();
            this.chartTime = new BusMap_LTDT.Forms.BarChartPanel();
            this.lblNote = new System.Windows.Forms.Label();
            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlConclusion.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpRoot
            // 
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpRoot.Controls.Add(this.pnlConclusion, 0, 1);
            this.tlpRoot.Controls.Add(this.chartDistance, 0, 2);
            this.tlpRoot.Controls.Add(this.chartVisited, 0, 3);
            this.tlpRoot.Controls.Add(this.chartTime, 0, 4);
            this.tlpRoot.Controls.Add(this.lblNote, 0, 5);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(24, 16, 24, 12);
            this.tlpRoot.RowCount = 6;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 124F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpRoot.TabIndex = 0;
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(900, 40);
            this.lblTitle.Text = "SO SÁNH ĐƯỜNG ĐI TỪ A ĐẾN B";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(900, 26);
            this.lblSubtitle.Text = "A: ...     →     B: ...";
            // 
            // pnlConclusion
            // 
            this.pnlConclusion.BackColor = System.Drawing.Color.White;
            this.pnlConclusion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlConclusion.Controls.Add(this.lblConclusion);
            this.pnlConclusion.Controls.Add(this.lblDistance);
            this.pnlConclusion.Controls.Add(this.lblConclusionTitle);
            this.pnlConclusion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlConclusion.Margin = new System.Windows.Forms.Padding(0, 4, 0, 8);
            this.pnlConclusion.Name = "pnlConclusion";
            this.pnlConclusion.Padding = new System.Windows.Forms.Padding(16, 10, 16, 8);
            this.pnlConclusion.TabIndex = 1;
            // 
            // lblConclusion
            // 
            this.lblConclusion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConclusion.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblConclusion.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblConclusion.Name = "lblConclusion";
            this.lblConclusion.Size = new System.Drawing.Size(900, 40);
            this.lblConclusion.Text = "Kết luận về quãng đường sẽ hiện ở đây.";
            // 
            // lblDistance
            // 
            this.lblDistance.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDistance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDistance.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblDistance.Name = "lblDistance";
            this.lblDistance.Size = new System.Drawing.Size(900, 28);
            this.lblDistance.Text = "Dijkstra: ...     |     A*: ...";
            // 
            // lblConclusionTitle
            // 
            this.lblConclusionTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblConclusionTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblConclusionTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblConclusionTitle.Name = "lblConclusionTitle";
            this.lblConclusionTitle.Size = new System.Drawing.Size(900, 28);
            this.lblConclusionTitle.Text = "KẾT LUẬN VỀ QUÃNG ĐƯỜNG";
            // 
            // chartDistance
            // 
            this.chartDistance.BackColor = System.Drawing.Color.Transparent;
            this.chartDistance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartDistance.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.chartDistance.Name = "chartDistance";
            this.chartDistance.Title = "1. QUÃNG ĐƯỜNG TỐI ƯU (m)";
            this.chartDistance.Unit = "m";
            this.chartDistance.ValueA = 1200D;
            this.chartDistance.ValueB = 1200D;
            this.chartDistance.TabIndex = 2;
            // 
            // chartVisited
            // 
            this.chartVisited.BackColor = System.Drawing.Color.Transparent;
            this.chartVisited.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartVisited.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.chartVisited.Name = "chartVisited";
            this.chartVisited.Title = "2. SỐ GIAO LỘ ĐÃ XÉT (đỉnh)";
            this.chartVisited.Unit = "đỉnh";
            this.chartVisited.ValueA = 40D;
            this.chartVisited.ValueB = 14D;
            this.chartVisited.TabIndex = 3;
            // 
            // chartTime
            // 
            this.chartTime.BackColor = System.Drawing.Color.Transparent;
            this.chartTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartTime.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.chartTime.Name = "chartTime";
            this.chartTime.Title = "3. THỜI GIAN THỰC THI (ms)";
            this.chartTime.Unit = "ms";
            this.chartTime.ValueA = 3D;
            this.chartTime.ValueB = 2D;
            this.chartTime.TabIndex = 4;
            // 
            // lblNote
            // 
            this.lblNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNote.Name = "lblNote";
            this.lblNote.TabIndex = 5;
            this.lblNote.Text = "Lưu ý: thời gian có thể dao động theo máy và lần chạy. Độ dài đường đi là tiêu chí kiểm tra tính tối ưu; số đỉnh đã xét phản ánh lượng tìm kiếm.";
            // 
            // AlgorithmCompareForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(246, 248, 252);
            this.ClientSize = new System.Drawing.Size(980, 760);
            this.Controls.Add(this.tlpRoot);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(820, 700);
            this.Name = "AlgorithmCompareForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "BUS MAP - So sánh thuật toán tìm đường";
            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlConclusion.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlConclusion;
        private System.Windows.Forms.Label lblConclusionTitle;
        private System.Windows.Forms.Label lblDistance;
        private System.Windows.Forms.Label lblConclusion;
        private BusMap_LTDT.Forms.BarChartPanel chartDistance;
        private BusMap_LTDT.Forms.BarChartPanel chartVisited;
        private BusMap_LTDT.Forms.BarChartPanel chartTime;
        private System.Windows.Forms.Label lblNote;
    }
}
