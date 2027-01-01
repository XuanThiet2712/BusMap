using System;
using System.Drawing;
using System.Windows.Forms;

namespace BusMap_LTDT
{
    // Cửa sổ riêng hiển thị "Chi tiết cách đi". Bảng chi tiết (danh sách bước + nút Sao chép)
    // vẫn do frmMain quản lý; form này chỉ là nơi chứa, đóng lại thì chỉ ẩn đi để giữ nguyên nội dung.
    public class StepsForm : Form
    {
        public StepsForm(Panel content)
        {
            Text = "Chi tiết cách đi";
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 9F);
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            MinimizeBox = false;
            MaximizeBox = true;
            Size = new Size(460, 560);
            MinimumSize = new Size(360, 320);
            BackColor = Color.FromArgb(248, 250, 252);

            content.Dock = DockStyle.Fill;
            content.Visible = true;
            Controls.Add(content);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Bấm X thì chỉ ẩn; khi cả chương trình đóng thì cho đóng thật
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
                return;
            }
            base.OnFormClosing(e);
        }

        // Hiện cạnh cửa sổ chính (lần đầu), các lần sau giữ vị trí người dùng đã kéo tới
        public void ShowNear(Form owner)
        {
            if (!Visible)
            {
                if (!positioned && owner != null)
                {
                    Rectangle r = owner.Bounds;
                    Rectangle wa = Screen.FromControl(owner).WorkingArea;
                    int x = Math.Min(r.Right - Width - 24, wa.Right - Width);
                    int y = Math.Min(r.Bottom - Height - 48, wa.Bottom - Height);
                    Location = new Point(Math.Max(wa.Left, x), Math.Max(wa.Top, y));
                    positioned = true;
                }
                Show(owner);
            }
            else
            {
                if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
                Activate();
            }
        }

        private bool positioned;
    }
}
