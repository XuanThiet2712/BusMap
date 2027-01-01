using System;
using System.Drawing;
using System.Windows.Forms;

namespace BusMap_LTDT.Forms
{
    /// <summary>
    /// Shared visual system for BUS MAP. Applies a restrained transportation-dashboard
    /// palette without changing control layout, event handlers, or domain logic.
    /// Compatible with .NET Framework 4.8 / C# 7.3.
    /// </summary>
    internal static class UiTheme
    {
        internal static readonly Color Navy = Color.FromArgb(20, 34, 58);
        internal static readonly Color NavyLight = Color.FromArgb(31, 49, 77);
        internal static readonly Color Blue = Color.FromArgb(37, 99, 235);
        internal static readonly Color BlueHover = Color.FromArgb(29, 78, 216);
        internal static readonly Color Green = Color.FromArgb(22, 163, 74);
        internal static readonly Color Orange = Color.FromArgb(217, 119, 6);
        internal static readonly Color Red = Color.FromArgb(220, 38, 38);
        internal static readonly Color Purple = Color.FromArgb(124, 58, 237);
        internal static readonly Color Surface = Color.FromArgb(255, 255, 255);
        internal static readonly Color Canvas = Color.FromArgb(244, 247, 251);
        internal static readonly Color Border = Color.FromArgb(220, 227, 237);
        internal static readonly Color Ink = Color.FromArgb(30, 41, 59);
        internal static readonly Color Muted = Color.FromArgb(100, 116, 139);

        private static readonly Font BodyFont = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font ButtonFont = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);

        public static void Apply(Form form)
        {
            if (form == null || form.IsDisposed) return;
            form.Font = BodyFont;
            form.BackColor = Canvas;
            form.ForeColor = Ink;
            form.AutoScaleMode = AutoScaleMode.None;   // tránh tự phóng to điều khiển làm tràn khỏi bảng bên
            form.StartPosition = form.StartPosition == FormStartPosition.WindowsDefaultLocation ? FormStartPosition.CenterParent : form.StartPosition;
            ApplyChildren(form);
        }

        private static void ApplyChildren(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Form) continue;
                if (c.Tag is string && (string)c.Tag == "keep") continue;   // giữ nguyên kiểu đã thiết kế (nhãn A/B)
                c.Font = BodyFont;
                if (c is Panel)
                {
                    Panel p = (Panel)c;
                    if (p.BorderStyle != BorderStyle.Fixed3D) p.BackColor = Surface;
                }
                else if (c is GroupBox)
                {
                    c.ForeColor = Ink;
                    c.BackColor = Surface;
                    c.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
                }
                else if (c is TabControl)
                {
                    c.BackColor = Canvas;
                    c.ForeColor = Ink;
                }
                else if (c is TabPage)
                {
                    c.BackColor = Surface;
                    c.ForeColor = Ink;
                }
                else if (c is Label)
                {
                    Label l = (Label)c;
                    l.ForeColor = IsHeading(l) ? Navy : Muted;
                    l.BackColor = Color.Transparent;
                    if (IsHeading(l)) l.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
                }
                else if (c is Button)
                {
                    StyleButton((Button)c);
                }
                else if (c is TextBox)
                {
                    TextBox t = (TextBox)c;
                    t.BorderStyle = BorderStyle.FixedSingle;
                    t.BackColor = Color.White;
                    t.ForeColor = Ink;
                }
                else if (c is ComboBox)
                {
                    ComboBox cb = (ComboBox)c;
                    cb.FlatStyle = FlatStyle.Flat;
                    cb.BackColor = Color.White;
                    cb.ForeColor = Ink;
                }
                else if (c is ListBox)
                {
                    ListBox lb = (ListBox)c;
                    lb.BorderStyle = BorderStyle.FixedSingle;
                    lb.BackColor = Color.White;
                    lb.ForeColor = Ink;
                }
                else if (c is DataGridView)
                {
                    StyleGrid((DataGridView)c);
                }
                else if (c is CheckBox || c is RadioButton)
                {
                    c.ForeColor = Ink;
                    c.BackColor = Color.Transparent;
                }
                else if (c is StatusStrip || c is ToolStrip)
                {
                    ToolStrip ts = (ToolStrip)c;
                    ts.BackColor = Navy;
                    ts.ForeColor = Color.White;
                    ts.RenderMode = ToolStripRenderMode.System;
                }
                else if (c is SplitContainer)
                {
                    c.BackColor = Border;
                }
                else if (c is RichTextBox)
                {
                    RichTextBox r = (RichTextBox)c;
                    r.BorderStyle = BorderStyle.FixedSingle;
                    r.BackColor = Color.White;
                    r.ForeColor = Ink;
                }
                ApplyChildren(c);
            }
        }

        private static bool IsHeading(Label label)
        {
            string s = (label.Text ?? string.Empty).Trim();
            return s.Length > 0 && (s == s.ToUpperInvariant()) && s.Length < 70;
        }

        private static void StyleButton(Button b)
        {
            string t = (b.Text ?? string.Empty).ToLowerInvariant();
            Color back = Color.FromArgb(232, 238, 247);
            Color fore = Ink;
            if (ContainsAny(t, "tìm đường", "chạy", "lưu", "áp dụng", "chuẩn bị", "tiếp tục"))
            { back = Blue; fore = Color.White; }
            else if (ContainsAny(t, "xóa", "xoá", "chặn", "hủy", "huy", "đăng xuất"))
            { back = Color.FromArgb(254, 226, 226); fore = Red; }
            else if (ContainsAny(t, "thêm", "tạo tuyến"))
            { back = Color.FromArgb(220, 252, 231); fore = Color.FromArgb(21, 128, 61); }
            else if (ContainsAny(t, "mô phỏng", "so sánh", "thuật toán"))
            { back = Color.FromArgb(237, 233, 254); fore = Purple; }

            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = Border;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Light(back, 0.12F);
            b.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(back, 0.06F);
            b.BackColor = back;
            b.ForeColor = fore;
            b.Font = ButtonFont;
            b.Cursor = Cursors.Hand;
            if (b.Height >= 28) b.Padding = new Padding(5, 2, 5, 2);
        }

        private static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = Surface;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Border;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = Navy;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = ButtonFont;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Navy;
            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.ForeColor = Ink;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            g.DefaultCellStyle.SelectionForeColor = Ink;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            g.RowHeadersVisible = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.RowTemplate.Height = Math.Max(g.RowTemplate.Height, 28);
            g.ColumnHeadersHeight = Math.Max(g.ColumnHeadersHeight, 34);
            g.DefaultCellStyle.Padding = new Padding(5, 2, 5, 2);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 3, 5, 3);
        }

        private static bool ContainsAny(string text, params string[] values)
        {
            for (int i = 0; i < values.Length; i++)
                if (text.Contains(values[i])) return true;
            return false;
        }
    }
}
