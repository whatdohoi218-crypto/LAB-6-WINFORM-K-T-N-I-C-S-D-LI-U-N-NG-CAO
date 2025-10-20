using System;
using System.Windows.Forms;

namespace NguyenTai_QuanLyBanSach
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // ✅ Đây là form chính khi chạy chương trình
            Application.Run(new Form2());
        }
    }
}
