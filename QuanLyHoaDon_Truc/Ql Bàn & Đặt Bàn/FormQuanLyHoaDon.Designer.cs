using System;
using System.Drawing;
using System.Windows.Forms;

namespace Ql_Bàn___Đặt_Bàn
{
    partial class FormQuanLyHoaDon
    {
        private System.ComponentModel.IContainer components = null;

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
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlCenter = new System.Windows.Forms.Panel();
            this.grpThucDon = new System.Windows.Forms.GroupBox();
            this.dgvHoaDon = new System.Windows.Forms.DataGridView();
            this.btnXoaMon = new System.Windows.Forms.Button();
            this.btnThemMon = new System.Windows.Forms.Button();
            this.flpChucNang = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBanDangChon = new System.Windows.Forms.Label();
            this.lblDanhMuc = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXoaBan = new System.Windows.Forms.Button();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.dtpNgayDat = new System.Windows.Forms.DateTimePicker();
            this.lblNgayDat = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.cboKhachHang = new System.Windows.Forms.ComboBox();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.txtMaBan = new System.Windows.Forms.TextBox();
            this.lblMaBan = new System.Windows.Forms.Label();
            this.grpMenu = new System.Windows.Forms.GroupBox();
            this.btnThemMoi = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.grpDanhSachBan = new System.Windows.Forms.GroupBox();
            this.tabBan = new System.Windows.Forms.TabControl();
            this.tabTatCa = new System.Windows.Forms.TabPage();
            this.flpTatCa = new System.Windows.Forms.FlowLayoutPanel();
            this.tabTrong = new System.Windows.Forms.TabPage();
            this.flpTrong = new System.Windows.Forms.FlowLayoutPanel();
            this.tabCoKhach = new System.Windows.Forms.TabPage();
            this.flpCoKhach = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlControl = new System.Windows.Forms.Panel();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.btnGopBan = new System.Windows.Forms.Button();
            this.pnlMain.SuspendLayout();
            this.pnlCenter.SuspendLayout();
            this.grpThucDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).BeginInit();
            this.pnlRight.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            this.grpMenu.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.grpDanhSachBan.SuspendLayout();
            this.tabBan.SuspendLayout();
            this.tabTatCa.SuspendLayout();
            this.tabTrong.SuspendLayout();
            this.tabCoKhach.SuspendLayout();
            this.pnlControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pnlCenter);
            this.pnlMain.Controls.Add(this.pnlRight);
            this.pnlMain.Controls.Add(this.pnlLeft);
            this.pnlMain.Controls.Add(this.pnlControl);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1284, 711);
            this.pnlMain.TabIndex = 0;
            // 
            // pnlCenter
            // 
            this.pnlCenter.Controls.Add(this.grpThucDon);
            this.pnlCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCenter.Location = new System.Drawing.Point(300, 0);
            this.pnlCenter.Name = "pnlCenter";
            this.pnlCenter.Size = new System.Drawing.Size(684, 661);
            this.pnlCenter.TabIndex = 1;
            this.pnlCenter.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCenter_Paint);
            // 
            // grpThucDon
            // 
            this.grpThucDon.Controls.Add(this.dgvHoaDon);
            this.grpThucDon.Controls.Add(this.btnXoaMon);
            this.grpThucDon.Controls.Add(this.btnThemMon);
            this.grpThucDon.Controls.Add(this.flpChucNang);
            this.grpThucDon.Controls.Add(this.lblBanDangChon);
            this.grpThucDon.Controls.Add(this.lblDanhMuc);
            this.grpThucDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpThucDon.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpThucDon.Location = new System.Drawing.Point(0, 0);
            this.grpThucDon.Name = "grpThucDon";
            this.grpThucDon.Size = new System.Drawing.Size(684, 661);
            this.grpThucDon.TabIndex = 0;
            this.grpThucDon.TabStop = false;
            this.grpThucDon.Text = "THỰC ĐƠN & HÓA ĐƠN";
            this.grpThucDon.Enter += new System.EventHandler(this.grpMenu_Enter);
            // 
            // dgvHoaDon
            // 
            this.dgvHoaDon.AllowUserToAddRows = false;
            this.dgvHoaDon.AllowUserToDeleteRows = false;
            this.dgvHoaDon.BackgroundColor = System.Drawing.Color.White;
            this.dgvHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHoaDon.Location = new System.Drawing.Point(6, 69);
            this.dgvHoaDon.Name = "dgvHoaDon";
            this.dgvHoaDon.ReadOnly = true;
            this.dgvHoaDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHoaDon.Size = new System.Drawing.Size(660, 179);
            this.dgvHoaDon.TabIndex = 20;
            this.dgvHoaDon.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHoaDon_CellContentClick);
            // 
            // btnXoaMon
            // 
            this.btnXoaMon.BackColor = System.Drawing.Color.LightCoral;
            this.btnXoaMon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaMon.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoaMon.Location = new System.Drawing.Point(98, 254);
            this.btnXoaMon.Name = "btnXoaMon";
            this.btnXoaMon.Size = new System.Drawing.Size(80, 30);
            this.btnXoaMon.TabIndex = 19;
            this.btnXoaMon.Text = "Xóa món";
            this.btnXoaMon.UseVisualStyleBackColor = false;
            this.btnXoaMon.Click += new System.EventHandler(this.btnXoaMon_Click);
            // 
            // btnThemMon
            // 
            this.btnThemMon.BackColor = System.Drawing.Color.LightBlue;
            this.btnThemMon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemMon.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemMon.Location = new System.Drawing.Point(8, 254);
            this.btnThemMon.Name = "btnThemMon";
            this.btnThemMon.Size = new System.Drawing.Size(80, 30);
            this.btnThemMon.TabIndex = 18;
            this.btnThemMon.Text = "Thêm món";
            this.btnThemMon.UseVisualStyleBackColor = false;
            this.btnThemMon.Click += new System.EventHandler(this.btnThemMon_Click);
            // 
            // flpChucNang
            // 
            this.flpChucNang.AutoScroll = true;
            this.flpChucNang.BackColor = System.Drawing.Color.White;
            this.flpChucNang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpChucNang.Location = new System.Drawing.Point(10, 290);
            this.flpChucNang.Name = "flpChucNang";
            this.flpChucNang.Size = new System.Drawing.Size(660, 365);
            this.flpChucNang.TabIndex = 6;
            this.flpChucNang.Paint += new System.Windows.Forms.PaintEventHandler(this.flpChucNang_Paint);
            // 
            // lblBanDangChon
            // 
            this.lblBanDangChon.AutoSize = true;
            this.lblBanDangChon.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBanDangChon.ForeColor = System.Drawing.Color.Blue;
            this.lblBanDangChon.Location = new System.Drawing.Point(10, 25);
            this.lblBanDangChon.Name = "lblBanDangChon";
            this.lblBanDangChon.Size = new System.Drawing.Size(200, 18);
            this.lblBanDangChon.TabIndex = 0;
            this.lblBanDangChon.Text = "Bàn đang chọn: Chưa chọn";
            // 
            // lblDanhMuc
            // 
            this.lblDanhMuc.AutoSize = true;
            this.lblDanhMuc.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDanhMuc.Location = new System.Drawing.Point(10, 50);
            this.lblDanhMuc.Name = "lblDanhMuc";
            this.lblDanhMuc.Size = new System.Drawing.Size(0, 16);
            this.lblDanhMuc.TabIndex = 0;
            // 
            // pnlRight
            // 
            this.pnlRight.Controls.Add(this.grpThongTin);
            this.pnlRight.Controls.Add(this.grpMenu);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(984, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(300, 661);
            this.pnlRight.TabIndex = 2;
            this.pnlRight.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlRight_Paint);
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.btnThanhToan);
            this.grpThongTin.Controls.Add(this.btnLamMoi);
            this.grpThongTin.Controls.Add(this.btnXoaBan);
            this.grpThongTin.Controls.Add(this.btnCapNhat);
            this.grpThongTin.Controls.Add(this.dtpNgayDat);
            this.grpThongTin.Controls.Add(this.lblNgayDat);
            this.grpThongTin.Controls.Add(this.txtSDT);
            this.grpThongTin.Controls.Add(this.lblSDT);
            this.grpThongTin.Controls.Add(this.cboKhachHang);
            this.grpThongTin.Controls.Add(this.lblKhachHang);
            this.grpThongTin.Controls.Add(this.cboNhanVien);
            this.grpThongTin.Controls.Add(this.lblNhanVien);
            this.grpThongTin.Controls.Add(this.txtMaBan);
            this.grpThongTin.Controls.Add(this.lblMaBan);
            this.grpThongTin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpThongTin.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpThongTin.Location = new System.Drawing.Point(0, 206);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(300, 455);
            this.grpThongTin.TabIndex = 8;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "THÔNG TIN BÀN";
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.BackColor = System.Drawing.Color.Green;
            this.btnThanhToan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThanhToan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThanhToan.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThanhToan.ForeColor = System.Drawing.Color.White;
            this.btnThanhToan.Location = new System.Drawing.Point(13, 390);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(280, 40);
            this.btnThanhToan.TabIndex = 19;
            this.btnThanhToan.Text = "THANH TOÁN";
            this.btnThanhToan.UseVisualStyleBackColor = false;
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.Gray;
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(200, 300);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(90, 35);
            this.btnLamMoi.TabIndex = 14;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnXoaBan
            // 
            this.btnXoaBan.BackColor = System.Drawing.Color.Crimson;
            this.btnXoaBan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaBan.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoaBan.ForeColor = System.Drawing.Color.White;
            this.btnXoaBan.Location = new System.Drawing.Point(105, 300);
            this.btnXoaBan.Name = "btnXoaBan";
            this.btnXoaBan.Size = new System.Drawing.Size(90, 35);
            this.btnXoaBan.TabIndex = 13;
            this.btnXoaBan.Text = "Xóa bàn";
            this.btnXoaBan.UseVisualStyleBackColor = false;
            this.btnXoaBan.Click += new System.EventHandler(this.btnXoaBan_Click);
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.BackColor = System.Drawing.Color.SteelBlue;
            this.btnCapNhat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapNhat.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhat.ForeColor = System.Drawing.Color.White;
            this.btnCapNhat.Location = new System.Drawing.Point(10, 300);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(90, 35);
            this.btnCapNhat.TabIndex = 12;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.UseVisualStyleBackColor = false;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // dtpNgayDat
            // 
            this.dtpNgayDat.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNgayDat.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayDat.Location = new System.Drawing.Point(120, 220);
            this.dtpNgayDat.Name = "dtpNgayDat";
            this.dtpNgayDat.Size = new System.Drawing.Size(170, 21);
            this.dtpNgayDat.TabIndex = 9;
            this.dtpNgayDat.ValueChanged += new System.EventHandler(this.dtpNgayDat_ValueChanged);
            // 
            // lblNgayDat
            // 
            this.lblNgayDat.AutoSize = true;
            this.lblNgayDat.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayDat.Location = new System.Drawing.Point(10, 223);
            this.lblNgayDat.Name = "lblNgayDat";
            this.lblNgayDat.Size = new System.Drawing.Size(59, 15);
            this.lblNgayDat.TabIndex = 8;
            this.lblNgayDat.Text = "Ngày đặt:";
            // 
            // txtSDT
            // 
            this.txtSDT.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSDT.Location = new System.Drawing.Point(120, 180);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(170, 21);
            this.txtSDT.TabIndex = 7;
            this.txtSDT.TextChanged += new System.EventHandler(this.txtSDT_TextChanged);
            // 
            // lblSDT
            // 
            this.lblSDT.AutoSize = true;
            this.lblSDT.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSDT.Location = new System.Drawing.Point(10, 183);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(33, 15);
            this.lblSDT.TabIndex = 6;
            this.lblSDT.Text = "SĐT:";
            // 
            // cboKhachHang
            // 
            this.cboKhachHang.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboKhachHang.FormattingEnabled = true;
            this.cboKhachHang.Location = new System.Drawing.Point(120, 140);
            this.cboKhachHang.Name = "cboKhachHang";
            this.cboKhachHang.Size = new System.Drawing.Size(170, 23);
            this.cboKhachHang.TabIndex = 5;
            this.cboKhachHang.SelectedIndexChanged += new System.EventHandler(this.cboKhachHang_SelectedIndexChanged);
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.AutoSize = true;
            this.lblKhachHang.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKhachHang.Location = new System.Drawing.Point(10, 143);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(77, 15);
            this.lblKhachHang.TabIndex = 4;
            this.lblKhachHang.Text = "Khách hàng:";
            // 
            // cboNhanVien
            // 
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboNhanVien.FormattingEnabled = true;
            this.cboNhanVien.Location = new System.Drawing.Point(120, 100);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(170, 23);
            this.cboNhanVien.TabIndex = 3;
            this.cboNhanVien.SelectedIndexChanged += new System.EventHandler(this.cboNhanVien_SelectedIndexChanged);
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.AutoSize = true;
            this.lblNhanVien.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNhanVien.Location = new System.Drawing.Point(10, 103);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(65, 15);
            this.lblNhanVien.TabIndex = 2;
            this.lblNhanVien.Text = "Nhân viên:";
            // 
            // txtMaBan
            // 
            this.txtMaBan.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaBan.Location = new System.Drawing.Point(120, 60);
            this.txtMaBan.Name = "txtMaBan";
            this.txtMaBan.ReadOnly = true;
            this.txtMaBan.Size = new System.Drawing.Size(170, 21);
            this.txtMaBan.TabIndex = 1;
            this.txtMaBan.TextChanged += new System.EventHandler(this.txtMaBan_TextChanged);
            // 
            // lblMaBan
            // 
            this.lblMaBan.AutoSize = true;
            this.lblMaBan.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaBan.Location = new System.Drawing.Point(10, 63);
            this.lblMaBan.Name = "lblMaBan";
            this.lblMaBan.Size = new System.Drawing.Size(51, 15);
            this.lblMaBan.TabIndex = 0;
            this.lblMaBan.Text = "Mã bàn:";
            // 
            // grpMenu
            // 
            this.grpMenu.Controls.Add(this.btnThemMoi);
            this.grpMenu.Controls.Add(this.btnTimKiem);
            this.grpMenu.Controls.Add(this.txtTimKiem);
            this.grpMenu.Controls.Add(this.lblTimKiem);
            this.grpMenu.Controls.Add(this.cboTrangThai);
            this.grpMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpMenu.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpMenu.Location = new System.Drawing.Point(0, 0);
            this.grpMenu.Name = "grpMenu";
            this.grpMenu.Size = new System.Drawing.Size(300, 206);
            this.grpMenu.TabIndex = 7;
            this.grpMenu.TabStop = false;
            this.grpMenu.Text = "TRẠNG THÁI BÀN";
            // 
            // btnThemMoi
            // 
            this.btnThemMoi.BackColor = System.Drawing.Color.SeaGreen;
            this.btnThemMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemMoi.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemMoi.ForeColor = System.Drawing.Color.White;
            this.btnThemMoi.Location = new System.Drawing.Point(260, 150);
            this.btnThemMoi.Name = "btnThemMoi";
            this.btnThemMoi.Size = new System.Drawing.Size(30, 35);
            this.btnThemMoi.TabIndex = 5;
            this.btnThemMoi.Text = "+";
            this.btnThemMoi.UseVisualStyleBackColor = false;
            this.btnThemMoi.Click += new System.EventHandler(this.btnThemMoi_Click);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.BackColor = System.Drawing.Color.SteelBlue;
            this.btnTimKiem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Location = new System.Drawing.Point(210, 150);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(40, 35);
            this.btnTimKiem.TabIndex = 4;
            this.btnTimKiem.Text = "🔍";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimKiem.Location = new System.Drawing.Point(80, 157);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(120, 21);
            this.txtTimKiem.TabIndex = 3;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimKiem.Location = new System.Drawing.Point(10, 160);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(62, 15);
            this.lblTimKiem.TabIndex = 2;
            this.lblTimKiem.Text = "Tìm kiếm:";
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Items.AddRange(new object[] {
            "Trống",
            "Có khách",
            "Đã đặt",
            "Đã thanh toán",
            "Đang dọn"});
            this.cboTrangThai.Location = new System.Drawing.Point(10, 100);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(280, 23);
            this.cboTrangThai.TabIndex = 1;
            this.cboTrangThai.SelectedIndexChanged += new System.EventHandler(this.cboTrangThai_SelectedIndexChanged);
            // 
            // pnlLeft
            // 
            this.pnlLeft.Controls.Add(this.grpDanhSachBan);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(300, 661);
            this.pnlLeft.TabIndex = 0;
            this.pnlLeft.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLeft_Paint);
            // 
            // grpDanhSachBan
            // 
            this.grpDanhSachBan.Controls.Add(this.tabBan);
            this.grpDanhSachBan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDanhSachBan.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDanhSachBan.Location = new System.Drawing.Point(0, 0);
            this.grpDanhSachBan.Name = "grpDanhSachBan";
            this.grpDanhSachBan.Size = new System.Drawing.Size(300, 661);
            this.grpDanhSachBan.TabIndex = 0;
            this.grpDanhSachBan.TabStop = false;
            this.grpDanhSachBan.Text = "DANH SÁCH BÀN";
            // 
            // tabBan
            // 
            this.tabBan.Controls.Add(this.tabTatCa);
            this.tabBan.Controls.Add(this.tabTrong);
            this.tabBan.Controls.Add(this.tabCoKhach);
            this.tabBan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabBan.Location = new System.Drawing.Point(3, 18);
            this.tabBan.Name = "tabBan";
            this.tabBan.SelectedIndex = 0;
            this.tabBan.Size = new System.Drawing.Size(294, 640);
            this.tabBan.TabIndex = 0;
            // 
            // tabTatCa
            // 
            this.tabTatCa.Controls.Add(this.flpTatCa);
            this.tabTatCa.Location = new System.Drawing.Point(4, 25);
            this.tabTatCa.Name = "tabTatCa";
            this.tabTatCa.Padding = new System.Windows.Forms.Padding(3);
            this.tabTatCa.Size = new System.Drawing.Size(286, 611);
            this.tabTatCa.TabIndex = 0;
            this.tabTatCa.Text = "Tất cả";
            this.tabTatCa.UseVisualStyleBackColor = true;
            // 
            // flpTatCa
            // 
            this.flpTatCa.AutoScroll = true;
            this.flpTatCa.BackColor = System.Drawing.Color.White;
            this.flpTatCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpTatCa.Location = new System.Drawing.Point(3, 3);
            this.flpTatCa.Name = "flpTatCa";
            this.flpTatCa.Size = new System.Drawing.Size(280, 605);
            this.flpTatCa.TabIndex = 0;
            this.flpTatCa.Paint += new System.Windows.Forms.PaintEventHandler(this.flpTatCa_Paint);
            // 
            // tabTrong
            // 
            this.tabTrong.Controls.Add(this.flpTrong);
            this.tabTrong.Location = new System.Drawing.Point(4, 25);
            this.tabTrong.Name = "tabTrong";
            this.tabTrong.Padding = new System.Windows.Forms.Padding(3);
            this.tabTrong.Size = new System.Drawing.Size(286, 611);
            this.tabTrong.TabIndex = 1;
            this.tabTrong.Text = "Trống";
            this.tabTrong.UseVisualStyleBackColor = true;
            // 
            // flpTrong
            // 
            this.flpTrong.AutoScroll = true;
            this.flpTrong.BackColor = System.Drawing.Color.White;
            this.flpTrong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpTrong.Location = new System.Drawing.Point(3, 3);
            this.flpTrong.Name = "flpTrong";
            this.flpTrong.Size = new System.Drawing.Size(280, 605);
            this.flpTrong.TabIndex = 0;
            // 
            // tabCoKhach
            // 
            this.tabCoKhach.Controls.Add(this.flpCoKhach);
            this.tabCoKhach.Location = new System.Drawing.Point(4, 25);
            this.tabCoKhach.Name = "tabCoKhach";
            this.tabCoKhach.Size = new System.Drawing.Size(286, 611);
            this.tabCoKhach.TabIndex = 2;
            this.tabCoKhach.Text = "Có khách";
            this.tabCoKhach.UseVisualStyleBackColor = true;
            // 
            // flpCoKhach
            // 
            this.flpCoKhach.AutoScroll = true;
            this.flpCoKhach.BackColor = System.Drawing.Color.White;
            this.flpCoKhach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpCoKhach.Location = new System.Drawing.Point(0, 0);
            this.flpCoKhach.Name = "flpCoKhach";
            this.flpCoKhach.Size = new System.Drawing.Size(286, 611);
            this.flpCoKhach.TabIndex = 0;
            // 
            // pnlControl
            // 
            this.pnlControl.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlControl.Controls.Add(this.btnThongKe);
            this.pnlControl.Controls.Add(this.btnGopBan);
            this.pnlControl.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlControl.Location = new System.Drawing.Point(0, 661);
            this.pnlControl.Name = "pnlControl";
            this.pnlControl.Size = new System.Drawing.Size(1284, 50);
            this.pnlControl.TabIndex = 3;
            // 
            // btnThongKe
            // 
            this.btnThongKe.BackColor = System.Drawing.Color.DarkOrchid;
            this.btnThongKe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKe.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThongKe.ForeColor = System.Drawing.Color.White;
            this.btnThongKe.Location = new System.Drawing.Point(746, 6);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(120, 35);
            this.btnThongKe.TabIndex = 18;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // btnGopBan
            // 
            this.btnGopBan.BackColor = System.Drawing.Color.Purple;
            this.btnGopBan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGopBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGopBan.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGopBan.ForeColor = System.Drawing.Color.White;
            this.btnGopBan.Location = new System.Drawing.Point(390, 6);
            this.btnGopBan.Name = "btnGopBan";
            this.btnGopBan.Size = new System.Drawing.Size(120, 35);
            this.btnGopBan.TabIndex = 16;
            this.btnGopBan.Text = "Gộp bàn";
            this.btnGopBan.UseVisualStyleBackColor = false;
            this.btnGopBan.Click += new System.EventHandler(this.btnGopBan_Click);
            // 
            // FormQuanLyHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1284, 711);
            this.Controls.Add(this.pnlMain);
            this.MinimumSize = new System.Drawing.Size(1300, 750);
            this.Name = "FormQuanLyHoaDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "QUẢN LÝ QUÁN BAR - HỆ THỐNG QUẢN LÝ BÀN & HÓA ĐƠN";
            this.Load += new System.EventHandler(this.FormQuanLyBan_Load_1);
            this.pnlMain.ResumeLayout(false);
            this.pnlCenter.ResumeLayout(false);
            this.grpThucDon.ResumeLayout(false);
            this.grpThucDon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).EndInit();
            this.pnlRight.ResumeLayout(false);
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.grpMenu.ResumeLayout(false);
            this.grpMenu.PerformLayout();
            this.pnlLeft.ResumeLayout(false);
            this.grpDanhSachBan.ResumeLayout(false);
            this.tabBan.ResumeLayout(false);
            this.tabTatCa.ResumeLayout(false);
            this.tabTrong.ResumeLayout(false);
            this.tabCoKhach.ResumeLayout(false);
            this.pnlControl.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.GroupBox grpDanhSachBan;
        private System.Windows.Forms.TabControl tabBan;
        private System.Windows.Forms.TabPage tabTatCa;
        private System.Windows.Forms.FlowLayoutPanel flpTatCa;
        private System.Windows.Forms.TabPage tabTrong;
        private System.Windows.Forms.FlowLayoutPanel flpTrong;
        private System.Windows.Forms.TabPage tabCoKhach;
        private System.Windows.Forms.FlowLayoutPanel flpCoKhach;
        private System.Windows.Forms.Panel pnlCenter;
        private System.Windows.Forms.GroupBox grpThucDon;
        private System.Windows.Forms.DataGridView dgvHoaDon;
        private System.Windows.Forms.Button btnXoaMon;
        private System.Windows.Forms.Button btnThemMon;
        private System.Windows.Forms.FlowLayoutPanel flpChucNang;
        private System.Windows.Forms.Label lblBanDangChon;
        private System.Windows.Forms.Label lblDanhMuc;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnXoaBan;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.DateTimePicker dtpNgayDat;
        private System.Windows.Forms.Label lblNgayDat;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.TextBox txtMaBan;
        private System.Windows.Forms.Label lblMaBan;
        private System.Windows.Forms.GroupBox grpMenu;
        private System.Windows.Forms.Button btnThemMoi;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Panel pnlControl;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnGopBan;
    }
}
