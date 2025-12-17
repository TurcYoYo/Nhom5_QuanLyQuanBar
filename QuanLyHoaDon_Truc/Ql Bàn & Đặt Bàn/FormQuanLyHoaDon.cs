using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Ql_Bàn___Đặt_Bàn;
using Ql_Bàn___Đặt_Bàn.Database;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using DataTable = System.Data.DataTable;

namespace Ql_Bàn___Đặt_Bàn
{
    public partial class FormQuanLyHoaDon : Form
    {
        //private string connectionString;
        private string maBanHienTai = "";
        private decimal tongTien = 0;
        //private string MaNV = "";
        //private string MaQuyen = "";
        //private bool IsAdmin = false;

        // Biến cho in ấn
        private PrintDocument printDocument;
        private DataTable dataHoaDon;
        private string tenKhachHangIn = "";
        private string sdtKhachHangIn = "";
        private string tenNhanVienIn = "";

        public FormQuanLyHoaDon()/*(string userName, string userRole)*/
        {
            InitializeComponent();
            //connectionString = "Data Source=26.71.28.188\\MSSQL16SERVER;Initial Catalog=QuanLyQuanBar";
            //// Lấy thông tin từ SessionInfo
            //currentUser  = SessionInfo.MaNV;        // Hoặc SessionInfo.TenNV tùy nhu cầu
            //maQuyen  = SessionInfo.SessionInfo.MaQuyen;
            //isQuanLy  = SessionInfo.IsAdmin;        // Hoặc (SessionInfo.SessionInfo.MaQuyen == "Q01")
            if (string.IsNullOrEmpty(SessionInfo.MaNV))
            {
                MessageBox.Show("Chưa đăng nhập! Vui lòng đăng nhập lại.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            printDocument = new PrintDocument();
            printDocument.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);
        }

        //private string GetConnectionString()
        //{
        //    // Kiểm tra xem đã đăng nhập chưa
        //    if (string.IsNullOrEmpty(SessionInfo.MaNV))
        //    {
        //        throw new Exception("Chưa đăng nhập! Vui lòng đăng nhập lại.");
        //    }

        //    // Sử dụng connection string từ DatabaseConnection
        //    using (var conn = DatabaseConnection.GetConnection())
        //    {
        //        return conn.ConnectionString;
        //    }
        //}

        private void FormQuanLyBan_Load_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(SessionInfo.MaNV))
                {
                    MessageBox.Show("Chưa đăng nhập! Vui lòng đăng nhập lại.",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                // ... (các code khác giữ nguyên)

                // Load dữ liệu
                PhanQuyenTheoUser();
                LoadComboBoxTrangThai();
                LoadComboBoxNhanVien();
                LoadComboBoxKhachHang();  // Load danh sách KH
                LoadDanhSachBan();        // Load bàn với thông tin KH
                LoadDanhSachMon();
                LamMoiForm();

                // Hiển thị thông tin user
                string tenQuyen = SessionInfo.MaQuyen == "Q01" ? "Quản lý" :
                             SessionInfo.MaQuyen == "Q02" ? "Phục vụ" :
                             SessionInfo.MaQuyen == "Q03" ? "Thu ngân" : "Nhân viên";

                this.Text = $"QUẢN LÝ QUÁN BAR - {tenQuyen} - Nhân viên: {SessionInfo.TenNV}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo form: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       

        #region PHÂN QUYỀN
        private void PhanQuyenTheoUser()
        {



            btnThemMoi.Visible = false;
            btnXoaBan.Visible = false;
            btnThemMon.Visible = false;
            btnXoaMon.Visible = false;
            btnThanhToan.Visible = false;
            btnGopBan.Visible = false;
            btnThongKe.Visible = false;
            btnCapNhat.Visible = false;
            btnLamMoi.Visible = false;

            // =============================================
            // QUYỀN QUẢN LÝ (Q01) - Full quyền
            // =============================================
            if (SessionInfo.MaQuyen == "Q01" || SessionInfo.IsAdmin)
            {

                btnThemMoi.Visible = true;
                btnThemMoi.Enabled = true;
                btnXoaBan.Visible = true;
                btnXoaBan.Enabled = true;
                btnThemMon.Visible = true;
                btnThemMon.Enabled = true;
                btnXoaMon.Visible = true;
                btnXoaMon.Enabled = true;
                btnThanhToan.Visible = true;
                btnThanhToan.Enabled = true;
                btnGopBan.Visible = true;
                btnGopBan.Enabled = true;
                btnThongKe.Visible = true;
                btnThongKe.Enabled = true;
                btnCapNhat.Visible = true;
                btnCapNhat.Enabled = true;
                btnLamMoi.Visible = true;
                btnLamMoi.Enabled = true;

                cboNhanVien.Enabled = true;
                
            }
            // =============================================
            // QUYỀN PHỤC VỤ (Q02)
            // =============================================
            else if (SessionInfo.MaQuyen == "Q02")
            {
                // ⭐ CHO PHÉP XEM VÀ THÊM MÓN
                btnThemMon.Visible = true;
                btnThemMon.Enabled = true;

                btnXoaMon.Visible = true;
                btnXoaMon.Enabled = true;

                btnCapNhat.Visible = true;
                btnCapNhat.Enabled = true;

                btnLamMoi.Visible = true;
                btnLamMoi.Enabled = true;

                cboNhanVien.Enabled = false;
                try
                {
                    cboNhanVien.SelectedValue = SessionInfo.MaNV;
                }
                catch { }
            }
            // =============================================
            // QUYỀN THU NGÂN (Q03)
            // =============================================
            else if (SessionInfo.MaQuyen == "Q03")
            {
                // CHỈ HIỂN THỊ CÁC NÚT ĐƯỢC PHÉP
                btnThanhToan.Visible = true;
                btnThanhToan.Enabled = true;
                btnThanhToan.BringToFront();

                
                btnLamMoi.Visible = true;
                btnLamMoi.Enabled = true;

                btnThongKe.Visible = false;
                btnThongKe.Enabled = false;

               



                cboNhanVien.Enabled = false;
                try
                {
                    cboNhanVien.SelectedValue = SessionInfo.MaNV;
                }
                catch { }
            }
            // =============================================
            // QUYỀN KHÁC (NV02, NV04, v.v.) - QUYỀN CƠ BẢN
            // =============================================
            else
            {

              

                btnThemMon.Visible = true;
                btnThemMon.Enabled = true;

                btnXoaMon.Visible = true;
                btnXoaMon.Enabled = true;

               

                btnCapNhat.Visible = true;
                btnCapNhat.Enabled = true;

                btnLamMoi.Visible = true;
                btnLamMoi.Enabled = true;

                btnThanhToan.Visible = true;
                btnThanhToan.Enabled = true;

                cboNhanVien.Enabled = false;

                
            }
        }
        #endregion

        #region LOAD DỮ LIỆU
        private void LoadComboBox()
        {
            LoadComboBoxNhanVien();
            LoadComboBoxKhachHang();
            LoadComboBoxTrangThai();
        }

        private void LoadComboBoxNhanVien()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();
                    var query = @"SELECT MaNV, TenNV FROM NhanVien 
                                WHERE MaQuyen IN ('Q01','Q02','Q03') ORDER BY TenNV";
                    var query1 = @"SELECT * FROM vw_ThongTinCaNhan WHERE MaQuyen IN ('Q01','Q02','Q03') ORDER BY TenNV";
                    var da = new SqlDataAdapter(query1, conn);
                    var dt = new DataTable();
                    da.Fill(dt);

                    cboNhanVien.DataSource = dt;
                    cboNhanVien.DisplayMember = "TenNV";
                    cboNhanVien.ValueMember = "MaNV";
                    cboNhanVien.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải nhân viên: " + ex.Message);
            }
        }

        private void LoadComboBoxKhachHang()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    var query = @"SELECT 
                    MaKH, 
                    TenKH + ' - ' + SDT as DisplayInfo, 
                    TenKH, 
                    SDT 
                FROM KhachHang 
                ORDER BY TenKH";

                    var da = new SqlDataAdapter(query, conn);
                    var dt = new DataTable();
                    da.Fill(dt);

                    cboKhachHang.DataSource = dt;
                    cboKhachHang.DisplayMember = "DisplayInfo";
                    cboKhachHang.ValueMember = "MaKH";
                    cboKhachHang.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách khách hàng: " + ex.Message);
            }
        }

        private void LoadComboBoxTrangThai()
        {
            cboTrangThai.Items.AddRange(new object[] {
                //"Trống", "Có khách", "Đã đặt", "Đã thanh toán", "Đang dọn"
            });
        }

        private System.Windows.Forms.Button TaoBanButton(string maBan, string trangThai, string tenKH = "")
        {
            var btn = new System.Windows.Forms.Button
            {
                Text = $"{maBan}\n({trangThai})" +
                       (string.IsNullOrEmpty(tenKH) ? "" : $"\n{tenKH}"),
                Size = new Size(90, 75), // Tăng kích thước để hiển thị tên KH
                Margin = new Padding(3),
                Font = new System.Drawing.Font("Arial", 8, FontStyle.Bold),
                Tag = maBan,
                FlatStyle = FlatStyle.Flat,
                BackColor = GetColorByStatus(trangThai)
            };

            btn.FlatAppearance.BorderColor = Color.Blue;
            btn.FlatAppearance.BorderSize = 0;

            // Nếu có tên KH, thêm tooltip
            if (!string.IsNullOrEmpty(tenKH))
            {
                btn.MouseHover += (s, e) =>
                {
                    System.Windows.Forms.ToolTip toolTip = new System.Windows.Forms.ToolTip();
                    toolTip.SetToolTip(btn, $"Khách hàng: {tenKH}\nBàn: {maBan}\nTrạng thái: {trangThai}");
                };
            }

            return btn;
        }

        private void LoadDanhSachBan()
        {
            try
            {
                flpTatCa.Controls.Clear();
                flpTrong.Controls.Clear();
                flpCoKhach.Controls.Clear();

                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();

                    // ⭐ MỌI NGƯỜI ĐỀU ĐƯỢC XEM DANH SÁCH BÀN
                    string query = @"SELECT 
                b.MaBan, 
                b.TrangThaiBan,
                CASE 
                    WHEN b.TrangThaiBan IN (N'Có khách', N'Đã đặt') THEN kh.TenKH
                    ELSE N''
                END as TenKH
            FROM Ban b 
            LEFT JOIN DatBan db ON b.MaDatBan = db.MaDatBan 
            LEFT JOIN KhachHang kh ON db.MaKH = kh.MaKH 
            ORDER BY b.MaBan";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string maBan = reader["MaBan"].ToString().Trim();
                        string trangThai = reader["TrangThaiBan"].ToString().Trim();
                        string tenKH = reader["TenKH"].ToString().Trim();

                        // Hiển thị tên khách hàng khi bàn có khách
                        string displayText = $"{maBan}\n({trangThai})";
                        if (!string.IsNullOrEmpty(tenKH) &&
                            trangThai != "Trống" &&
                            trangThai != "Đã thanh toán" &&
                            trangThai != "Đang dọn")
                        {
                            displayText += $"\n{tenKH}";
                        }

                        // Tạo button cho Tab "Tất cả"
                        System.Windows.Forms.Button btnTatCa = new System.Windows.Forms.Button
                        {
                            Text = displayText,
                            Size = new Size(90, 75),
                            Margin = new Padding(3),
                            Font = new System.Drawing.Font("Arial", 8, FontStyle.Bold),
                            Tag = maBan,
                            FlatStyle = FlatStyle.Flat,
                            BackColor = GetColorByStatus(trangThai)
                        };

                        btnTatCa.FlatAppearance.BorderColor = Color.Blue;
                        btnTatCa.FlatAppearance.BorderSize = 0;
                        btnTatCa.Click += BtnBan_Click;

                        flpTatCa.Controls.Add(btnTatCa);

                        // Phân loại theo trạng thái
                        if (trangThai == "Trống")
                        {
                            System.Windows.Forms.Button btnTrong = new System.Windows.Forms.Button
                            {
                                Text = displayText,
                                Size = new Size(90, 75),
                                Margin = new Padding(3),
                                Font = new System.Drawing.Font("Arial", 8, FontStyle.Bold),
                                Tag = maBan,
                                FlatStyle = FlatStyle.Flat,
                                BackColor = GetColorByStatus(trangThai)
                            };
                            btnTrong.FlatAppearance.BorderColor = Color.Blue;
                            btnTrong.FlatAppearance.BorderSize = 0;
                            btnTrong.Click += BtnBan_Click;
                            flpTrong.Controls.Add(btnTrong);
                        }
                        else if (trangThai == "Có khách" || trangThai == "Đã đặt")
                        {
                            System.Windows.Forms.Button btnCoKhach = new System.Windows.Forms.Button
                            {
                                Text = displayText,
                                Size = new Size(90, 75),
                                Margin = new Padding(3),
                                Font = new System.Drawing.Font("Arial", 8, FontStyle.Bold),
                                Tag = maBan,
                                FlatStyle = FlatStyle.Flat,
                                BackColor = GetColorByStatus(trangThai)
                            };
                            btnCoKhach.FlatAppearance.BorderColor = Color.Blue;
                            btnCoKhach.FlatAppearance.BorderSize = 0;
                            btnCoKhach.Click += BtnBan_Click;
                            flpCoKhach.Controls.Add(btnCoKhach);
                        }
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi tải danh sách bàn: {ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool KiemTraTrangThaiBanHopLe(string maBan, params string[] trangThaiChoPhep)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    var cmd = new SqlCommand("SELECT TrangThaiBan FROM Ban WHERE MaBan = @MaBan", conn);
                    cmd.Parameters.AddWithValue("@MaBan", maBan);
                    var trangThai = cmd.ExecuteScalar()?.ToString();

                    return trangThaiChoPhep.Contains(trangThai);
                }
            }
            catch
            {
                return false;
            }
        }
        private void ThemLabelKhongCoDuLieu(FlowLayoutPanel panel, string message)
        {
            // SỬA LỖI Ở ĐÂY: Sử dụng System.Windows.Forms.Label
            System.Windows.Forms.Label lbl = new System.Windows.Forms.Label(); // Đây mới là Label đúng
            lbl.Text = message;
            lbl.AutoSize = true;
            lbl.Font = new System.Drawing.Font("Arial", 10, FontStyle.Italic);
            lbl.ForeColor = Color.Gray;
            lbl.Margin = new Padding(10);
            panel.Controls.Add(lbl);
        }

        private System.Windows.Forms.Button TaoBanButton(string maBan, string trangThai)
        {
            var btn = new System.Windows.Forms.Button
            {
                Text = $"{maBan}\n({trangThai})",
                Size = new Size(80, 65),
                Margin = new Padding(3),
                Font = new System.Drawing.Font("Arial", 9, FontStyle.Bold),
                Tag = maBan,
                FlatStyle = FlatStyle.Flat,
                BackColor = GetColorByStatus(trangThai)
            };

            btn.FlatAppearance.BorderColor = Color.Blue;
            btn.FlatAppearance.BorderSize = 0;

            return btn;
        }

        private Color GetColorByStatus(string trangThai)
        {
            switch (trangThai)
            {
                case "Trống": return Color.LightGreen;
                case "Có khách": return Color.LightCoral;
                case "Đã đặt": return Color.Orange;
                case "Đang dọn": return Color.Yellow;
                case "Đã thanh toán": return Color.LightBlue;
                default: return Color.White;
            }
        }

        private void LoadDanhSachMon()
        {
            try
            {
                // ✅ XÓA CONTROLS CŨ
                flpChucNang.Controls.Clear();

                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();
                    

                    string query = @"SELECT k.MaMon, k.TenMon, k.Gia
                           FROM Kho k
                            ORDER BY k.TenMon";
                    //WHERE k.SoLuongTon > 0
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    int count = 0;

                    while (reader.Read())
                    {
                        string maMon = reader["MaMon"].ToString().Trim();
                        string tenMon = reader["TenMon"].ToString().Trim();
                        decimal giaMon = reader["Gia"] != DBNull.Value ? Convert.ToDecimal(reader["Gia"]) : 0;

                        System.Windows.Forms.Button btnMon = new System.Windows.Forms.Button();
                        btnMon.Text = tenMon + "\n" + giaMon.ToString("N0") + " đ";
                        btnMon.Size = new Size(115, 60);
                        btnMon.Margin = new Padding(3);
                        btnMon.Font = new System.Drawing.Font("Arial", 9, FontStyle.Bold);
                        btnMon.BackColor = Color.LightBlue;
                        btnMon.ForeColor = Color.Black;
                        btnMon.Tag = maMon;
                        btnMon.Click += BtnMon_Click;

                        flpChucNang.Controls.Add(btnMon);
                        count++;
                    }

                    reader.Close();

                    // ✅ HIỂN THỊ THÔNG BÁO NẾU KHÔNG CÓ MÓN
                    if (count == 0)
                    {
                        System.Windows.Forms.Label lblEmpty = new System.Windows.Forms.Label();
                        lblEmpty.Text = "Không có món nào trong menu\nhoặc tất cả đã hết hàng";
                        lblEmpty.AutoSize = true;
                        lblEmpty.Font = new System.Drawing.Font("Arial", 10, FontStyle.Italic);
                        lblEmpty.ForeColor = Color.Red;
                        lblEmpty.Margin = new Padding(10);
                        flpChucNang.Controls.Add(lblEmpty);
                    }

                    // ✅ LOG ĐỂ DEBUG
                    Debug.WriteLine($"LoadDanhSachMon: Đã load {count} món");
                    Console.WriteLine($"LoadDanhSachMon: Đã load {count} món");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Lỗi LoadDanhSachMon: " + ex.Message);
                MessageBox.Show("Lỗi tải menu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //private void LoadThongTinBan(string maBan)
        //{
        //    try
        //    {
        //        using (var conn = DatabaseConnection.GetConnection())
        //        {
        //            if (conn.State != ConnectionState.Open)
        //                conn.Open();
        //            var query = @"SELECT b.MaBan, b.TrangThaiBan, b.MaNV, db.MaKH,
        //            db.NgayDat, kh.TenKH, kh.SDT, b.TongTien, b.NgayThanhToan
        //            FROM Ban b
        //            LEFT JOIN DatBan db ON b.MaDatBan = db.MaDatBan
        //            LEFT JOIN KhachHang kh ON db.MaKH = kh.MaKH
        //            WHERE b.MaBan = @MaBan";

        //            var cmd = new SqlCommand(query, conn);
        //            cmd.Parameters.AddWithValue("@MaBan", maBan);
        //            var reader = cmd.ExecuteReader();

        //            if (reader.Read())
        //            {
        //                txtMaBan.Text = reader["MaBan"].ToString();

        //                // Cập nhật combobox trạng thái
        //                var trangThai = reader["TrangThaiBan"].ToString();
        //                cboTrangThai.SelectedItem = trangThai;

        //                // Hiển thị thông báo nếu đã thanh toán
        //                if (trangThai == "Đã thanh toán")
        //                {
        //                    MessageBox.Show("Bàn này đã thanh toán!", "Thông báo",
        //                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
        //                }

        //                // ... phần còn lại giữ nguyên
        //            }
        //            reader.Close();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Lỗi tải thông tin bàn: " + ex.Message);
        //    }
        //}
        private void LoadThongTinBan(string maBan)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    var query = @"SELECT b.MaBan, b.TrangThaiBan, b.MaNV, db.MaKH, db.NgayDat, 
                         kh.TenKH, kh.SDT, b.TongTien, b.NgayThanhToan, b.MaDatBan
                         FROM Ban b 
                         LEFT JOIN DatBan db ON b.MaDatBan = db.MaDatBan 
                         LEFT JOIN KhachHang kh ON db.MaKH = kh.MaKH 
                         WHERE b.MaBan = @MaBan";

                    var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaBan", maBan);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string maBanValue = reader["MaBan"].ToString();
                            string trangThai = reader["TrangThaiBan"].ToString();

                            // Reset controls trước
                            txtMaBan.Text = maBanValue;
                            cboTrangThai.SelectedItem = trangThai;
                            cboKhachHang.SelectedIndex = -1;
                            txtSDT.Clear();
                            cboNhanVien.SelectedIndex = -1;
                            //txtTongTien.Clear();

                            // ⭐⭐ HIỂN THỊ THÔNG TIN CHO TẤT CẢ TRẠNG THÁI
                            object maNVValue = reader["MaNV"];
                            object maKHValue = reader["MaKH"];
                            object ngayDatValue = reader["NgayDat"];
                            object tenKHValue = reader["TenKH"];
                            object sdtValue = reader["SDT"];
                            object tongTienValue = reader["TongTien"];
                            object maDatBanValue = reader["MaDatBan"];

                            if (ngayDatValue != DBNull.Value)
                            {
                                dtpNgayDat.Value = Convert.ToDateTime(ngayDatValue);
                            }

                            // Hiển thị khách hàng nếu có
                            if (maDatBanValue != DBNull.Value && maKHValue != DBNull.Value)
                            {
                                string maKH = maKHValue.ToString();
                                try
                                {
                                    cboKhachHang.SelectedValue = maKH;
                                }
                                catch { }

                                string tenKH = tenKHValue?.ToString() ?? "Khách lẻ";
                                string sdt = sdtValue?.ToString() ?? "";
                                txtSDT.Text = sdt;

                                // ⭐ BỎ THÔNG BÁO "ĐÃ ĐẶT"
                            }

                            // Hiển thị nhân viên phụ trách 
                            if (maNVValue != DBNull.Value)
                            {
                                try
                                {
                                    cboNhanVien.SelectedValue = maNVValue.ToString();
                                }
                                catch { }
                            }

                            // Hiển thị tổng tiền 
                            if (tongTienValue != DBNull.Value)
                            {
                                decimal tongTien = Convert.ToDecimal(tongTienValue);
                                //txtTongTien.Text = tongTien.ToString("N0") + " đ";
                            }

                            // ⭐ BỎ THÔNG BÁO "ĐÃ THANH TOÁN"
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // ⭐ CHỈ GHI LOG - KHÔNG HIỂN THỊ THÔNG BÁO
                Console.WriteLine("Lỗi tải thông tin bàn: " + ex.Message);
                Debug.WriteLine("Lỗi tải thông tin bàn: " + ex.Message);
            }
        }
        #endregion

        private bool KiemTraQuyenCapNhatBan(string maBan, string trangThaiHienTai, out bool canUpdateWithWarning)
        {
            canUpdateWithWarning = false;

            if (SessionInfo.MaQuyen == "Q01" || SessionInfo.IsAdmin)
            {
                return true;
            }
            else if (SessionInfo.MaQuyen == "Q02") // Phục vụ
            {
                if (trangThaiHienTai == "Trống" || trangThaiHienTai == "Đang dọn")
                {
                    return true;
                }
                else
                {
                    try
                    {
                        using (var conn = DatabaseConnection.GetConnection())
                        {
                            if (conn.State == ConnectionState.Closed)
                                conn.Open();

                            var checkCmd = new SqlCommand(
                                "SELECT MaNV FROM Ban WHERE MaBan = @MaBan AND MaNV = @MaNV", conn);
                            checkCmd.Parameters.AddWithValue("@MaBan", maBan);
                            checkCmd.Parameters.AddWithValue("@MaNV", SessionInfo.MaNV);

                            var result = checkCmd.ExecuteScalar();
                            if (result != null)
                            {
                                return true; // Là nhân viên phụ trách
                            }
                            else
                            {
                                // Không phải nhân viên phụ trách, nhưng vẫn cho cập nhật với cảnh báo
                                canUpdateWithWarning = true;
                                return false;
                            }
                        }
                    }
                    catch
                    {
                        return false;
                    }
                }
            }

            return false;
        }
        #region XỬ LÝ SỰ KIỆN BÀN VÀ MÓN
        private void BtnBan_Click(object sender, EventArgs e)
        {
            if (sender is System.Windows.Forms.Button btn)
            {
                maBanHienTai = btn.Tag.ToString();
                lblBanDangChon.Text = "Bàn đang chọn: " + maBanHienTai;

                LoadChiTietHoaDon(maBanHienTai);
                LoadThongTinBan(maBanHienTai);

                // Highlight button được chọn
                foreach (Control c in flpTatCa.Controls.OfType<System.Windows.Forms.Button>())
                    ((System.Windows.Forms.Button)c).FlatAppearance.BorderSize = 0;

                btn.FlatAppearance.BorderSize = 3;
                btn.FlatAppearance.BorderColor = Color.Blue;
            }
        }


        private void BtnMon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maBanHienTai))
            {
                MessageBox.Show("Vui lòng chọn bàn trước!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (sender is System.Windows.Forms.Button btn)
            {
                var maMon = btn.Tag.ToString();
                ThemMonVaoHoaDon(maMon); 
            }
        }
        private void ThemMonVaoHoaDon(string maMon)
        {
            if (string.IsNullOrEmpty(maBanHienTai))
            {
                MessageBox.Show("Vui lòng chọn bàn trước!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    // KIỂM TRA TRẠNG THÁI BÀN
                    var checkTrangThaiCmd = new SqlCommand(
                        "SELECT TrangThaiBan FROM Ban WHERE MaBan = @MaBan", conn);
                    checkTrangThaiCmd.Parameters.AddWithValue("@MaBan", maBanHienTai);
                    var trangThai = checkTrangThaiCmd.ExecuteScalar()?.ToString();

                    if (trangThai != "Trống" && trangThai != "Đã đặt" && trangThai != "Có khách")
                    {
                        MessageBox.Show(
                            $"Không thể thêm món!\n\nBàn đang ở trạng thái: {trangThai}",
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // KIỂM TRA MÓN
                    var checkKhoCmd = new SqlCommand(
                        "SELECT TenMon, SoLuongTon, Gia FROM Kho WHERE MaMon = @MaMon", conn);
                    checkKhoCmd.Parameters.AddWithValue("@MaMon", maMon);

                    string tenMon = "";
                    int soLuongTon = 0;
                    decimal gia = 0;

                    using (var reader = checkKhoCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            tenMon = reader["TenMon"].ToString();
                            soLuongTon = Convert.ToInt32(reader["SoLuongTon"]);
                            gia = Convert.ToDecimal(reader["Gia"]);
                        }
                        else
                        {
                            MessageBox.Show("Món không tồn tại!", "Lỗi");
                            return;
                        }
                    }

                    if (soLuongTon <= 0)
                    {
                        MessageBox.Show($"Món '{tenMon}' đã hết hàng!", "Lỗi");
                        LoadDanhSachMon(); // Load lại menu
                        return;
                    }

                    // KIỂM TRA ĐÃ CÓ TRONG HÓA ĐƠN
                    var checkMonCmd = new SqlCommand(
                        "SELECT SoLuong FROM ChiTietHD WHERE MaBan = @MaBan AND MaMon = @MaMon", conn);
                    checkMonCmd.Parameters.AddWithValue("@MaBan", maBanHienTai);
                    checkMonCmd.Parameters.AddWithValue("@MaMon", maMon);
                    var currentQty = checkMonCmd.ExecuteScalar();

                    if (currentQty != null)
                    {
                        int soLuongHienTai = Convert.ToInt32(currentQty);
                        if (soLuongHienTai + 1 > soLuongTon)
                        {
                            MessageBox.Show($"Không đủ hàng! Đã order: {soLuongHienTai}, Tồn: {soLuongTon}", "Lỗi");
                            return;
                        }

                        var updateCmd = new SqlCommand(
                            "UPDATE ChiTietHD SET SoLuong = SoLuong + 1 WHERE MaBan = @MaBan AND MaMon = @MaMon", conn);
                        updateCmd.Parameters.AddWithValue("@MaBan", maBanHienTai);
                        updateCmd.Parameters.AddWithValue("@MaMon", maMon);
                        updateCmd.ExecuteNonQuery();
                    }
                    else
                    {
                        var insertCmd = new SqlCommand(
                            "INSERT INTO ChiTietHD (MaMon, MaBan, SoLuong) VALUES (@MaMon, @MaBan, 1)", conn);
                        insertCmd.Parameters.AddWithValue("@MaMon", maMon);
                        insertCmd.Parameters.AddWithValue("@MaBan", maBanHienTai);
                        insertCmd.ExecuteNonQuery();
                    }

                    // CẬP NHẬT TRẠNG THÁI BÀN
                    if (trangThai == "Trống")
                    {
                        var updateBanCmd = new SqlCommand(
                            "UPDATE Ban SET TrangThaiBan = N'Có khách', MaNV = @MaNV WHERE MaBan = @MaBan", conn);
                        updateBanCmd.Parameters.AddWithValue("@MaBan", maBanHienTai);
                        updateBanCmd.Parameters.AddWithValue("@MaNV",
                            cboNhanVien.SelectedValue ?? (object)SessionInfo.MaNV);
                        updateBanCmd.ExecuteNonQuery();
                    }

                    // TRỪ TỒN KHO
                    var updateKhoCmd = new SqlCommand(
                        "UPDATE Kho SET SoLuongTon = SoLuongTon - 1 WHERE MaMon = @MaMon", conn);
                    updateKhoCmd.Parameters.AddWithValue("@MaMon", maMon);
                    updateKhoCmd.ExecuteNonQuery();

                    // THÔNG BÁO
                    MessageBox.Show($"✅ Đã thêm: {tenMon} - {gia:N0} đ", "Thành công");

                    // ⭐⭐ LÀM MỚI - QUAN TRỌNG ⭐⭐
                    LoadChiTietHoaDon(maBanHienTai);
                    LoadDanhSachBan();
                    LoadThongTinBan(maBanHienTai);
                    LoadDanhSachMon(); // ✅ LOAD LẠI MENU
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi");
                LoadDanhSachMon(); // ✅ LOAD LẠI MENU NGAY CẢ KHI LỖI
            }
        }

        private void LoadChiTietHoaDon(string maBan)
        {
            try
            {
                // Clear dữ liệu trước
                dgvHoaDon.DataSource = null;
                //txtTongTien.Text = "0 đ";
                lblBanDangChon.Text = $"Bàn đang chọn: {maBan}";

                if (string.IsNullOrEmpty(maBan))
                {
                    return;
                }

                using (var conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    // ⭐⭐ LOAD CHI TIẾT HÓA ĐƠN TRỰC TIẾP - KHÔNG KIỂM TRA GÌ CẢ
                    var query = @"SELECT 
                k.TenMon AS 'Tên Món', 
                ct.SoLuong AS 'Số Lượng', 
                k.Gia AS 'Đơn Giá',
                (ct.SoLuong * k.Gia) AS 'Thành Tiền'
            FROM ChiTietHD ct
            INNER JOIN Kho k ON ct.MaMon = k.MaMon
            WHERE ct.MaBan = @MaBan";

                    var da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@MaBan", maBan);
                    var dt = new DataTable();
                    da.Fill(dt);

                    // Gán DataTable cho DataGridView
                    dgvHoaDon.DataSource = dt;

                    // Tính tổng tiền
                    var cmdTongTien = new SqlCommand("SELECT dbo.fn_TinhTongTien(@MaBan)", conn);
                    cmdTongTien.Parameters.AddWithValue("@MaBan", maBan);
                    var result = cmdTongTien.ExecuteScalar();
                    tongTien = result != DBNull.Value ? (decimal)result : 0;

                    // Cập nhật hiển thị
                    //txtTongTien.Text = tongTien.ToString("N0") + " đ";

                    if (dt.Rows.Count > 0)
                    {
                        lblBanDangChon.Text = $"Bàn đang chọn: {maBan} - Tổng tiền: {tongTien:N0} đ - Số món: {dt.Rows.Count}";

                        // Định dạng DataGridView
                        dgvHoaDon.Columns["Tên Món"].Width = 200;
                        dgvHoaDon.Columns["Số Lượng"].Width = 80;
                        dgvHoaDon.Columns["Đơn Giá"].Width = 120;
                        dgvHoaDon.Columns["Thành Tiền"].Width = 120;

                        dgvHoaDon.Columns["Đơn Giá"].DefaultCellStyle.Format = "N0";
                        dgvHoaDon.Columns["Thành Tiền"].DefaultCellStyle.Format = "N0";
                        dgvHoaDon.Columns["Đơn Giá"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dgvHoaDon.Columns["Thành Tiền"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                    else
                    {
                        lblBanDangChon.Text = $"Bàn đang chọn: {maBan} - Chưa có món";
                    }
                }
            }
            catch (Exception ex)
            {
                // CHỈ GHI LOG - KHÔNG HIỂN THỊ THÔNG BÁO
                Console.WriteLine("Lỗi LoadChiTietHoaDon: " + ex.Message);
                Debug.WriteLine("Lỗi LoadChiTietHoaDon: " + ex.Message);

                // Đặt giá trị mặc định
                dgvHoaDon.DataSource = null;
                //txtTongTien.Text = "0 đ";
                lblBanDangChon.Text = $"Bàn đang chọn: {maBan} - Không có dữ liệu";
            }
        }
        #endregion

        #region CHỨC NĂNG CHÍNH

         private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maBanHienTai))
            {
                MessageBox.Show("Vui lòng chọn bàn!");
                return;
            }

            if (!KiemTraDuLieuHoaDon())
            {
                return;
            }

            btnThanhToan.Enabled = false;

            using (var conn = DatabaseConnection.GetConnection())
            {
                try
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    // ✅ BƯỚC 1: LOAD DỮ LIỆU TRƯỚC
                    if (!LoadDataForPrintingWithCheck(conn))
                    {
                        MessageBox.Show("Không có dữ liệu hóa đơn để thanh toán!", "Thông báo");
                        btnThanhToan.Enabled = true;
                        return;
                    }

                    // ✅ BƯỚC 2: TÍNH TỔNG TIỀN TRƯỚC
                    decimal tongTienThanhToan = 0;
                    foreach (DataRow row in dataHoaDon.Rows)
                    {
                        tongTienThanhToan += Convert.ToDecimal(row["ThanhTien"]);
                    }

                    // ✅ BƯỚC 3: HIỂN THỊ FORM XEM HÓA ĐƠN + XÁC NHẬN
                    var resultXemHoaDon = HienThiFormXemHoaDonTruocThanhToan(tongTienThanhToan);

                    // Nếu người dùng HỦY
                    if (resultXemHoaDon != DialogResult.OK)
                    {
                        btnThanhToan.Enabled = true;
                        return;
                    }

                    // ✅ BƯỚC 4: THỰC HIỆN THANH TOÁN TRONG DATABASE
                    var cmd = new SqlCommand("sp_ThanhToanHoaDon", conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.AddWithValue("@MaBan", maBanHienTai);
                    cmd.Parameters.AddWithValue("@HinhThucTT", "Tiền mặt");

                    var result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        MessageBox.Show("Bàn này đã thanh toán rồi!", "Thông báo");
                        btnThanhToan.Enabled = true;
                        return;
                    }

                    // ✅ BƯỚC 5: LƯU LỊCH SỬ BÀN
                    LuuLichSuBan(maBanHienTai, tongTienThanhToan, conn);

                    // ✅ BƯỚC 6: HIỂN THỊ FORM SAU KHI THANH TOÁN (IN HÓA ĐƠN + XUẤT EXCEL)
                    HienThiFormSauThanhToan(tongTienThanhToan);

                    // ✅ BƯỚC 7: CẬP NHẬT GIAO DIỆN
                    LoadDanhSachBan();
                    LoadChiTietHoaDon(maBanHienTai);
                    LoadThongTinBan(maBanHienTai);

                    MessageBox.Show($"THANH TOÁN THÀNH CÔNG!\nTổng tiền: {tongTienThanhToan:N0} đ",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SqlException sqlEx)
                {
                    if (sqlEx.Number == -1)
                    {
                        MessageBox.Show("Bàn này đã thanh toán rồi!", "Thông báo");
                    }
                    else
                    {
                        MessageBox.Show("Lỗi thanh toán: " + sqlEx.Message, "Lỗi");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thanh toán: " + ex.Message, "Lỗi");
                }
                finally
                {
                    btnThanhToan.Enabled = true;
                }
            }
        }
        private void LuuLichSuBan(string maBan, decimal tongTien, SqlConnection conn)
        {
            try
            {
                // Kiểm tra đã có lịch sử chưa (tránh trùng)
                var checkCmd = new SqlCommand(
                    @"SELECT COUNT(*) FROM LichSuBan 
              WHERE MaBan = @MaBan 
              AND NgayThanhToan = CAST(GETDATE() AS DATE)
              AND ThoiDiemTT = CONVERT(TIME, GETDATE())", conn);
                checkCmd.Parameters.AddWithValue("@MaBan", maBan);

                int count = (int)checkCmd.ExecuteScalar();

                if (count == 0)
                {
                    // Lưu lịch sử mới
                    var insertCmd = new SqlCommand(
                        @"INSERT INTO LichSuBan (MaBan, ThoiDiemTT, NgayThanhToan, TrangThai)
                  VALUES (@MaBan, CONVERT(TIME, GETDATE()), CAST(GETDATE() AS DATE), N'Đã thanh toán')", conn);
                    insertCmd.Parameters.AddWithValue("@MaBan", maBan);
                    insertCmd.ExecuteNonQuery();

                    // Cập nhật tổng tiền vào bảng Ban
                    var updateCmd = new SqlCommand(
                        "UPDATE Ban SET TongTien = @TongTien WHERE MaBan = @MaBan", conn);
                    updateCmd.Parameters.AddWithValue("@TongTien", tongTien);
                    updateCmd.Parameters.AddWithValue("@MaBan", maBan);
                    updateCmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                // Ghi log lỗi nhưng không làm hỏng flow chính
                Debug.WriteLine($"Lỗi lưu lịch sử: {ex.Message}");
            }
        }
        private void HienThiFormSauThanhToan(decimal tongTienThanhToan)
        {
            try
            {
                Form formHoaDon = new Form();
                formHoaDon.Text = $"HÓA ĐƠN ĐÃ THANH TOÁN - BÀN {maBanHienTai}";
                formHoaDon.Size = new Size(700, 650);
                formHoaDon.StartPosition = FormStartPosition.CenterScreen;
                formHoaDon.MaximizeBox = false;
                formHoaDon.FormBorderStyle = FormBorderStyle.FixedDialog;
                formHoaDon.BackColor = Color.White;

                // ========== TIÊU ĐỀ ==========
                System.Windows.Forms.Label lblTitle = new System.Windows.Forms.Label();
                lblTitle.Text = $"HÓA ĐƠN BÀN {maBanHienTai} - ĐÃ THANH TOÁN ✓";
                lblTitle.Font = new System.Drawing.Font("Arial", 14, FontStyle.Bold);
                lblTitle.ForeColor = Color.Green;
                lblTitle.Location = new System.Drawing.Point(150, 15);
                lblTitle.Size = new Size(400, 30);

                // ========== THÔNG TIN KHÁCH HÀNG ==========
                System.Windows.Forms.Label lblKhachHang = new System.Windows.Forms.Label();
                lblKhachHang.Text = $"Khách hàng: {tenKhachHangIn}";
                lblKhachHang.Font = new System.Drawing.Font("Arial", 10);
                lblKhachHang.Location = new System.Drawing.Point(20, 50);
                lblKhachHang.Size = new Size(650, 20);

                System.Windows.Forms.Label lblSDT = new System.Windows.Forms.Label();
                lblSDT.Text = $"SĐT: {sdtKhachHangIn}";
                lblSDT.Location = new System.Drawing.Point(20, 70);
                lblSDT.Size = new Size(300, 20);

                System.Windows.Forms.Label lblNhanVien = new System.Windows.Forms.Label();
                lblNhanVien.Text = $"Nhân viên: {tenNhanVienIn}";
                lblNhanVien.Location = new System.Drawing.Point(350, 70);
                lblNhanVien.Size = new Size(300, 20);

                System.Windows.Forms.Label lblThoiGian = new System.Windows.Forms.Label();
                lblThoiGian.Text = $"Thời gian: {DateTime.Now:dd/MM/yyyy HH:mm}";
                lblThoiGian.Location = new System.Drawing.Point(20, 90);
                lblThoiGian.Size = new Size(300, 20);

                // ========== DataGridView CHI TIẾT HÓA ĐƠN ==========
                DataGridView dgvHoaDon = new DataGridView();
                dgvHoaDon.Location = new System.Drawing.Point(20, 120);
                dgvHoaDon.Size = new Size(650, 320);
                dgvHoaDon.ReadOnly = true;
                dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvHoaDon.DataSource = dataHoaDon;
                dgvHoaDon.AllowUserToAddRows = false;

                // ========== TỔNG TIỀN ==========
                System.Windows.Forms.Label lblTongTien = new System.Windows.Forms.Label();
                lblTongTien.Text = $"TỔNG TIỀN: {tongTienThanhToan:N0} đ";
                lblTongTien.Font = new System.Drawing.Font("Arial", 14, FontStyle.Bold);
                lblTongTien.ForeColor = Color.Red;
                lblTongTien.Location = new System.Drawing.Point(400, 450);
                lblTongTien.Size = new Size(270, 30);

                // ========== NÚT IN HÓA ĐƠN ==========
                System.Windows.Forms.Button btnIn = new System.Windows.Forms.Button();
                btnIn.Text = "🖨 In hóa đơn";
                btnIn.Size = new Size(150, 40);
                btnIn.Location = new System.Drawing.Point(100, 500);
                btnIn.BackColor = Color.LightBlue;
                btnIn.Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                btnIn.Click += (s, ev) => {
                    try
                    {
                        var printDialog = new PrintDialog { Document = printDocument };
                        if (printDialog.ShowDialog() == DialogResult.OK)
                        {
                            printDocument.Print();
                            MessageBox.Show("Đã in hóa đơn thành công!", "Thông báo");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi in hóa đơn: " + ex.Message, "Lỗi");
                    }
                };

                // ========== NÚT XUẤT EXCEL ==========
                System.Windows.Forms.Button btnExcel = new System.Windows.Forms.Button();
                btnExcel.Text = "📊 Xuất Excel";
                btnExcel.Size = new Size(150, 40);
                btnExcel.Location = new System.Drawing.Point(275, 500);
                btnExcel.BackColor = Color.LightGreen;
                btnExcel.Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                btnExcel.Click += (s, ev) => {
                    try
                    {
                        var saveFileDialog = new SaveFileDialog
                        {
                            Filter = "Excel Files|*.xlsx",
                            FileName = $"HoaDon_{maBanHienTai}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                        };

                        if (saveFileDialog.ShowDialog() == DialogResult.OK)
                        {
                            ExportToExcel(saveFileDialog.FileName);
                            MessageBox.Show("Đã xuất Excel thành công!", "Thông báo");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi xuất Excel: " + ex.Message, "Lỗi");
                    }
                };

                // ========== NÚT ĐÓNG ==========
                System.Windows.Forms.Button btnDong = new System.Windows.Forms.Button();
                btnDong.Text = "✖ Đóng";
                btnDong.Size = new Size(150, 40);
                btnDong.Location = new System.Drawing.Point(450, 500);
                btnDong.BackColor = Color.LightCoral;
                btnDong.Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                btnDong.Click += (s, ev) => {
                    formHoaDon.Close();
                };

                // ========== THÊM CONTROLS VÀO FORM ==========
                formHoaDon.Controls.AddRange(new Control[] {
            lblTitle, lblKhachHang, lblSDT, lblNhanVien, lblThoiGian,
            dgvHoaDon, lblTongTien, btnIn, btnExcel, btnDong
        });

                // Hiển thị form
                formHoaDon.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị hóa đơn: " + ex.Message, "Lỗi");
            }
        }
        private DialogResult HienThiFormXemHoaDonTruocThanhToan(decimal tongTienThanhToan)
        {
            try
            {
                Form formHoaDon = new Form();
                formHoaDon.Text = $"XÁC NHẬN THANH TOÁN - BÀN {maBanHienTai}";
                formHoaDon.Size = new Size(700, 650);
                formHoaDon.StartPosition = FormStartPosition.CenterScreen;
                formHoaDon.MaximizeBox = false;
                formHoaDon.FormBorderStyle = FormBorderStyle.FixedDialog;

                // ========== THÔNG TIN KHÁCH HÀNG ==========
                System.Windows.Forms.Label lblKhachHang = new System.Windows.Forms.Label();
                lblKhachHang.Text = $"Khách hàng: {tenKhachHangIn} - SĐT: {sdtKhachHangIn}";
                lblKhachHang.Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                lblKhachHang.Location = new System.Drawing.Point(20, 15);
                lblKhachHang.Size = new Size(650, 25);

                System.Windows.Forms.Label lblNhanVien = new System.Windows.Forms.Label();
                lblNhanVien.Text = $"Nhân viên: {SessionInfo.MaNV} - Thời gian: {DateTime.Now:dd/MM/yyyy HH:mm}";
                lblNhanVien.Location = new System.Drawing.Point(20, 40);
                lblNhanVien.Size = new Size(650, 20);

                // ========== DataGridView hiển thị chi tiết hóa đơn ==========
                DataGridView dgvHoaDon = new DataGridView();
                dgvHoaDon.Location = new System.Drawing.Point(20, 70);
                dgvHoaDon.Size = new Size(650, 350);
                dgvHoaDon.ReadOnly = true;
                dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvHoaDon.DataSource = dataHoaDon;

                // ✅ ĐỊNH DẠNG TIỀN - KIỂM TRA TÊN CỘT TRƯỚC
                // Tên cột có thể là: "DonGia", "Đơn Giá", "Gia", v.v.

                // Kiểm tra và định dạng cột Đơn giá
                foreach (DataGridViewColumn col in dgvHoaDon.Columns)
                {
                    string colName = col.Name.ToLower().Replace(" ", "");

                    // Tìm cột đơn giá (có thể là: DonGia, Đơn Giá, Gia)
                    if (colName.Contains("dongia") || colName.Contains("gia"))
                    {
                        col.DefaultCellStyle.Format = "N0";
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }

                    // Tìm cột thành tiền (có thể là: ThanhTien, Thành Tiền)
                    if (colName.Contains("thanhtien") || colName.Contains("tien"))
                    {
                        col.DefaultCellStyle.Format = "N0";
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }

                // ========== TỔNG TIỀN ==========
                System.Windows.Forms.Label lblTongTien = new System.Windows.Forms.Label();
                lblTongTien.Text = $"TỔNG TIỀN: {tongTienThanhToan:N0} đ";
                lblTongTien.Font = new System.Drawing.Font("Arial", 14, FontStyle.Bold);
                lblTongTien.ForeColor = Color.Red;
                lblTongTien.Location = new System.Drawing.Point(400, 430);
                lblTongTien.Size = new Size(270, 30);

                // ========== NÚT XÁC NHẬN THANH TOÁN ==========
                System.Windows.Forms.Button btnXacNhan = new System.Windows.Forms.Button();
                btnXacNhan.Text = "✓ XÁC NHẬN TT";
                btnXacNhan.Size = new Size(180, 40);
                btnXacNhan.Location = new System.Drawing.Point(200, 480);
                btnXacNhan.BackColor = Color.LightGreen;
                btnXacNhan.Font = new System.Drawing.Font("Arial", 11, FontStyle.Bold);
                btnXacNhan.Click += (s, ev) => {
                    formHoaDon.DialogResult = DialogResult.OK;
                    formHoaDon.Close();
                };

                // ========== NÚT HỦY ==========
                System.Windows.Forms.Button btnHuy = new System.Windows.Forms.Button();
                btnHuy.Text = "✖ HỦY";
                btnHuy.Size = new Size(120, 40);
                btnHuy.Location = new System.Drawing.Point(400, 480);
                btnHuy.BackColor = Color.LightCoral;
                btnHuy.Font = new System.Drawing.Font("Arial", 11, FontStyle.Bold);
                btnHuy.Click += (s, ev) => {
                    formHoaDon.DialogResult = DialogResult.Cancel;
                    formHoaDon.Close();
                };

                // ========== THÊM CONTROLS VÀO FORM ==========
                formHoaDon.Controls.AddRange(new Control[] {
            lblKhachHang, lblNhanVien, dgvHoaDon, lblTongTien,
            btnXacNhan, btnHuy
        });

                // Hiển thị form và trả về kết quả
                return formHoaDon.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị hóa đơn: " + ex.Message, "Lỗi");
                return DialogResult.Cancel;
            }
        }
        private void btnDatBan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maBanHienTai))
            {
                MessageBox.Show("Vui lòng chọn bàn!");
                return;
            }

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    // KIỂM TRA BÀN CÓ TRỐNG KHÔNG
                    var checkTrangThaiCmd = new SqlCommand(
                        "SELECT TrangThaiBan FROM Ban WHERE MaBan = @MaBan", conn);
                    checkTrangThaiCmd.Parameters.AddWithValue("@MaBan", maBanHienTai);
                    var trangThai = checkTrangThaiCmd.ExecuteScalar()?.ToString();

                    if (trangThai != "Trống")
                    {
                        MessageBox.Show($"Không thể đặt bàn! Bàn {maBanHienTai} đang {trangThai?.ToLower()}. Chỉ có thể đặt bàn trống.",
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // HIỂN THỊ FORM NHẬP THÔNG TIN ĐẶT BÀN
                    var formDatBan = new Form();
                    formDatBan.Text = $"ĐẶT BÀN {maBanHienTai}";
                    formDatBan.Size = new Size(400, 300);
                    formDatBan.StartPosition = FormStartPosition.CenterScreen;
                    formDatBan.FormBorderStyle = FormBorderStyle.FixedDialog;
                    formDatBan.MaximizeBox = false;

                    // SỬA LỖI: Sử dụng System.Windows.Forms.Label thay vì System.Reflection.Emit.Label
                    System.Windows.Forms.Label lblTenKH = new System.Windows.Forms.Label();
                    lblTenKH.Text = "Tên khách hàng:";
                    lblTenKH.Location = new System.Drawing.Point(20, 30);
                    lblTenKH.Size = new Size(100, 20);

                    System.Windows.Forms.TextBox txtTenKH = new System.Windows.Forms.TextBox();
                    txtTenKH.Location = new System.Drawing.Point(130, 30);
                    txtTenKH.Size = new Size(200, 20);

                    System.Windows.Forms.Label lblSDT = new System.Windows.Forms.Label();
                    lblSDT.Text = "SĐT:";
                    lblSDT.Location = new System.Drawing.Point(20, 70);
                    lblSDT.Size = new Size(100, 20);

                    System.Windows.Forms.TextBox txtSDT = new System.Windows.Forms.TextBox();
                    txtSDT.Location = new System.Drawing.Point(130, 70);
                    txtSDT.Size = new Size(200, 20);

                    System.Windows.Forms.Label lblNgayDat = new System.Windows.Forms.Label();
                    lblNgayDat.Text = "Ngày đặt:";
                    lblNgayDat.Location = new System.Drawing.Point(20, 110);
                    lblNgayDat.Size = new Size(100, 20);

                    DateTimePicker dtpNgayDat = new DateTimePicker();
                    dtpNgayDat.Location = new System.Drawing.Point(130, 110);
                    dtpNgayDat.Size = new Size(200, 20);
                    dtpNgayDat.Value = DateTime.Now;

                    System.Windows.Forms.Button btnXacNhan = new System.Windows.Forms.Button();
                    btnXacNhan.Text = "Xác nhận đặt bàn";
                    btnXacNhan.Location = new System.Drawing.Point(100, 160);
                    btnXacNhan.Size = new Size(120, 30);
                    btnXacNhan.BackColor = Color.LightGreen;

                    System.Windows.Forms.Button btnHuy = new System.Windows.Forms.Button();
                    btnHuy.Text = "Hủy";
                    btnHuy.Location = new System.Drawing.Point(230, 160);
                    btnHuy.Size = new Size(80, 30);
                    btnHuy.BackColor = Color.LightCoral;

                    // Sự kiện
                    btnXacNhan.Click += (s, ev) => {
                        if (string.IsNullOrWhiteSpace(txtTenKH.Text))
                        {
                            MessageBox.Show("Vui lòng nhập tên khách hàng!");
                            return;
                        }

                        try
                        {
                            // Gọi stored procedure đặt bàn
                            var cmd = new SqlCommand("sp_DatBan", conn);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MaBan", maBanHienTai);
                            cmd.Parameters.AddWithValue("@TenKH", txtTenKH.Text.Trim());
                            cmd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                            cmd.Parameters.AddWithValue("@NgayDat", dtpNgayDat.Value);
                            cmd.Parameters.AddWithValue("@MaNV", SessionInfo.MaNV);

                            cmd.ExecuteNonQuery();
                            MessageBox.Show($"Đã đặt bàn {maBanHienTai} thành công cho {txtTenKH.Text}!", "Thành công");
                            formDatBan.Close();
                            LoadDanhSachBan();
                            LoadThongTinBan(maBanHienTai);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi đặt bàn: " + ex.Message, "Lỗi");
                        }
                    };

                    btnHuy.Click += (s, ev) => formDatBan.Close();

                    // Thêm controls
                    formDatBan.Controls.AddRange(new Control[] {
                lblTenKH, txtTenKH, lblSDT, txtSDT, lblNgayDat, dtpNgayDat, btnXacNhan, btnHuy
            });

                    formDatBan.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đặt bàn: " + ex.Message, "Lỗi");
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maBanHienTai))
            {
                MessageBox.Show("Vui lòng chọn bàn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // KIỂM TRA ĐÃ CHỌN TRẠNG THÁI MỚI CHƯA
            if (cboTrangThai.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn trạng thái mới!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string trangThaiMoi = cboTrangThai.SelectedItem.ToString();

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    // BƯỚC 1: LẤY TRẠNG THÁI HIỆN TẠI
                    var checkCmd = new SqlCommand(
                        "SELECT TrangThaiBan, MaDatBan FROM Ban WHERE MaBan = @MaBan", conn);
                    checkCmd.Parameters.AddWithValue("@MaBan", maBanHienTai);

                    string trangThaiHienTai = "";
                    object maDatBanHienTai = null;

                    using (var reader = checkCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            trangThaiHienTai = reader["TrangThaiBan"].ToString().Trim();
                            maDatBanHienTai = reader["MaDatBan"];
                        }
                    }

                    // Nếu trạng thái không đổi -> không làm gì
                    if (trangThaiHienTai == trangThaiMoi)
                    {
                        MessageBox.Show("Trạng thái mới trùng với trạng thái hiện tại!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // ⭐⭐ CHỈ KHÓA BÀN "CÓ KHÁCH"
                    if (trangThaiHienTai == "Có khách")
                    {
                        MessageBox.Show(
                            $"❌ KHÔNG THỂ CẬP NHẬT TRẠNG THÁI!\n\n" +
                            $"Bàn {maBanHienTai} đang CÓ KHÁCH đang phục vụ.\n\n" +
                            $"🔒 BÀN NÀY ĐÃ BỊ KHÓA!\n\n" +
                            $"📌 Không thể thay đổi trạng thái thủ công.\n" +
                            $"Chỉ có thể chuyển trạng thái thông qua:\n\n" +
                            $"   ✅ NÚT THANH TOÁN → Đã thanh toán\n\n" +
                            $"⚠️ Nếu muốn hủy bàn, vui lòng:\n" +
                            $"   1. Xóa tất cả món trong hóa đơn\n" +
                            $"   2. Sau đó mới có thể chuyển trạng thái",
                            "BÀN ĐANG PHỤC VỤ - BỊ KHÓA",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Stop);
                        return;
                    }

                    // ⭐⭐ BỎ KIỂM TRA "ĐÃ THANH TOÁN" - CHO PHÉP CHUYỂN TRẠNG THÁI

                    // BƯỚC 2: KIỂM TRA QUYỀN - CHO PHÉP TẤT CẢ NHÂN VIÊN
                    bool canUpdate = false;
                    string lyDoKhongDuoc = "";

                    if (SessionInfo.MaQuyen == "Q01" || SessionInfo.IsAdmin)
                    {
                        canUpdate = true; // Quản lý
                    }
                    else if (SessionInfo.MaQuyen == "Q02")
                    {
                        canUpdate = true; // Phục vụ
                    }
                    else if (SessionInfo.MaQuyen == "Q03")
                    {
                        lyDoKhongDuoc = "Thu ngân không có quyền cập nhật trạng thái bàn!";
                    }
                    else
                    {
                        canUpdate = true; // Các quyền khác
                    }

                    if (!canUpdate)
                    {
                        MessageBox.Show(lyDoKhongDuoc, "Không có quyền",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // BƯỚC 3: THỰC HIỆN CẬP NHẬT
                    object maNVValue = cboNhanVien.SelectedValue ?? (object)DBNull.Value;

                    var updateCmd = new SqlCommand(
                        "UPDATE Ban SET TrangThaiBan = @TrangThai, MaNV = @MaNV WHERE MaBan = @MaBan", conn);
                    updateCmd.Parameters.AddWithValue("@MaBan", maBanHienTai);
                    updateCmd.Parameters.AddWithValue("@TrangThai", trangThaiMoi);
                    updateCmd.Parameters.AddWithValue("@MaNV", maNVValue);

                    int rowsAffected = updateCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        // XÓA THÔNG TIN ĐẶT BÀN NẾU CHUYỂN VỀ TRỐNG
                        if (trangThaiMoi == "Trống")
                        {
                            var clearDatBanCmd = new SqlCommand(
                                "UPDATE Ban SET MaDatBan = NULL, NgayThanhToan = NULL, HinhThucTT = NULL, TongTien = NULL WHERE MaBan = @MaBan", conn);
                            clearDatBanCmd.Parameters.AddWithValue("@MaBan", maBanHienTai);
                            clearDatBanCmd.ExecuteNonQuery();

                            // Xóa chi tiết hóa đơn nếu có
                            var clearHDCmd = new SqlCommand(
                                "DELETE FROM ChiTietHD WHERE MaBan = @MaBan", conn);
                            clearHDCmd.Parameters.AddWithValue("@MaBan", maBanHienTai);
                            clearHDCmd.ExecuteNonQuery();
                        }

                        // CẬP NHẬT THÔNG TIN KHÁCH HÀNG NẾU CÓ
                        if (cboKhachHang.SelectedValue != null &&
                            !string.IsNullOrEmpty(cboKhachHang.SelectedValue.ToString()) &&
                            maDatBanHienTai != DBNull.Value && maDatBanHienTai != null)
                        {
                            string maKH = cboKhachHang.SelectedValue.ToString();

                            var updateKHCmd = new SqlCommand(
                                "UPDATE DatBan SET MaKH = @MaKH WHERE MaDatBan = @MaDatBan", conn);
                            updateKHCmd.Parameters.AddWithValue("@MaKH", maKH);
                            updateKHCmd.Parameters.AddWithValue("@MaDatBan", maDatBanHienTai);
                            updateKHCmd.ExecuteNonQuery();
                        }

                        MessageBox.Show(
                            $"✅ CẬP NHẬT THÀNH CÔNG!\n\n" +
                            $"Bàn: {maBanHienTai}\n" +
                            $"Trạng thái: {trangThaiHienTai} → {trangThaiMoi}",
                            "Thành công",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        // LÀM MỚI GIAO DIỆN
                        LoadDanhSachBan();
                        LoadThongTinBan(maBanHienTai);
                        LoadChiTietHoaDon(maBanHienTai);
                    }
                    else
                    {
                        MessageBox.Show(
                            "❌ Cập nhật không thành công!",
                            "Lỗi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show(
                    $"Lỗi SQL: {sqlEx.Message}\n\nMã lỗi: {sqlEx.Number}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi cập nhật: {ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnXoaBan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maBanHienTai))
            {
                MessageBox.Show("Vui lòng chọn bàn cần xóa!");
                return;
            }

            // KIỂM TRA QUYỀN ĐÚNG CÁCH
            if (SessionInfo.MaQuyen != "Q01" && !SessionInfo.IsAdmin)
            {
                MessageBox.Show("Chỉ quản lý mới có quyền xóa bàn!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Bạn có chắc muốn xóa bàn {maBanHienTai}?\n\nLƯU Ý: Chỉ xóa được bàn trống và không có dữ liệu lịch sử.",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DatabaseConnection.GetConnection())
                    {
                        if (conn.State == ConnectionState.Closed)
                            conn.Open();

                        // Kiểm tra trạng thái bàn
                        var checkTT = new SqlCommand("SELECT TrangThaiBan FROM Ban WHERE MaBan = @MaBan", conn);
                        checkTT.Parameters.AddWithValue("@MaBan", maBanHienTai);
                        var trangThai = checkTT.ExecuteScalar()?.ToString();

                        if (trangThai != "Trống")
                        {
                            MessageBox.Show($"Không thể xóa bàn đang {trangThai?.ToLower()}! Chỉ xóa được bàn trống.", "Lỗi");
                            return;
                        }

                        // Kiểm tra có món trong hóa đơn không
                        var checkHD = new SqlCommand("SELECT COUNT(*) FROM ChiTietHD WHERE MaBan = @MaBan", conn);
                        checkHD.Parameters.AddWithValue("@MaBan", maBanHienTai);
                        int soMon = (int)checkHD.ExecuteScalar();

                        if (soMon > 0)
                        {
                            MessageBox.Show($"Không thể xóa! Bàn có {soMon} món trong hóa đơn.", "Lỗi");
                            return;
                        }

                        // Kiểm tra có lịch sử không
                        var checkLS = new SqlCommand("SELECT COUNT(*) FROM LichSuBan WHERE MaBan = @MaBan", conn);
                        checkLS.Parameters.AddWithValue("@MaBan", maBanHienTai);
                        int soLS = (int)checkLS.ExecuteScalar();

                        if (soLS > 0)
                        {
                            MessageBox.Show($"Không thể xóa! Bàn có {soLS} bản ghi lịch sử.", "Lỗi");
                            return;
                        }

                        // Xóa bàn
                        var delBan = new SqlCommand("DELETE FROM Ban WHERE MaBan = @MaBan", conn);
                        delBan.Parameters.AddWithValue("@MaBan", maBanHienTai);
                        int rowsAffected = delBan.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa bàn thành công!");
                            LamMoiForm();
                            LoadDanhSachBan();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy bàn để xóa!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa bàn: " + ex.Message);
                }
            }
        }


        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            if (!SessionInfo.IsAdmin)
            {
                MessageBox.Show("Chỉ quản lý mới có quyền thêm bàn!");
                return;
            }

            var maBanMoi = Microsoft.VisualBasic.Interaction.InputBox("Nhập mã bàn mới:", "Thêm bàn", "");
            if (string.IsNullOrWhiteSpace(maBanMoi)) return;

            try
            {
                using (var conn = DatabaseConnection.OpenConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();
                    var query = "INSERT INTO Ban (MaBan, TrangThaiBan) VALUES (@MaBan, N'Trống')";
                    var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaBan", maBanMoi.Trim());
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Thêm bàn thành công!");
                    LoadDanhSachBan();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm bàn: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadDanhSachBan();
            LoadDanhSachMon();
            LamMoiForm();
        }
        #endregion

        #region IN HÓA ĐƠN VÀ XUẤT EXCEL

        private bool LoadDataForPrintingWithCheck(SqlConnection conn = null)
        {
            bool shouldCloseConnection = false;

            try
            {
                // ⭐⭐ QUẢN LÝ KẾT NỐI LINH HOẠT ⭐⭐
                if (conn == null)
                {
                    conn = DatabaseConnection.GetConnection();
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                        shouldCloseConnection = true;
                    }
                }

                // ⭐⭐ SỬA: DÙNG SessionInfo.MaNV THAY VÌ JOIN NhanVien ⭐⭐
                var query = @"
        SELECT 
            k.TenMon, 
            ct.SoLuong, 
            k.Gia AS DonGia,
            (ct.SoLuong * k.Gia) AS ThanhTien,
            kh.TenKH, 
            kh.SDT
        FROM ChiTietHD ct
        INNER JOIN Kho k ON ct.MaMon = k.MaMon
        INNER JOIN Ban b ON ct.MaBan = b.MaBan
        LEFT JOIN DatBan db ON b.MaDatBan = db.MaDatBan
        LEFT JOIN KhachHang kh ON db.MaKH = kh.MaKH
        WHERE ct.MaBan = @MaBan";

                var da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@MaBan", maBanHienTai);
                dataHoaDon = new DataTable();
                da.Fill(dataHoaDon);

                if (dataHoaDon.Rows.Count > 0)
                {
                    tenKhachHangIn = dataHoaDon.Rows[0]["TenKH"]?.ToString() ?? "Khách lẻ";
                    sdtKhachHangIn = dataHoaDon.Rows[0]["SDT"]?.ToString() ?? "";

                    // ⭐⭐ DÙNG SessionInfo.MaNV THAY VÌ LẤY TỪ DATABASE ⭐⭐
                    tenNhanVienIn = SessionInfo.MaNV; // Hoặc SessionInfo.TenNV nếu bạn có lưu

                    return true;
                }
                else
                {
                    // THÊM DỮ LIỆU TỪ BÀN KHI KHÔNG CÓ TRONG ChiTietHD
                    LoadDataFromBanForPrinting(conn);
                    return dataHoaDon.Rows.Count > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu in: " + ex.Message);
                return false;
            }
            finally
            {
                // ⭐⭐ CHỈ ĐÓNG KẾT NỐI NẾU CHÚNG TA ĐÃ MỞ NÓ ⭐⭐
                if (shouldCloseConnection && conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
        private void LoadDataFromBanForPrinting(SqlConnection conn = null)
        {
            bool shouldCloseConnection = false;

            try
            {
                if (conn == null)
                {
                    conn = DatabaseConnection.GetConnection();
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                        shouldCloseConnection = true;
                    }
                }

                // Lấy thông tin từ bàn sau khi thanh toán
                var query = @"SELECT 
                b.MaBan,
                b.TongTien,
                kh.TenKH, 
                kh.SDT, 
                nv.TenNV,
                b.NgayThanhToan
            FROM Ban b
            LEFT JOIN DatBan db ON b.MaDatBan = db.MaDatBan
            LEFT JOIN KhachHang kh ON db.MaKH = kh.MaKH
            LEFT JOIN NhanVien nv ON b.MaNV = nv.MaNV
            WHERE b.MaBan = @MaBan";

                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaBan", maBanHienTai);
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    dataHoaDon = new DataTable();
                    dataHoaDon.Columns.Add("TenMon", typeof(string));
                    dataHoaDon.Columns.Add("SoLuong", typeof(int));
                    dataHoaDon.Columns.Add("DonGia", typeof(decimal));
                    dataHoaDon.Columns.Add("ThanhTien", typeof(decimal));
                    dataHoaDon.Columns.Add("TenKH", typeof(string));
                    dataHoaDon.Columns.Add("SDT", typeof(string));
                    dataHoaDon.Columns.Add("TenNV", typeof(string));

                    // Thêm một dòng tổng hợp
                    DataRow row = dataHoaDon.NewRow();
                    row["TenMon"] = "TỔNG HÓA ĐƠN";
                    row["SoLuong"] = 1;
                    row["DonGia"] = reader["TongTien"] != DBNull.Value ? Convert.ToDecimal(reader["TongTien"]) : 0;
                    row["ThanhTien"] = reader["TongTien"] != DBNull.Value ? Convert.ToDecimal(reader["TongTien"]) : 0;
                    row["TenKH"] = reader["TenKH"]?.ToString() ?? "Khách lẻ";
                    row["SDT"] = reader["SDT"]?.ToString() ?? "";
                    row["TenNV"] = reader["TenNV"]?.ToString() ?? SessionInfo.MaNV;

                    dataHoaDon.Rows.Add(row);

                    tenKhachHangIn = row["TenKH"].ToString();
                    sdtKhachHangIn = row["SDT"].ToString();
                    tenNhanVienIn = row["TenNV"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu từ bàn: " + ex.Message);
            }
            finally
            {
                if (shouldCloseConnection && conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
        private void LoadDataForPrinting()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                   
                    //Chỉnh sửa lấy  giá mởi từ bảng Kho
                    var query = @"SELECT 
                k.TenMon, 
                ct.SoLuong, 
                k.Gia AS DonGia,
                (ct.SoLuong * k.Gia) AS ThanhTien,
                kh.TenKH, 
                kh.SDT, 
                nv.TenNV
            FROM ChiTietHD ct
            INNER JOIN Kho k ON ct.MaMon = k.MaMon
            INNER JOIN Ban b ON ct.MaBan = b.MaBan
            LEFT JOIN DatBan db ON b.MaDatBan = db.MaDatBan
            LEFT JOIN KhachHang kh ON db.MaKH = kh.MaKH
            LEFT JOIN NhanVien nv ON b.MaNV = nv.MaNV
            WHERE ct.MaBan = @MaBan";

                    var da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@MaBan", maBanHienTai);
                    dataHoaDon = new DataTable();
                    da.Fill(dataHoaDon);

                    if (dataHoaDon.Rows.Count > 0)
                    {
                        tenKhachHangIn = dataHoaDon.Rows[0]["TenKH"]?.ToString() ?? "Khách lẻ";
                        sdtKhachHangIn = dataHoaDon.Rows[0]["SDT"]?.ToString() ?? "";
                        tenNhanVienIn = dataHoaDon.Rows[0]["TenNV"]?.ToString() ?? "";
                    }
                    else
                    {
                        MessageBox.Show("Không có dữ liệu hóa đơn để in!", "Thông báo");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu in: " + ex.Message);
            }
        }
        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            var g = e.Graphics;
            var fontTieuDe = new System.Drawing.Font("Arial", 16, FontStyle.Bold);
            var fontThongTin = new System.Drawing.Font("Arial", 10);
            var fontMon = new System.Drawing.Font("Arial", 9);
            var fontTong = new System.Drawing.Font("Arial", 11, FontStyle.Bold);

            var yPos = 50f;
            var leftMargin = 50f;
            var rightMargin = 550f;

            // Tiêu đề
            g.DrawString("HÓA ĐƠN THANH TOÁN", fontTieuDe, Brushes.Black, leftMargin + 100, yPos);
            yPos += 40;

            // Thông tin cửa hàng
            g.DrawString("QUÁN BAR SÀI GÒN", fontThongTin, Brushes.Black, leftMargin, yPos);
            yPos += 20;
            g.DrawString("Địa chỉ: 123 Nguyễn Văn Linh, Quận 7, TP.HCM", fontThongTin, Brushes.Black, leftMargin, yPos);
            yPos += 20;
            g.DrawString("Điện thoại: 028 1234 5678", fontThongTin, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            // Thông tin hóa đơn
            g.DrawString($"Mã bàn: {maBanHienTai}", fontThongTin, Brushes.Black, leftMargin, yPos);
            g.DrawString($"Ngày: {DateTime.Now:dd/MM/yyyy HH:mm}", fontThongTin, Brushes.Black, rightMargin - 150, yPos);
            yPos += 20;
            g.DrawString($"Khách hàng: {tenKhachHangIn}", fontThongTin, Brushes.Black, leftMargin, yPos);
            yPos += 20;
            g.DrawString($"SĐT: {sdtKhachHangIn}", fontThongTin, Brushes.Black, leftMargin, yPos);
            yPos += 20;
            g.DrawString($"Nhân viên: {tenNhanVienIn}", fontThongTin, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            // Tiêu đề bảng
            g.DrawString("Tên món", fontThongTin, Brushes.Black, leftMargin, yPos);
            g.DrawString("SL", fontThongTin, Brushes.Black, leftMargin + 200, yPos);
            g.DrawString("Đơn giá", fontThongTin, Brushes.Black, leftMargin + 250, yPos);
            g.DrawString("Thành tiền", fontThongTin, Brushes.Black, rightMargin - 100, yPos);
            yPos += 25;

            // Đường kẻ ngang
            g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
            yPos += 10;

            // Chi tiết món
            decimal tongTienIn = 0;
            foreach (DataRow row in dataHoaDon.Rows)
            {
                var tenMon = row["TenMon"].ToString();
                var soLuong = Convert.ToInt32(row["SoLuong"]);
                var donGia = Convert.ToDecimal(row["DonGia"]);
                var thanhTien = Convert.ToDecimal(row["ThanhTien"]);

                if (tenMon.Length > 25) tenMon = tenMon.Substring(0, 25) + "...";

                g.DrawString(tenMon, fontMon, Brushes.Black, leftMargin, yPos);
                g.DrawString(soLuong.ToString(), fontMon, Brushes.Black, leftMargin + 200, yPos);
                g.DrawString(donGia.ToString("N0") + " đ", fontMon, Brushes.Black, leftMargin + 250, yPos);
                g.DrawString(thanhTien.ToString("N0") + " đ", fontMon, Brushes.Black, rightMargin - 100, yPos);

                yPos += 20;
                tongTienIn += thanhTien;
            }

            // Tổng tiền
            yPos += 10;
            g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
            yPos += 20;

            g.DrawString("TỔNG TIỀN:", fontTong, Brushes.Black, rightMargin - 150, yPos);
            g.DrawString(tongTienIn.ToString("N0") + " đ", fontTong, Brushes.Black, rightMargin - 100, yPos);
            yPos += 30;

            // Lời cảm ơn
            g.DrawString("Cảm ơn quý khách!", fontThongTin, Brushes.Black, leftMargin + 150, yPos);
            yPos += 20;
            g.DrawString("Hẹn gặp lại!", fontThongTin, Brushes.Black, leftMargin + 170, yPos);
        }



        private void ExportToExcel(string filePath)
        {
            try
            {
                // Kiểm tra dữ liệu
                if (dataHoaDon == null || dataHoaDon.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất Excel!", "Thông báo");
                    return;
                }

                var excelApp = new Microsoft.Office.Interop.Excel.Application();
                var workbook = excelApp.Workbooks.Add();
                var worksheet = workbook.ActiveSheet;

                // Tiêu đề
                worksheet.Cells[1, 1] = "HÓA ĐƠN THANH TOÁN - QUÁN BAR SÀI GÒN";
                var titleRange = worksheet.Range["A1:E1"];
                titleRange.Merge();
                titleRange.Font.Bold = true;
                titleRange.Font.Size = 16;
                titleRange.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                // Thông tin hóa đơn
                worksheet.Cells[3, 1] = $"Mã bàn: {maBanHienTai}";
                worksheet.Cells[3, 4] = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
                worksheet.Cells[4, 1] = $"Khách hàng: {tenKhachHangIn}";
                worksheet.Cells[5, 1] = $"SĐT: {sdtKhachHangIn}";
                worksheet.Cells[6, 1] = $"Nhân viên: {tenNhanVienIn}";

                // Tiêu đề cột
                worksheet.Cells[8, 1] = "STT";
                worksheet.Cells[8, 2] = "Tên Món";
                worksheet.Cells[8, 3] = "Số Lượng";
                worksheet.Cells[8, 4] = "Đơn Giá";
                worksheet.Cells[8, 5] = "Thành Tiền";

                // Định dạng tiêu đề cột
                var headerRange = worksheet.Range["A8:E8"];
                headerRange.Font.Bold = true;
                headerRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);

                // Dữ liệu
                var rowIndex = 9;
                decimal tongTienExcel = 0;
                var stt = 1;

                foreach (DataRow row in dataHoaDon.Rows)
                {
                    worksheet.Cells[rowIndex, 1] = stt;
                    worksheet.Cells[rowIndex, 2] = row["TenMon"].ToString();
                    worksheet.Cells[rowIndex, 3] = Convert.ToInt32(row["SoLuong"]);
                    worksheet.Cells[rowIndex, 4] = Convert.ToDecimal(row["DonGia"]);
                    worksheet.Cells[rowIndex, 5] = Convert.ToDecimal(row["ThanhTien"]);

                    tongTienExcel += Convert.ToDecimal(row["ThanhTien"]);
                    rowIndex++;
                    stt++;
                }

                // Tổng tiền
                worksheet.Cells[rowIndex + 1, 4] = "TỔNG TIỀN:";
                worksheet.Cells[rowIndex + 1, 5] = tongTienExcel;

                // Định dạng tiền
                var moneyRange = worksheet.Range[$"D9:E{rowIndex + 1}"];
                moneyRange.NumberFormat = "#,##0";

                // Định dạng cột
                worksheet.Columns[1].ColumnWidth = 8;
                worksheet.Columns[2].ColumnWidth = 30;
                worksheet.Columns[3].ColumnWidth = 12;
                worksheet.Columns[4].ColumnWidth = 15;
                worksheet.Columns[5].ColumnWidth = 15;

                // Lưu file
                workbook.SaveAs(filePath);
                workbook.Close();
                excelApp.Quit();

                // Giải phóng COM objects
                System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);
                System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
                System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);

                MessageBox.Show("Xuất Excel thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
            }
        }
        #endregion

     

        
        

         

         
    
    

       

      

        #region HELPER METHODS
        private void LamMoiForm()
        {
            maBanHienTai = "";
            tongTien = 0;
            txtMaBan.Clear();
            txtSDT.Clear();
            //txtTongTien.Clear();
            lblBanDangChon.Text = "Bàn đang chọn: Chưa chọn";
            cboTrangThai.SelectedIndex = -1;
            cboNhanVien.SelectedIndex = -1;
            cboKhachHang.SelectedIndex = -1;
            dtpNgayDat.Value = DateTime.Now;
            dgvHoaDon.DataSource = null;

            if (SessionInfo.MaQuyen == "Q02")
            {
                try
                {
                    cboNhanVien.SelectedValue = SessionInfo.MaNV;
                }
                catch
                {
                    // Bỏ qua nếu không set được
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            var tuKhoa = txtTimKiem.Text.Trim();
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                // Tìm kiếm bàn
                foreach (Control c in flpTatCa.Controls.OfType<System.Windows.Forms.Button>())
                {
                    var btn = (System.Windows.Forms.Button)c;
                    if (btn.Text.Contains(tuKhoa))
                    {
                        btn.BackColor = Color.Yellow;
                    }
                    else
                    {
                        btn.BackColor = GetColorByStatus(btn.Text.Split('\n')[1].Trim('(', ')'));
                    }
                }
            }
            else
            {
                LoadDanhSachBan();
            }
        }

        private void cboKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboKhachHang.SelectedValue != null)
            {
                try
                {
                    using (var conn = DatabaseConnection.GetConnection())
                    {
                        if (conn.State == ConnectionState.Closed)
                            conn.Open();
                        var query = "SELECT SDT FROM KhachHang WHERE MaKH = @MaKH";
                        var cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@MaKH", cboKhachHang.SelectedValue);
                        var result = cmd.ExecuteScalar();
                        txtSDT.Text = result?.ToString() ?? "";
                    }
                }
                catch { }
            }
        }

        private void btnGopBan_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng gộp bàn đang phát triển!");
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            //        // Tạo form thống kê đơn giản
            //        Form formThongKe = new Form();
            //        formThongKe.Text = "THỐNG KÊ DOANH THU";
            //        formThongKe.Size = new System.Drawing.Size(700, 500);
            //        formThongKe.StartPosition = FormStartPosition.CenterScreen;
            //        formThongKe.MaximizeBox = false;
            //        formThongKe.FormBorderStyle = FormBorderStyle.FixedDialog;

            //        // Tạo controls
            //        DateTimePicker dtpTuNgay = new DateTimePicker();
            //        DateTimePicker dtpDenNgay = new DateTimePicker();
            //        System.Windows.Forms.Button btnThongKe = new System.Windows.Forms.Button();
            //        System.Windows.Forms.Button btnXuatExcel = new System.Windows.Forms.Button();
            //        System.Windows.Forms.Button btnDong = new System.Windows.Forms.Button();
            //        DataGridView dgvThongKe = new DataGridView();
            //        System.Windows.Forms.Label lblTongDoanhThu = new System.Windows.Forms.Label();
            //        System.Windows.Forms.Label label1 = new System.Windows.Forms.Label();
            //        System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();

            //        // Đặt vị trí và kích thước
            //        dtpTuNgay.Location = new System.Drawing.Point(80, 20);
            //        dtpTuNgay.Size = new System.Drawing.Size(120, 20);
            //        dtpTuNgay.Value = DateTime.Now.AddDays(-7);

            //        dtpDenNgay.Location = new System.Drawing.Point(280, 20);
            //        dtpDenNgay.Size = new System.Drawing.Size(120, 20);
            //        dtpDenNgay.Value = DateTime.Now;

            //        btnThongKe.Location = new System.Drawing.Point(420, 18);
            //        btnThongKe.Size = new System.Drawing.Size(80, 25);
            //        btnThongKe.Text = "Thống kê";
            //        btnThongKe.BackColor = System.Drawing.Color.LightBlue;

            //        btnXuatExcel.Location = new System.Drawing.Point(510, 18);
            //        btnXuatExcel.Size = new System.Drawing.Size(80, 25);
            //        btnXuatExcel.Text = "Xuất Excel";
            //        btnXuatExcel.BackColor = System.Drawing.Color.LightGreen;

            //        btnDong.Location = new System.Drawing.Point(600, 18);
            //        btnDong.Size = new System.Drawing.Size(60, 25);
            //        btnDong.Text = "Đóng";
            //        btnDong.BackColor = System.Drawing.Color.LightCoral;

            //        label1.Location = new System.Drawing.Point(20, 23);
            //        label1.Size = new System.Drawing.Size(60, 20);
            //        label1.Text = "Từ ngày:";

            //        label2.Location = new System.Drawing.Point(220, 23);
            //        label2.Size = new System.Drawing.Size(60, 20);
            //        label2.Text = "Đến ngày:";

            //        dgvThongKe.Location = new System.Drawing.Point(20, 60);
            //        dgvThongKe.Size = new System.Drawing.Size(650, 350);
            //        dgvThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            //        dgvThongKe.ReadOnly = true;

            //        lblTongDoanhThu.Location = new System.Drawing.Point(20, 420);
            //        lblTongDoanhThu.Size = new System.Drawing.Size(400, 30);
            //        lblTongDoanhThu.Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold);
            //        lblTongDoanhThu.ForeColor = System.Drawing.Color.Red;

            //        // Thêm controls vào form
            //        formThongKe.Controls.AddRange(new Control[] {
            //    dtpTuNgay, dtpDenNgay, btnThongKe, btnXuatExcel, btnDong,
            //    dgvThongKe, lblTongDoanhThu, label1, label2
            //});

            //        // Sự kiện thống kê
            //        btnThongKe.Click += (s, ev) =>
            //        {
            //            LoadThongKeDoanhThu(dtpTuNgay.Value, dtpDenNgay.Value, dgvThongKe, lblTongDoanhThu);
            //        };

            //        // Sự kiện xuất Excel
            //        btnXuatExcel.Click += (s, ev) =>
            //        {
            //            XuatExcelThongKe(dgvThongKe, dtpTuNgay.Value, dtpDenNgay.Value);
            //        };

            //        // Sự kiện đóng form
            //        btnDong.Click += (s, ev) =>
            //        {
            //            formThongKe.Close();
            //        };

            //        // Load dữ liệu ban đầu
            //        LoadThongKeDoanhThu(dtpTuNgay.Value, dtpDenNgay.Value, dgvThongKe, lblTongDoanhThu);

            //        formThongKe.ShowDialog();

            try
            {
                //Kiểm tra quyền(nếu cần)
                if (!SessionInfo.IsAdmin && SessionInfo.MaQuyen != "Q03")
                {
                    MessageBox.Show("Bạn không có quyền xem lịch sử!", "Thông báo");
                    return;
                }

                // Mở form Lịch Sử Bàn
                DSHoaDon formLichSu = new DSHoaDon();
                formLichSu.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mở form lịch sử: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadThongKeDoanhThu(DateTime tuNgay, DateTime denNgay, DataGridView dgv, System.Windows.Forms.Label lblTong)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_ThongKeDoanhThu", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                    cmd.Parameters.AddWithValue("@DenNgay", denNgay);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Hiển thị lưới
                    dgv.DataSource = dt;

                    // Tính tổng doanh thu
                    decimal tongDoanhThu = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        tongDoanhThu += Convert.ToDecimal(row["TongDoanhThu"]);
                    }

                    lblTong.Text = $"TỔNG DOANH THU: {tongDoanhThu:N0} đ";

                    // Định dạng DataGridView
                    if (dgv.Columns.Count > 0)
                    {
                        dgv.Columns["Ngay"].HeaderText = "NGÀY";
                        dgv.Columns["SoHoaDon"].HeaderText = "SỐ HÓA ĐƠN";
                        dgv.Columns["TongDoanhThu"].HeaderText = "TỔNG DOANH THU";

                        dgv.Columns["TongDoanhThu"].DefaultCellStyle.Format = "N0";
                        dgv.Columns["TongDoanhThu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thống kê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XuatExcelThongKe(DataGridView dgv, DateTime tuNgay, DateTime denNgay)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo");
                return;
            }

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel Files|*.xlsx";
                saveFileDialog.FileName = $"ThongKeDoanhThu_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportThongKeToExcel(dgv, saveFileDialog.FileName, tuNgay, denNgay);
                    MessageBox.Show("Xuất Excel thành công!", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message, "Lỗi");
            }
        }

        private void ExportThongKeToExcel(DataGridView dgv, string filePath, DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                var excelApp = new Microsoft.Office.Interop.Excel.Application();
                var workbook = excelApp.Workbooks.Add();
                var worksheet = workbook.ActiveSheet;

                // Tiêu đề
                worksheet.Cells[1, 1] = "THỐNG KÊ DOANH THU - QUÁN BAR SÀI GÒN";
                var titleRange = worksheet.Range["A1:C1"];
                titleRange.Merge();
                titleRange.Font.Bold = true;
                titleRange.Font.Size = 16;
                titleRange.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                // Thông tin thời gian
                worksheet.Cells[2, 1] = $"Từ ngày: {tuNgay:dd/MM/yyyy} đến {denNgay:dd/MM/yyyy}";
                worksheet.Cells[3, 1] = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";

                // Tiêu đề cột
                worksheet.Cells[5, 1] = "Ngày";
                worksheet.Cells[5, 2] = "Số hóa đơn";
                worksheet.Cells[5, 3] = "Tổng doanh thu (VNĐ)";

                // Định dạng tiêu đề cột
                var headerRange = worksheet.Range["A5:C5"];
                headerRange.Font.Bold = true;
                headerRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);

                // Dữ liệu
                var rowIndex = 6;
                decimal tongDoanhThu = 0;

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;

                    worksheet.Cells[rowIndex, 1] = Convert.ToDateTime(row.Cells["Ngay"].Value).ToString("dd/MM/yyyy");
                    worksheet.Cells[rowIndex, 2] = row.Cells["SoHoaDon"].Value;
                    worksheet.Cells[rowIndex, 3] = Convert.ToDecimal(row.Cells["TongDoanhThu"].Value);

                    tongDoanhThu += Convert.ToDecimal(row.Cells["TongDoanhThu"].Value);
                    rowIndex++;
                }

                // Tổng doanh thu
                worksheet.Cells[rowIndex + 1, 2] = "TỔNG DOANH THU:";
                worksheet.Cells[rowIndex + 1, 3] = tongDoanhThu;

                // Định dạng tiền
                var moneyRange = worksheet.Range[$"C6:C{rowIndex + 1}"];
                moneyRange.NumberFormat = "#,##0";

                // Định dạng cột
                worksheet.Columns[1].ColumnWidth = 15;
                worksheet.Columns[2].ColumnWidth = 15;
                worksheet.Columns[3].ColumnWidth = 20;

                // Lưu file
                workbook.SaveAs(filePath);
                workbook.Close();
                excelApp.Quit();

                // Giải phóng COM objects
                System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);
                System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
                System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi xuất Excel: " + ex.Message);
            }
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Nhấn vào món trong thực đơn để thêm!");
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maBanHienTai))
            {
                MessageBox.Show("Vui lòng chọn bàn trước!", "Thông báo");
                return;
            }

            if (dgvHoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn món cần xóa!", "Thông báo");
                return;
            }

            var result = MessageBox.Show("Bạn có chắc muốn xóa món này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Lấy tên món từ dòng được chọn
                    string tenMon = dgvHoaDon.SelectedRows[0].Cells["Tên Món"].Value.ToString();

                    using (var conn = DatabaseConnection.GetConnection())
                    {
                        if (conn.State == ConnectionState.Closed)
                            conn.Open();

                        // Lấy MaMon từ TenMon
                        var getMaMon = new SqlCommand("SELECT MaMon FROM Kho WHERE TenMon = @TenMon", conn);
                        getMaMon.Parameters.AddWithValue("@TenMon", tenMon);
                        var maMon = getMaMon.ExecuteScalar()?.ToString();

                        if (string.IsNullOrEmpty(maMon))
                        {
                            MessageBox.Show("Không tìm thấy món này!");
                            return;
                        }

                        // Lấy số lượng trước khi xóa để hoàn trả kho
                        var getSoLuong = new SqlCommand(
                            "SELECT SoLuong FROM ChiTietHD WHERE MaBan = @MaBan AND MaMon = @MaMon", conn);
                        getSoLuong.Parameters.AddWithValue("@MaBan", maBanHienTai);
                        getSoLuong.Parameters.AddWithValue("@MaMon", maMon);
                        var soLuong = Convert.ToInt32(getSoLuong.ExecuteScalar());

                        // Xóa món khỏi hóa đơn
                        var deleteCmd = new SqlCommand(
                            "DELETE FROM ChiTietHD WHERE MaBan = @MaBan AND MaMon = @MaMon", conn);
                        deleteCmd.Parameters.AddWithValue("@MaBan", maBanHienTai);
                        deleteCmd.Parameters.AddWithValue("@MaMon", maMon);
                        deleteCmd.ExecuteNonQuery();

                        // Hoàn trả kho (vì trigger đã trừ khi thêm món)
                        var updateKho = new SqlCommand(
                            "UPDATE Kho SET SoLuongTon = SoLuongTon + @SoLuong WHERE MaMon = @MaMon", conn);
                        updateKho.Parameters.AddWithValue("@SoLuong", soLuong);
                        updateKho.Parameters.AddWithValue("@MaMon", maMon);
                        updateKho.ExecuteNonQuery();

                        MessageBox.Show("Đã xóa món thành công!");
                        LoadChiTietHoaDon(maBanHienTai);
                        LoadDanhSachBan();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa món: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion
        private bool KiemTraDuLieuHoaDon()
        {
            if (string.IsNullOrEmpty(maBanHienTai))
            {
                MessageBox.Show("Vui lòng chọn bàn!", "Thông báo");
                return false;
            }

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    // ⭐⭐ KIỂM TRA TRẠNG THÁI BÀN
                    var checkTrangThaiCmd = new SqlCommand(
                        "SELECT TrangThaiBan FROM Ban WHERE MaBan = @MaBan", conn);
                    checkTrangThaiCmd.Parameters.AddWithValue("@MaBan", maBanHienTai);
                    var trangThai = checkTrangThaiCmd.ExecuteScalar()?.ToString();

                    if (trangThai == "Trống" || trangThai == "Đã thanh toán" || trangThai == "Đang dọn")
                    {
                        MessageBox.Show($"Không thể thao tác! Bàn {maBanHienTai} đang {trangThai}.",
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    // ⭐⭐ KIỂM TRA CÓ MÓN NÀO KHÔNG
                    var checkCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM ChiTietHD WHERE MaBan = @MaBan", conn);
                    checkCmd.Parameters.AddWithValue("@MaBan", maBanHienTai);
                    int soMon = (int)checkCmd.ExecuteScalar();

                    if (soMon == 0)
                    {
                        MessageBox.Show("Bàn chưa có món nào!", "Thông báo");
                        return false;
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kiểm tra dữ liệu: " + ex.Message);
                return false;
            }
        }

        // Sửa lại các hàm in và xuất Excel
        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieuHoaDon()) return;

            try
            {
                // ⭐⭐ SỬ DỤNG HÀM MỚI CÓ KIỂM TRA ⭐⭐
                if (!LoadDataForPrintingWithCheck())
                {
                    MessageBox.Show("Không có dữ liệu để in!", "Thông báo");
                    return;
                }

                var printDialog = new PrintDialog { Document = printDocument };
                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    printDocument.Print();
                    MessageBox.Show("In hóa đơn thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in hóa đơn: " + ex.Message);
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieuHoaDon()) return;

            try
            {
                // Load dữ liệu trước khi xuất
                LoadDataForPrinting();

                // Kiểm tra lại dữ liệu sau khi load
                if (dataHoaDon == null || dataHoaDon.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất Excel!", "Thông báo");
                    return;
                }

                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    FileName = $"HoaDon_{maBanHienTai}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToExcel(saveFileDialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
            }
        }

        #region EVENT HANDLERS TRỐNG
        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txtTimKiem_TextChanged(object sender, EventArgs e) { }
        private void cboNhanVien_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txtMaBan_TextChanged(object sender, EventArgs e) { }
        private void txtSDT_TextChanged(object sender, EventArgs e) { }
        private void dtpNgayDat_ValueChanged(object sender, EventArgs e) { }
        private void flpChucNang_Paint(object sender, PaintEventArgs e) { }
        private void pnlLeft_Paint(object sender, PaintEventArgs e) { }
        private void pnlCenter_Paint(object sender, PaintEventArgs e) { }
        private void pnlRight_Paint(object sender, PaintEventArgs e) { }
        private void flpTatCa_Paint(object sender, PaintEventArgs e) { }
        private void txtMaKH_TextChanged(object sender, EventArgs e) { }
        private void grpMenu_Enter(object sender, EventArgs e) { }
        #endregion

        private void btnLuuHoaDon_Click(object sender, EventArgs e)
        {
            //if (string.IsNullOrEmpty(maBanHienTai))
            //{
            //    MessageBox.Show("Vui lòng chọn bàn!");
            //    return;
            //}

            //// KIỂM TRA CÓ MÓN TRONG HÓA ĐƠN KHÔNG - SỬA LẠI CÁCH KIỂM TRA
            //try
            //{
            //    using (var conn = DatabaseConnection.GetConnection())
            //    {
            //        if (conn.State == ConnectionState.Closed)
            //            conn.Open();

            //        // Kiểm tra trực tiếp trong database thay vì dùng biến tongTien
            //        var checkMonCmd = new SqlCommand(
            //            "SELECT COUNT(*) FROM ChiTietHD WHERE MaBan = @MaBan", conn);
            //        checkMonCmd.Parameters.AddWithValue("@MaBan", maBanHienTai);
            //        int soMon = (int)checkMonCmd.ExecuteScalar();

            //        if (soMon == 0)
            //        {
            //            MessageBox.Show("Bàn chưa có món nào! Vui lòng thêm món trước khi lưu hóa đơn.",
            //                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //            return;
            //        }

            //        // Tính lại tổng tiền từ database
            //        var tongTienCmd = new SqlCommand("SELECT dbo.fn_TinhTongTienBan(@MaBan)", conn);
            //        tongTienCmd.Parameters.AddWithValue("@MaBan", maBanHienTai);
            //        var result = tongTienCmd.ExecuteScalar();
            //        decimal tongTienThuc = result != DBNull.Value ? (decimal)result : 0;

            //        // HIỂN THỊ XÁC NHẬN LƯU HÓA ĐƠN
            //        var resultConfirm = MessageBox.Show(
            //            $"Bạn có muốn LƯU HÓA ĐƠN cho bàn {maBanHienTai}?\n" +
            //            $"Số món: {soMon}\n" +
            //            $"Tổng tiền: {tongTienThuc:N0} đ\n\n" +
            //            $"Sau khi lưu, hóa đơn sẽ được lưu vào hệ thống và bàn VẪN TIẾP TỤC PHỤC VỤ.",
            //            "Lưu hóa đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //        if (resultConfirm == DialogResult.Yes)
            //        {
            //            // Load dữ liệu để in/lưu
            //            LoadDataForPrinting();

            //            if (dataHoaDon == null || dataHoaDon.Rows.Count == 0)
            //            {
            //                MessageBox.Show("Không có dữ liệu hóa đơn để lưu!", "Lỗi");
            //                return;
            //            }

            //            // LƯU VÀO LỊCH SỬ VỚI TRẠNG THÁI "Đã lưu"
            //            var insertLS = new SqlCommand(
            //                "INSERT INTO LichSuBan (MaBan, ThoiDiemTT, NgayThanhToan, TrangThai) " +
            //                "VALUES (@MaBan, @ThoiDiem, @NgayTT, @TrangThai)", conn);
            //            insertLS.Parameters.AddWithValue("@MaBan", maBanHienTai);
            //            insertLS.Parameters.AddWithValue("@ThoiDiem", DateTime.Now.TimeOfDay);
            //            insertLS.Parameters.AddWithValue("@NgayTT", DateTime.Now.Date);
            //            insertLS.Parameters.AddWithValue("@TrangThai", "Đã lưu");
            //            insertLS.ExecuteNonQuery();

            //            // HIỂN THỊ THÔNG BÁO THÀNH CÔNG
            //            MessageBox.Show("Đã lưu hóa đơn thành công!\nHóa đơn đã được lưu vào hệ thống.",
            //                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //            // HIỂN THỊ FORM XEM HÓA ĐƠN (cần tạo form này)
            //            HienThiFormXemHoaDonThanhToan(tongTienThanhToan);

            //            // In hóa đơn nếu cần
            //            var printResult = MessageBox.Show("Bạn có muốn in hóa đơn không?", "In hóa đơn",
            //                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //            if (printResult == DialogResult.Yes)
            //            {
            //                var printDialog = new PrintDialog { Document = printDocument };
            //                if (printDialog.ShowDialog() == DialogResult.OK)
            //                {
            //                    printDocument.Print();
            //                }
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Lỗi lưu hóa đơn: " + ex.Message, "Lỗi",
            //        MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }
        private void HienThiFormXemHoaDonThanhToan(decimal tongTienThanhToan)
        {
            try
            {
                // Tạo form xem hóa đơn sau thanh toán
                Form formHoaDon = new Form();
                formHoaDon.Text = $"HÓA ĐƠN THANH TOÁN - BÀN {maBanHienTai}";
                formHoaDon.Size = new Size(700, 600);
                formHoaDon.StartPosition = FormStartPosition.CenterScreen;
                formHoaDon.MaximizeBox = false;
                formHoaDon.FormBorderStyle = FormBorderStyle.FixedDialog;

                // ========== TẠO CONTROLS ==========

                // DataGridView hiển thị chi tiết hóa đơn
                DataGridView dgvHoaDon = new DataGridView();
                dgvHoaDon.Location = new System.Drawing.Point(20, 60);
                dgvHoaDon.Size = new Size(650, 300);
                dgvHoaDon.ReadOnly = true;
                dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvHoaDon.DataSource = dataHoaDon; // Sử dụng data đã load

                // Label thông tin
                System.Windows.Forms.Label lblTitle = new System.Windows.Forms.Label();
                lblTitle.Text = $"HÓA ĐƠN BÀN {maBanHienTai} - ĐÃ THANH TOÁN";
                lblTitle.Font = new System.Drawing.Font("Arial", 14, FontStyle.Bold);
                lblTitle.Location = new System.Drawing.Point(20, 15);
                lblTitle.Size = new Size(400, 25);

                System.Windows.Forms.Label lblTongTien = new System.Windows.Forms.Label();
                lblTongTien.Text = $"TỔNG TIỀN: {tongTienThanhToan:N0} đ";
                lblTongTien.Font = new System.Drawing.Font("Arial", 12, FontStyle.Bold);
                lblTongTien.ForeColor = Color.Red;
                lblTongTien.Location = new System.Drawing.Point(450, 15);
                lblTongTien.Size = new Size(220, 25);

                System.Windows.Forms.Label lblThoiGian = new System.Windows.Forms.Label();
                lblThoiGian.Text = $"Thời gian: {DateTime.Now:dd/MM/yyyy HH:mm}";
                lblThoiGian.Location = new System.Drawing.Point(20, 370);
                lblThoiGian.Size = new Size(300, 20);

                System.Windows.Forms.Label lblNhanVien = new System.Windows.Forms.Label();
                lblNhanVien.Text = $"Nhân viên: {SessionInfo.MaNV}";
                lblNhanVien.Location = new System.Drawing.Point(20, 395);
                lblNhanVien.Size = new Size(300, 20);

                // ========== TẠO NÚT CHỨC NĂNG ==========

                // Nút In hóa đơn
                System.Windows.Forms.Button btnInHoaDon = new System.Windows.Forms.Button();
                btnInHoaDon.Text = "In hóa đơn";
                btnInHoaDon.Size = new Size(120, 35);
                btnInHoaDon.Location = new System.Drawing.Point(150, 430);
                btnInHoaDon.BackColor = Color.LightBlue;
                btnInHoaDon.Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                btnInHoaDon.Click += (s, ev) => {
                    try
                    {
                        var printDialog = new PrintDialog { Document = printDocument };
                        if (printDialog.ShowDialog() == DialogResult.OK)
                        {
                            printDocument.Print();
                            MessageBox.Show("Đã in hóa đơn thành công!", "Thông báo");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi in hóa đơn: " + ex.Message, "Lỗi");
                    }
                };

                // Nút Xuất Excel
                System.Windows.Forms.Button btnXuatExcel = new System.Windows.Forms.Button();
                btnXuatExcel.Text = "Xuất Excel";
                btnXuatExcel.Size = new Size(120, 35);
                btnXuatExcel.Location = new System.Drawing.Point(300, 430);
                btnXuatExcel.BackColor = Color.LightGreen;
                btnXuatExcel.Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                btnXuatExcel.Click += (s, ev) => {
                    try
                    {
                        var saveFileDialog = new SaveFileDialog
                        {
                            Filter = "Excel Files|*.xlsx",
                            FileName = $"HoaDon_{maBanHienTai}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                        };

                        if (saveFileDialog.ShowDialog() == DialogResult.OK)
                        {
                            ExportToExcel(saveFileDialog.FileName);
                            MessageBox.Show("Đã xuất Excel thành công!", "Thông báo");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi xuất Excel: " + ex.Message, "Lỗi");
                    }
                };

                // Nút Đóng
                System.Windows.Forms.Button btnDong = new System.Windows.Forms.Button();
                btnDong.Text = "Đóng";
                btnDong.Size = new Size(120, 35);
                btnDong.Location = new System.Drawing.Point(450, 430);
                btnDong.BackColor = Color.LightCoral;
                btnDong.Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                btnDong.Click += (s, ev) => {
                    formHoaDon.Close();
                };

                // ========== THÊM CONTROLS VÀO FORM ==========
                formHoaDon.Controls.AddRange(new Control[] {
            dgvHoaDon, lblTitle, lblTongTien, lblThoiGian, lblNhanVien,
            btnInHoaDon, btnXuatExcel, btnDong
        });

                // Hiển thị form
                formHoaDon.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị hóa đơn: " + ex.Message, "Lỗi");
            }
        }
        private void HienThiThongTinKhachHang(string maBan)
        {
            //try
            //{
            //    using (var conn = DatabaseConnection.GetConnection())
            //    {
            //        if (conn.State == ConnectionState.Closed)
            //            conn.Open();

            //        var query = @"SELECT 
            //            kh.TenKH, 
            //            kh.SDT,
            //            db.NgayDat,
            //            b.TrangThaiBan,
            //            (SELECT COUNT(*) FROM ChiTietHD WHERE MaBan = @MaBan) AS SoMonDaOrder
            //        FROM Ban b
            //        LEFT JOIN DatBan db ON b.MaDatBan = db.MaDatBan
            //        LEFT JOIN KhachHang kh ON db.MaKH = kh.MaKH
            //        WHERE b.MaBan = @MaBan";

            //        var cmd = new SqlCommand(query, conn);
            //        cmd.Parameters.AddWithValue("@MaBan", maBan);

            //        using (var reader = cmd.ExecuteReader())
            //        {
            //            if (reader.Read())
            //            {
            //                string tenKH = reader["TenKH"]?.ToString() ?? "Khách lẻ";
            //                string sdt = reader["SDT"]?.ToString() ?? "Chưa có";
            //                DateTime ngayDat = reader["NgayDat"] != DBNull.Value ?
            //                                 Convert.ToDateTime(reader["NgayDat"]) : DateTime.Now;
            //                int soMon = Convert.ToInt32(reader["SoMonDaOrder"]);

            //                // Cập nhật thông tin lên panel
            //                lblThongTinKHTitle.Text = $"THÔNG TIN KHÁCH HÀNG - BÀN {maBan}";
            //                lblTenKHInfo.Text = $"Tên khách hàng: {tenKH}";
            //                lblSDTInfo.Text = $"Số điện thoại: {sdt}";
            //                lblThoiGianInfo.Text = $"Thời gian đến: {ngayDat:dd/MM/yyyy HH:mm}";
            //                lblSoLuongKhachInfo.Text = $"Số món đã order: {soMon}";

            //                // Hiển thị panel
            //                pnlThongTinKH.Visible = true;
            //                pnlThongTinKH.BringToFront();
            //            }
            //            else
            //            {
            //                MessageBox.Show($"Bàn {maBan} không có thông tin khách hàng!", "Thông báo");
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Lỗi tải thông tin khách hàng: " + ex.Message, "Lỗi");
            //}
        }

        public static class SessionInfo
        {
            public static string MaNV { get; set; }
            public static string TenNV { get; set; }
            public static string MaQuyen { get; set; }
            public static string TenQuyen { get; set; }
            public static bool IsAdmin { get; set; }

            public static void Clear()
            {
                MaNV = null;
                TenNV = null;
                MaQuyen = null;
                TenQuyen = null;
                IsAdmin = false;
            }
        }

        private void dgvHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}