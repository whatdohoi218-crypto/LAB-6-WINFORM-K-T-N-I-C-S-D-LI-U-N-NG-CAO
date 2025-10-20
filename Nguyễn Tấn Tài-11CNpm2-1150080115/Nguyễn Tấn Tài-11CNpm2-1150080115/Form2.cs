using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace NguyenTai_QuanLyBanSach
{
    public partial class Form2 : Form
    {
        // === Khai báo control ===
        ListView lsvDanhSach;
        TextBox txtMaXB, txtTenXB, txtDiaChi;
        Button btnThem, btnSua, btnXoa, btnRefresh;

        // === Chuỗi kết nối ===
        string strCon = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuanLyBanSach;Integrated Security=True;";
        SqlConnection sqlCon;

        public Form2()
        {
            InitializeComponent(); // cần có hàm này để form chạy
            TaoGiaoDien();
        }

        private void TaoGiaoDien()
        {
            this.Text = "Quản lý Nhà Xuất Bản - Lab 6";
            this.Size = new Size(850, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10);

            // --- Khởi tạo control ---
            lsvDanhSach = new ListView()
            {
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Width = 500,
                Height = 300,
                Location = new Point(20, 20)
            };
            lsvDanhSach.Columns.Add("Mã XB", 100);
            lsvDanhSach.Columns.Add("Tên XB", 200);
            lsvDanhSach.Columns.Add("Địa chỉ", 180);
            lsvDanhSach.SelectedIndexChanged += LsvDanhSach_SelectedIndexChanged;

            Label lblMa = new Label() { Text = "Mã XB:", Location = new Point(550, 40) };
            txtMaXB = new TextBox() { Location = new Point(620, 35), Width = 180 };

            Label lblTen = new Label() { Text = "Tên XB:", Location = new Point(550, 90) };
            txtTenXB = new TextBox() { Location = new Point(620, 85), Width = 180 };

            Label lblDiaChi = new Label() { Text = "Địa chỉ:", Location = new Point(550, 140) };
            txtDiaChi = new TextBox() { Location = new Point(620, 135), Width = 180 };

            btnThem = new Button() { Text = "Thêm", Location = new Point(550, 200), Width = 100 };
            btnSua = new Button() { Text = "Sửa", Location = new Point(670, 200), Width = 100 };
            btnXoa = new Button() { Text = "Xóa", Location = new Point(550, 250), Width = 100 };
            btnRefresh = new Button() { Text = "Làm mới", Location = new Point(670, 250), Width = 100 };

            // Gắn sự kiện click
            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnRefresh.Click += BtnRefresh_Click;

            // --- Thêm control vào Form ---
            this.Controls.Add(lsvDanhSach);
            this.Controls.Add(lblMa);
            this.Controls.Add(txtMaXB);
            this.Controls.Add(lblTen);
            this.Controls.Add(txtTenXB);
            this.Controls.Add(lblDiaChi);
            this.Controls.Add(txtDiaChi);
            this.Controls.Add(btnThem);
            this.Controls.Add(btnSua);
            this.Controls.Add(btnXoa);
            this.Controls.Add(btnRefresh);

            this.Load += Form2_Load;
            this.FormClosing += Form2_FormClosing;
        }

        // === HÀM KẾT NỐI ===
        private void MoKetNoi()
        {
            if (sqlCon == null)
                sqlCon = new SqlConnection(strCon);
            if (sqlCon.State == ConnectionState.Closed)
                sqlCon.Open();
        }

        private void DongKetNoi()
        {
            if (sqlCon != null && sqlCon.State == ConnectionState.Open)
                sqlCon.Close();
        }

        // === HIỂN THỊ DANH SÁCH ===
        private void hienThiDanhSachXB()
        {
            try
            {
                MoKetNoi();
                using (SqlCommand cmd = new SqlCommand("hienThiXB", sqlCon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader reader = cmd.ExecuteReader();

                    lsvDanhSach.Items.Clear();
                    while (reader.Read())
                    {
                        ListViewItem lvi = new ListViewItem(reader.GetString(0).Trim());
                        lvi.SubItems.Add(reader.GetString(1));
                        lvi.SubItems.Add(reader.GetString(2));
                        lsvDanhSach.Items.Add(lvi);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị: " + ex.Message);
            }
        }

        private void hienThiChiTietXB(string maXB)
        {
            try
            {
                MoKetNoi();
                using (SqlCommand cmd = new SqlCommand("hienThiChiTietXB", sqlCon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@maXB", maXB);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtMaXB.Text = reader.GetString(0).Trim();
                        txtTenXB.Text = reader.GetString(1);
                        txtDiaChi.Text = reader.GetString(2);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị chi tiết: " + ex.Message);
            }
        }

        // === SỰ KIỆN ===
        private void Form2_Load(object sender, EventArgs e)
        {
            hienThiDanhSachXB();
        }

        private void LsvDanhSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvDanhSach.SelectedItems.Count == 0) return;
            hienThiChiTietXB(lsvDanhSach.SelectedItems[0].Text);
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try
            {
                MoKetNoi();
                SqlCommand cmd = new SqlCommand("ThemDuLieu", sqlCon);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@maXB", txtMaXB.Text.Trim());
                cmd.Parameters.AddWithValue("@tenXB", txtTenXB.Text.Trim());
                cmd.Parameters.AddWithValue("@diaChi", txtDiaChi.Text.Trim());
                int kq = cmd.ExecuteNonQuery();
                if (kq > 0)
                {
                    MessageBox.Show("Thêm thành công!");
                    hienThiDanhSachXB();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            try
            {
                MoKetNoi();
                SqlCommand cmd = new SqlCommand("SuaDuLieu", sqlCon);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@maXB", txtMaXB.Text.Trim());
                cmd.Parameters.AddWithValue("@tenXB", txtTenXB.Text.Trim());
                cmd.Parameters.AddWithValue("@diaChi", txtDiaChi.Text.Trim());
                int kq = cmd.ExecuteNonQuery();
                if (kq > 0)
                {
                    MessageBox.Show("Sửa thành công!");
                    hienThiDanhSachXB();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xóa mục này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No)
                return;
            try
            {
                MoKetNoi();
                SqlCommand cmd = new SqlCommand("XoaDuLieu", sqlCon);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@maXB", txtMaXB.Text.Trim());
                int kq = cmd.ExecuteNonQuery();
                if (kq > 0)
                {
                    MessageBox.Show("Xóa thành công!");
                    hienThiDanhSachXB();
                    txtMaXB.Clear(); txtTenXB.Clear(); txtDiaChi.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            hienThiDanhSachXB();
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            DongKetNoi();
        }
    }
}

