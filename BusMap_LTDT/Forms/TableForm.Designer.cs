namespace BusMap_LTDT.Forms
{
    partial class TableForm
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
            this.components = new System.ComponentModel.Container();
            this.tableTimer = new System.Windows.Forms.Timer(this.components);
            this.grid = new System.Windows.Forms.DataGridView();
            this.pnlTableNodes = new System.Windows.Forms.Panel();
            this.lstTableNodes = new System.Windows.Forms.ListBox();
            this.lblTableNodesTitle = new System.Windows.Forms.Label();
            this.pnlTableBottom = new System.Windows.Forms.Panel();
            this.txtTableExplain = new System.Windows.Forms.TextBox();
            this.lblTableLegend = new System.Windows.Forms.Label();
            this.pnlTableButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnTableRestart = new System.Windows.Forms.Button();
            this.btnTableBack = new System.Windows.Forms.Button();
            this.btnTablePlay = new System.Windows.Forms.Button();
            this.btnTableNext = new System.Windows.Forms.Button();
            this.btnTableEnd = new System.Windows.Forms.Button();
            this.btnTableCopy = new System.Windows.Forms.Button();
            this.btnTableSave = new System.Windows.Forms.Button();
            this.trkTable = new System.Windows.Forms.TrackBar();
            this.lblTableStep = new System.Windows.Forms.Label();
            this.pnlTableTop = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTableGraph = new System.Windows.Forms.Label();
            this.cboTableGraph = new System.Windows.Forms.ComboBox();
            this.lblTableAlgo = new System.Windows.Forms.Label();
            this.cboTableAlgo = new System.Windows.Forms.ComboBox();
            this.lblTableSrc = new System.Windows.Forms.Label();
            this.cboTableSrc = new System.Windows.Forms.ComboBox();
            this.lblTableDst = new System.Windows.Forms.Label();
            this.cboTableDst = new System.Windows.Forms.ComboBox();
            this.btnTableBuild = new System.Windows.Forms.Button();
            this.pnlTableNodes.SuspendLayout();
            this.pnlTableBottom.SuspendLayout();
            this.pnlTableButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkTable)).BeginInit();
            this.pnlTableTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableTimer
            // 
            this.tableTimer.Interval = 1000;
            this.tableTimer.Tick += new System.EventHandler(this.tableTimer_Tick);
            // 
            // grid  (bảng chính: cột "Bước" được cố định, các đỉnh cuộn ngang nếu nhiều)
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeRows = false;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.grid.TabIndex = 0;
            // 
            // pnlTableNodes  (danh sách đỉnh bên phải)
            // 
            this.pnlTableNodes.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlTableNodes.Controls.Add(this.lstTableNodes);
            this.pnlTableNodes.Controls.Add(this.lblTableNodesTitle);
            this.pnlTableNodes.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlTableNodes.Name = "pnlTableNodes";
            this.pnlTableNodes.Size = new System.Drawing.Size(250, 300);
            this.pnlTableNodes.TabIndex = 1;
            // 
            // lstTableNodes
            // 
            this.lstTableNodes.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lstTableNodes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstTableNodes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstTableNodes.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lstTableNodes.FormattingEnabled = true;
            this.lstTableNodes.IntegralHeight = false;
            this.lstTableNodes.ItemHeight = 22;
            this.lstTableNodes.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstTableNodes.Name = "lstTableNodes";
            this.lstTableNodes.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.lstTableNodes.TabIndex = 0;
            this.lstTableNodes.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstTableNodes_DrawItem);
            // 
            // lblTableNodesTitle
            // 
            this.lblTableNodesTitle.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblTableNodesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTableNodesTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTableNodesTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTableNodesTitle.Name = "lblTableNodesTitle";
            this.lblTableNodesTitle.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblTableNodesTitle.Size = new System.Drawing.Size(250, 34);
            this.lblTableNodesTitle.TabIndex = 1;
            this.lblTableNodesTitle.Text = "CÁC ĐỈNH (số cột trong bảng)";
            this.lblTableNodesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlTableBottom
            // 
            this.pnlTableBottom.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlTableBottom.Controls.Add(this.txtTableExplain);
            this.pnlTableBottom.Controls.Add(this.lblTableLegend);
            this.pnlTableBottom.Controls.Add(this.pnlTableButtons);
            this.pnlTableBottom.Controls.Add(this.trkTable);
            this.pnlTableBottom.Controls.Add(this.lblTableStep);
            this.pnlTableBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTableBottom.Name = "pnlTableBottom";
            this.pnlTableBottom.Padding = new System.Windows.Forms.Padding(14, 8, 14, 12);
            this.pnlTableBottom.Size = new System.Drawing.Size(1280, 330);
            this.pnlTableBottom.TabIndex = 2;
            // 
            // txtTableExplain  (lời giải thích từng bước, có thanh cuộn nên đọc được đầy đủ)
            // 
            this.txtTableExplain.BackColor = System.Drawing.Color.White;
            this.txtTableExplain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTableExplain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTableExplain.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTableExplain.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtTableExplain.Multiline = true;
            this.txtTableExplain.Name = "txtTableExplain";
            this.txtTableExplain.ReadOnly = true;
            this.txtTableExplain.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTableExplain.TabIndex = 4;
            // 
            // lblTableLegend
            // 
            this.lblTableLegend.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTableLegend.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTableLegend.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblTableLegend.Name = "lblTableLegend";
            this.lblTableLegend.Padding = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.lblTableLegend.Size = new System.Drawing.Size(1252, 50);
            this.lblTableLegend.TabIndex = 3;
            // 
            // pnlTableButtons
            // 
            this.pnlTableButtons.Controls.Add(this.btnTableRestart);
            this.pnlTableButtons.Controls.Add(this.btnTableBack);
            this.pnlTableButtons.Controls.Add(this.btnTablePlay);
            this.pnlTableButtons.Controls.Add(this.btnTableNext);
            this.pnlTableButtons.Controls.Add(this.btnTableEnd);
            this.pnlTableButtons.Controls.Add(this.btnTableCopy);
            this.pnlTableButtons.Controls.Add(this.btnTableSave);
            this.pnlTableButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTableButtons.Name = "pnlTableButtons";
            this.pnlTableButtons.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.pnlTableButtons.Size = new System.Drawing.Size(1252, 44);
            this.pnlTableButtons.TabIndex = 2;
            // 
            // btnTableRestart
            // 
            this.btnTableRestart.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnTableRestart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTableRestart.FlatAppearance.BorderSize = 0;
            this.btnTableRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTableRestart.ForeColor = System.Drawing.Color.White;
            this.btnTableRestart.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTableRestart.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnTableRestart.Name = "btnTableRestart";
            this.btnTableRestart.Size = new System.Drawing.Size(100, 34);
            this.btnTableRestart.TabIndex = 0;
            this.btnTableRestart.Text = "⟲ Về đầu";
            this.btnTableRestart.UseVisualStyleBackColor = false;
            this.btnTableRestart.Click += new System.EventHandler(this.btnTableRestart_Click);
            // 
            // btnTableBack
            // 
            this.btnTableBack.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnTableBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTableBack.FlatAppearance.BorderSize = 0;
            this.btnTableBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTableBack.ForeColor = System.Drawing.Color.White;
            this.btnTableBack.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTableBack.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnTableBack.Name = "btnTableBack";
            this.btnTableBack.Size = new System.Drawing.Size(80, 34);
            this.btnTableBack.TabIndex = 1;
            this.btnTableBack.Text = "◀ Lùi";
            this.btnTableBack.UseVisualStyleBackColor = false;
            this.btnTableBack.Click += new System.EventHandler(this.btnTableBack_Click);
            // 
            // btnTablePlay
            // 
            this.btnTablePlay.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnTablePlay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTablePlay.FlatAppearance.BorderSize = 0;
            this.btnTablePlay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTablePlay.ForeColor = System.Drawing.Color.White;
            this.btnTablePlay.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTablePlay.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnTablePlay.Name = "btnTablePlay";
            this.btnTablePlay.Size = new System.Drawing.Size(110, 34);
            this.btnTablePlay.TabIndex = 2;
            this.btnTablePlay.Text = "▶ Chạy";
            this.btnTablePlay.UseVisualStyleBackColor = false;
            this.btnTablePlay.Click += new System.EventHandler(this.btnTablePlay_Click);
            // 
            // btnTableNext
            // 
            this.btnTableNext.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnTableNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTableNext.FlatAppearance.BorderSize = 0;
            this.btnTableNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTableNext.ForeColor = System.Drawing.Color.White;
            this.btnTableNext.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTableNext.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnTableNext.Name = "btnTableNext";
            this.btnTableNext.Size = new System.Drawing.Size(80, 34);
            this.btnTableNext.TabIndex = 3;
            this.btnTableNext.Text = "Tới ▶";
            this.btnTableNext.UseVisualStyleBackColor = false;
            this.btnTableNext.Click += new System.EventHandler(this.btnTableNext_Click);
            // 
            // btnTableEnd
            // 
            this.btnTableEnd.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnTableEnd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTableEnd.FlatAppearance.BorderSize = 0;
            this.btnTableEnd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTableEnd.ForeColor = System.Drawing.Color.White;
            this.btnTableEnd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTableEnd.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnTableEnd.Name = "btnTableEnd";
            this.btnTableEnd.Size = new System.Drawing.Size(110, 34);
            this.btnTableEnd.TabIndex = 4;
            this.btnTableEnd.Text = "⏭ Kết quả";
            this.btnTableEnd.UseVisualStyleBackColor = false;
            this.btnTableEnd.Click += new System.EventHandler(this.btnTableEnd_Click);
            // 
            // btnTableCopy
            // 
            this.btnTableCopy.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnTableCopy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTableCopy.FlatAppearance.BorderSize = 0;
            this.btnTableCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTableCopy.ForeColor = System.Drawing.Color.White;
            this.btnTableCopy.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTableCopy.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnTableCopy.Name = "btnTableCopy";
            this.btnTableCopy.Size = new System.Drawing.Size(150, 34);
            this.btnTableCopy.TabIndex = 5;
            this.btnTableCopy.Text = "📋 Sao chép bảng";
            this.btnTableCopy.UseVisualStyleBackColor = false;
            this.btnTableCopy.Click += new System.EventHandler(this.btnTableCopy_Click);
            // 
            // btnTableSave
            // 
            this.btnTableSave.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnTableSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTableSave.FlatAppearance.BorderSize = 0;
            this.btnTableSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTableSave.ForeColor = System.Drawing.Color.White;
            this.btnTableSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTableSave.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnTableSave.Name = "btnTableSave";
            this.btnTableSave.Size = new System.Drawing.Size(120, 34);
            this.btnTableSave.TabIndex = 6;
            this.btnTableSave.Text = "💾 Lưu HTML";
            this.btnTableSave.UseVisualStyleBackColor = false;
            this.btnTableSave.Click += new System.EventHandler(this.btnTableSave_Click);
            // 
            // trkTable
            // 
            this.trkTable.Dock = System.Windows.Forms.DockStyle.Top;
            this.trkTable.Maximum = 0;
            this.trkTable.Minimum = 0;
            this.trkTable.Name = "trkTable";
            this.trkTable.Size = new System.Drawing.Size(1252, 40);
            this.trkTable.TabIndex = 1;
            this.trkTable.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trkTable.Enabled = false;
            this.trkTable.Scroll += new System.EventHandler(this.trkTable_Scroll);
            // 
            // lblTableStep
            // 
            this.lblTableStep.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTableStep.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTableStep.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTableStep.Name = "lblTableStep";
            this.lblTableStep.Size = new System.Drawing.Size(1252, 28);
            this.lblTableStep.TabIndex = 0;
            this.lblTableStep.Text = "Bước 0 / 0";
            this.lblTableStep.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlTableTop
            // 
            this.pnlTableTop.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlTableTop.Controls.Add(this.lblTableGraph);
            this.pnlTableTop.Controls.Add(this.cboTableGraph);
            this.pnlTableTop.Controls.Add(this.lblTableAlgo);
            this.pnlTableTop.Controls.Add(this.cboTableAlgo);
            this.pnlTableTop.Controls.Add(this.lblTableSrc);
            this.pnlTableTop.Controls.Add(this.cboTableSrc);
            this.pnlTableTop.Controls.Add(this.lblTableDst);
            this.pnlTableTop.Controls.Add(this.cboTableDst);
            this.pnlTableTop.Controls.Add(this.btnTableBuild);
            this.pnlTableTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTableTop.Name = "pnlTableTop";
            this.pnlTableTop.Padding = new System.Windows.Forms.Padding(14, 8, 8, 0);
            this.pnlTableTop.Size = new System.Drawing.Size(1280, 52);
            this.pnlTableTop.TabIndex = 3;
            // 
            // lblTableGraph
            // 
            this.lblTableGraph.AutoSize = true;
            this.lblTableGraph.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTableGraph.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTableGraph.Margin = new System.Windows.Forms.Padding(0, 9, 6, 0);
            this.lblTableGraph.Name = "lblTableGraph";
            this.lblTableGraph.TabIndex = 0;
            this.lblTableGraph.Text = "Đồ thị";
            // 
            // cboTableGraph
            // 
            this.cboTableGraph.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTableGraph.FormattingEnabled = true;
            this.cboTableGraph.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboTableGraph.Margin = new System.Windows.Forms.Padding(0, 5, 18, 0);
            this.cboTableGraph.Name = "cboTableGraph";
            this.cboTableGraph.Size = new System.Drawing.Size(270, 25);
            this.cboTableGraph.TabIndex = 1;
            this.cboTableGraph.SelectedIndexChanged += new System.EventHandler(this.cboTableGraph_SelectedIndexChanged);
            // 
            // lblTableAlgo
            // 
            this.lblTableAlgo.AutoSize = true;
            this.lblTableAlgo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTableAlgo.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTableAlgo.Margin = new System.Windows.Forms.Padding(0, 9, 6, 0);
            this.lblTableAlgo.Name = "lblTableAlgo";
            this.lblTableAlgo.TabIndex = 2;
            this.lblTableAlgo.Text = "Thuật toán";
            // 
            // cboTableAlgo
            // 
            this.cboTableAlgo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTableAlgo.FormattingEnabled = true;
            this.cboTableAlgo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboTableAlgo.Margin = new System.Windows.Forms.Padding(0, 5, 18, 0);
            this.cboTableAlgo.Name = "cboTableAlgo";
            this.cboTableAlgo.Size = new System.Drawing.Size(110, 25);
            this.cboTableAlgo.TabIndex = 3;
            this.cboTableAlgo.Items.AddRange(new object[] {"Dijkstra", "A*"});
            this.cboTableAlgo.SelectedIndex = 1;
            // 
            // lblTableSrc
            // 
            this.lblTableSrc.AutoSize = true;
            this.lblTableSrc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTableSrc.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTableSrc.Margin = new System.Windows.Forms.Padding(0, 9, 6, 0);
            this.lblTableSrc.Name = "lblTableSrc";
            this.lblTableSrc.TabIndex = 4;
            this.lblTableSrc.Text = "Từ";
            // 
            // cboTableSrc
            // 
            this.cboTableSrc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTableSrc.FormattingEnabled = true;
            this.cboTableSrc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboTableSrc.Margin = new System.Windows.Forms.Padding(0, 5, 18, 0);
            this.cboTableSrc.Name = "cboTableSrc";
            this.cboTableSrc.Size = new System.Drawing.Size(190, 25);
            this.cboTableSrc.TabIndex = 5;
            // 
            // lblTableDst
            // 
            this.lblTableDst.AutoSize = true;
            this.lblTableDst.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTableDst.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTableDst.Margin = new System.Windows.Forms.Padding(0, 9, 6, 0);
            this.lblTableDst.Name = "lblTableDst";
            this.lblTableDst.TabIndex = 6;
            this.lblTableDst.Text = "Tới";
            // 
            // cboTableDst
            // 
            this.cboTableDst.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTableDst.FormattingEnabled = true;
            this.cboTableDst.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboTableDst.Margin = new System.Windows.Forms.Padding(0, 5, 18, 0);
            this.cboTableDst.Name = "cboTableDst";
            this.cboTableDst.Size = new System.Drawing.Size(190, 25);
            this.cboTableDst.TabIndex = 7;
            // 
            // btnTableBuild
            // 
            this.btnTableBuild.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnTableBuild.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTableBuild.FlatAppearance.BorderSize = 0;
            this.btnTableBuild.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTableBuild.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTableBuild.ForeColor = System.Drawing.Color.White;
            this.btnTableBuild.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.btnTableBuild.Name = "btnTableBuild";
            this.btnTableBuild.Size = new System.Drawing.Size(120, 32);
            this.btnTableBuild.TabIndex = 8;
            this.btnTableBuild.Text = "▦ Lập bảng";
            this.btnTableBuild.UseVisualStyleBackColor = false;
            this.btnTableBuild.Click += new System.EventHandler(this.btnTableBuild_Click);
            // 
            // TableForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1280, 820);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.pnlTableNodes);
            this.Controls.Add(this.pnlTableBottom);
            this.Controls.Add(this.pnlTableTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1000, 680);
            this.Name = "TableForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bảng Dijkstra / A* từng bước";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.TableForm_FormClosed);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TableForm_KeyDown);
            // ----- Giao diện giống lúc chạy (màu, font, nút) -----
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlTableNodes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlTableNodes.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lstTableNodes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstTableNodes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstTableNodes.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lstTableNodes.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTableNodesTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTableNodesTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTableNodesTitle.BackColor = System.Drawing.Color.Transparent;
            this.pnlTableBottom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlTableBottom.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtTableExplain.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTableExplain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTableExplain.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtTableExplain.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTableLegend.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTableLegend.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTableLegend.BackColor = System.Drawing.Color.Transparent;
            this.pnlTableButtons.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlTableButtons.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblTableStep.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTableStep.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTableStep.BackColor = System.Drawing.Color.Transparent;
            this.btnTableRestart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTableRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTableRestart.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 227, 237);
            this.btnTableRestart.FlatAppearance.BorderSize = 1;
            this.btnTableRestart.BackColor = System.Drawing.Color.FromArgb(232, 238, 247);
            this.btnTableRestart.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnTableRestart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTableRestart.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnTableBack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTableBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTableBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 227, 237);
            this.btnTableBack.FlatAppearance.BorderSize = 1;
            this.btnTableBack.BackColor = System.Drawing.Color.FromArgb(232, 238, 247);
            this.btnTableBack.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnTableBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTableBack.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnTablePlay.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTablePlay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTablePlay.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 227, 237);
            this.btnTablePlay.FlatAppearance.BorderSize = 1;
            this.btnTablePlay.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnTablePlay.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnTablePlay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTablePlay.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnTableNext.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTableNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTableNext.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 227, 237);
            this.btnTableNext.FlatAppearance.BorderSize = 1;
            this.btnTableNext.BackColor = System.Drawing.Color.FromArgb(232, 238, 247);
            this.btnTableNext.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnTableNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTableNext.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnTableEnd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTableEnd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTableEnd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 227, 237);
            this.btnTableEnd.FlatAppearance.BorderSize = 1;
            this.btnTableEnd.BackColor = System.Drawing.Color.FromArgb(232, 238, 247);
            this.btnTableEnd.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnTableEnd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTableEnd.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnTableCopy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTableCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTableCopy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 227, 237);
            this.btnTableCopy.FlatAppearance.BorderSize = 1;
            this.btnTableCopy.BackColor = System.Drawing.Color.FromArgb(232, 238, 247);
            this.btnTableCopy.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnTableCopy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTableCopy.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnTableSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTableSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTableSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 227, 237);
            this.btnTableSave.FlatAppearance.BorderSize = 1;
            this.btnTableSave.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnTableSave.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnTableSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTableSave.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.pnlTableTop.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlTableTop.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblTableGraph.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTableGraph.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTableGraph.BackColor = System.Drawing.Color.Transparent;
            this.lblTableAlgo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTableAlgo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTableAlgo.BackColor = System.Drawing.Color.Transparent;
            this.lblTableSrc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTableSrc.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTableSrc.BackColor = System.Drawing.Color.Transparent;
            this.lblTableDst.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTableDst.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTableDst.BackColor = System.Drawing.Color.Transparent;
            this.btnTableBuild.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTableBuild.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTableBuild.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 227, 237);
            this.btnTableBuild.FlatAppearance.BorderSize = 1;
            this.btnTableBuild.BackColor = System.Drawing.Color.FromArgb(232, 238, 247);
            this.btnTableBuild.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnTableBuild.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTableBuild.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.pnlTableNodes.ResumeLayout(false);
            this.pnlTableBottom.ResumeLayout(false);
            this.pnlTableBottom.PerformLayout();
            this.pnlTableButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.trkTable)).EndInit();
            this.pnlTableTop.ResumeLayout(false);
            this.pnlTableTop.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer tableTimer;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Panel pnlTableNodes;
        private System.Windows.Forms.ListBox lstTableNodes;
        private System.Windows.Forms.Label lblTableNodesTitle;
        private System.Windows.Forms.Panel pnlTableBottom;
        private System.Windows.Forms.TextBox txtTableExplain;
        private System.Windows.Forms.Label lblTableLegend;
        private System.Windows.Forms.FlowLayoutPanel pnlTableButtons;
        private System.Windows.Forms.TrackBar trkTable;
        private System.Windows.Forms.Label lblTableStep;
        private System.Windows.Forms.Button btnTableRestart;
        private System.Windows.Forms.Button btnTableBack;
        private System.Windows.Forms.Button btnTablePlay;
        private System.Windows.Forms.Button btnTableNext;
        private System.Windows.Forms.Button btnTableEnd;
        private System.Windows.Forms.Button btnTableCopy;
        private System.Windows.Forms.Button btnTableSave;
        private System.Windows.Forms.FlowLayoutPanel pnlTableTop;
        private System.Windows.Forms.Label lblTableGraph;
        private System.Windows.Forms.ComboBox cboTableGraph;
        private System.Windows.Forms.Label lblTableAlgo;
        private System.Windows.Forms.ComboBox cboTableAlgo;
        private System.Windows.Forms.Label lblTableSrc;
        private System.Windows.Forms.ComboBox cboTableSrc;
        private System.Windows.Forms.Label lblTableDst;
        private System.Windows.Forms.ComboBox cboTableDst;
        private System.Windows.Forms.Button btnTableBuild;
    }
}
