using System;
using System.Drawing;
using System.Windows.Forms;

namespace BusMap_LTDT.Forms
{
    // Cửa sổ riêng hiển thị "Chi tiết cách đi". Giao diện nằm trong StepsForm.Designer.cs.
    // frmMain đổ các bước vào List và vẽ từng dòng; nút "Sao chép" báo lại qua sự kiện CopyRequested.
    // Bấm X thì chỉ ẩn để giữ nguyên nội dung.
    public partial class StepsForm : Form
    {
        public event EventHandler CopyRequested;

        public StepsForm()
        {
            InitializeComponent();
        }

        public ListBox List { get { return lstSteps; } }

        private void lnkCopy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (CopyRequested != null) CopyRequested(this, EventArgs.Empty);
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
