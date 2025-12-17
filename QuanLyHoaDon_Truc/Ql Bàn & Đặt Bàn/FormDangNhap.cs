using Ql_Bàn___Đặt_Bàn.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Ql_Bàn___Đặt_Bàn.FormQuanLyHoaDon;

namespace Ql_Bàn___Đặt_Bàn
{
    public partial class FormDangNhap : Form
    {
        public FormDangNhap()
        {
            InitializeComponent();
            CenterToScreen();
        }

        private void FormDangNhap_Load(object sender, EventArgs e)
        {
            // Focus vào textbox username
            txtUsername.Focus();

            // Test data cho developer (comment dòng này khi deploy)
            txtUsername.Text = "NV01";
            txtPassword.Text = "nva123";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            PerformLogin();
        }

        private void txtUsername_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtPassword.Focus();
                e.Handled = true;
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                PerformLogin();
                e.Handled = true;
            }
        }

        private void PerformLogin()
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Vui lòng nhập mã nhân viên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            // Hiển thị loading
            this.Cursor = Cursors.WaitCursor;
            btnLogin.Enabled = false;
            btnLogin.Text = "Đang đăng nhập...";

            try
            {
                string errorMessage;
                string tenNV, maQuyen, tenQuyen;
                bool isQuanLy;

                // Kiểm tra đăng nhập
                bool loginSuccess = DatabaseConnection.TestLogin(
                    txtUsername.Text.Trim(),
                    txtPassword.Text,
                    out errorMessage,
                    out tenNV,
                    out maQuyen,
                    out tenQuyen,
                    out isQuanLy
                );

                if (loginSuccess)
                {
                    // Lưu thông tin session
                    SessionInfo.MaNV = txtUsername.Text.Trim();
                    SessionInfo.TenNV = tenNV;
                    SessionInfo.MaQuyen = maQuyen;
                    SessionInfo.TenQuyen = tenQuyen;
                    SessionInfo.IsAdmin = isQuanLy; // Kiểm tra theo Role_QuanLy

                    FormQuanLyHoaDon mainForm = new FormQuanLyHoaDon();
                    mainForm.FormClosed += (s, args) => this.Close(); // Đóng app khi form chính đóng
                    mainForm.Show();

                }
                else
                {
                    MessageBox.Show(errorMessage, "Đăng nhập thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi không xác định:\n{ex.Message}\n\n" +
                    $"Chi tiết: {ex.StackTrace}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                btnLogin.Enabled = true;
                btnLogin.Text = "ĐĂNG NHẬP";
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Bạn có chắc muốn thoát ứng dụng?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void ChkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

    }
}