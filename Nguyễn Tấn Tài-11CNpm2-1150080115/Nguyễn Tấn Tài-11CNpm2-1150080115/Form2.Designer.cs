using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NguyenTai_QuanLyBanSach
{
    partial class Form2
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new Container();
            this.SuspendLayout();
            // 
            // Form2
            // 
            this.ClientSize = new Size(850, 450);
            this.Name = "Form2";
            this.Text = "Quản lý Nhà Xuất Bản - Lab 6";
            this.ResumeLayout(false);
        }
        #endregion
    }
}
