namespace Winform_QLSV.GUI
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            groupBox1 = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtMaLop = new TextBox();
            cboKhoa = new ComboBox();
            txtDiaChi = new TextBox();
            cboQueQuan = new ComboBox();
            dtpNgayNhapHoc = new DateTimePicker();
            rbNu = new RadioButton();
            rbNam = new RadioButton();
            dtpNgaySinh = new DateTimePicker();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            txtHoTen = new TextBox();
            txtMaSV = new TextBox();
            dgvSinhVien = new DataGridView();
            colMaSV = new DataGridViewTextBoxColumn();
            colHoten = new DataGridViewTextBoxColumn();
            colNgaysinh = new DataGridViewTextBoxColumn();
            colGioitinh = new DataGridViewTextBoxColumn();
            colNgaynhaphoc = new DataGridViewTextBoxColumn();
            colQuequan = new DataGridViewTextBoxColumn();
            colDiachi = new DataGridViewTextBoxColumn();
            colKhoa = new DataGridViewTextBoxColumn();
            colMalop = new DataGridViewTextBoxColumn();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            btnLamMoi = new Button();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.PowderBlue;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1436, 81);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(570, 18);
            label1.Name = "label1";
            label1.Size = new Size(347, 46);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ SINH VIÊN";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.LightSeaGreen;
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtMaLop);
            groupBox1.Controls.Add(cboKhoa);
            groupBox1.Controls.Add(txtDiaChi);
            groupBox1.Controls.Add(cboQueQuan);
            groupBox1.Controls.Add(dtpNgayNhapHoc);
            groupBox1.Controls.Add(rbNu);
            groupBox1.Controls.Add(rbNam);
            groupBox1.Controls.Add(dtpNgaySinh);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtHoTen);
            groupBox1.Controls.Add(txtMaSV);
            groupBox1.Location = new Point(0, 79);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(407, 407);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 128);
            label4.Name = "label4";
            label4.Size = new Size(77, 20);
            label4.TabIndex = 23;
            label4.Text = "Ngày sinh:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 87);
            label3.Name = "label3";
            label3.Size = new Size(76, 20);
            label3.TabIndex = 22;
            label3.Text = "Họ và tên:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 48);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 21;
            label2.Text = "Mã sv:";
            // 
            // txtMaLop
            // 
            txtMaLop.Location = new Point(136, 370);
            txtMaLop.Name = "txtMaLop";
            txtMaLop.Size = new Size(265, 27);
            txtMaLop.TabIndex = 20;
            // 
            // cboKhoa
            // 
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Items.AddRange(new object[] { "Công nghệ Thông tin", "Công nghệ Sinh học", "Công nghệ Thực phẩm", "Cơ khí", "Điện", "Du lịch", "Kế toán", "Khoa học Máy tính", "Khoa học Tự nhiên", "Kinh tế", "Kỹ thuật Phần mềm", "Luật", "Marketing", "Ngôn ngữ Anh", "Ngôn ngữ Nhật", "Ngôn ngữ Trung", "Quản trị Kinh doanh", "Sư phạm Toán", "Sư phạm Tin học", "Sư phạm Ngữ văn", "Tài chính - Ngân hàng", "Xây dựng", "Y học", "Dược học" });
            cboKhoa.Location = new Point(136, 330);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(265, 28);
            cboKhoa.TabIndex = 19;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(136, 290);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(265, 27);
            txtDiaChi.TabIndex = 18;
            // 
            // cboQueQuan
            // 
            cboQueQuan.FormattingEnabled = true;
            cboQueQuan.Items.AddRange(new object[] { "An Giang", "Bà Rịa - Vũng Tàu", "Bắc Giang", "Bắc Kạn", "Bạc Liêu", "Bắc Ninh", "Bến Tre", "Bình Định", "Bình Dương", "Bình Phước", "Bình Thuận", "Cà Mau", "Cao Bằng", "Cần Thơ", "Đà Nẵng", "Đắk Lắk", "Đắk Nông", "Điện Biên", "Đồng Nai", "Đồng Tháp", "Gia Lai", "Hà Giang", "Hà Nam", "Hà Nội", "Hà Tĩnh", "Hải Dương", "Hải Phòng", "Hậu Giang", "Hòa Bình", "Hồ Chí Minh", "Hưng Yên", "Khánh Hòa", "Kiên Giang", "Kon Tum", "Lai Châu", "Lâm Đồng", "Lạng Sơn", "Lào Cai", "Long An", "Nam Định", "Nghệ An", "Ninh Bình", "Ninh Thuận", "Phú Thọ", "Phú Yên", "Quảng Bình", "Quảng Nam", "Quảng Ngãi", "Quảng Ninh", "Quảng Trị", "Sóc Trăng", "Sơn La", "Tây Ninh", "Thái Bình", "Thái Nguyên", "Thanh Hóa", "Thừa Thiên Huế", "Tiền Giang", "Trà Vinh", "Tuyên Q" });
            cboQueQuan.Location = new Point(136, 246);
            cboQueQuan.Name = "cboQueQuan";
            cboQueQuan.Size = new Size(265, 28);
            cboQueQuan.TabIndex = 17;
            // 
            // dtpNgayNhapHoc
            // 
            dtpNgayNhapHoc.Location = new Point(136, 203);
            dtpNgayNhapHoc.Name = "dtpNgayNhapHoc";
            dtpNgayNhapHoc.Size = new Size(265, 27);
            dtpNgayNhapHoc.TabIndex = 16;
            // 
            // rbNu
            // 
            rbNu.AutoSize = true;
            rbNu.Location = new Point(284, 165);
            rbNu.Name = "rbNu";
            rbNu.Size = new Size(50, 24);
            rbNu.TabIndex = 15;
            rbNu.TabStop = true;
            rbNu.Text = "Nữ";
            rbNu.UseVisualStyleBackColor = true;
            // 
            // rbNam
            // 
            rbNam.AutoSize = true;
            rbNam.Location = new Point(202, 165);
            rbNam.Name = "rbNam";
            rbNam.Size = new Size(62, 24);
            rbNam.TabIndex = 14;
            rbNam.TabStop = true;
            rbNam.Text = "Nam";
            rbNam.UseVisualStyleBackColor = true;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Location = new Point(136, 125);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(265, 27);
            dtpNgaySinh.TabIndex = 13;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(14, 373);
            label10.Name = "label10";
            label10.Size = new Size(62, 20);
            label10.TabIndex = 12;
            label10.Text = "Mã Lớp:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(14, 333);
            label9.Name = "label9";
            label9.Size = new Size(46, 20);
            label9.TabIndex = 11;
            label9.Text = "Khoa:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(14, 290);
            label8.Name = "label8";
            label8.Size = new Size(60, 20);
            label8.TabIndex = 10;
            label8.Text = "Địa Chỉ:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 247);
            label7.Name = "label7";
            label7.Size = new Size(78, 20);
            label7.TabIndex = 9;
            label7.Text = "Quê Quán:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 205);
            label6.Name = "label6";
            label6.Size = new Size(118, 20);
            label6.TabIndex = 8;
            label6.Text = "Ngày Nhập Học:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 165);
            label5.Name = "label5";
            label5.Size = new Size(71, 20);
            label5.TabIndex = 7;
            label5.Text = "Giới Tính:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(136, 83);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(265, 27);
            txtHoTen.TabIndex = 5;
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(136, 43);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(265, 27);
            txtMaSV.TabIndex = 2;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Columns.AddRange(new DataGridViewColumn[] { colMaSV, colHoten, colNgaysinh, colGioitinh, colNgaynhaphoc, colQuequan, colDiachi, colKhoa, colMalop });
            dgvSinhVien.Location = new Point(407, 127);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersWidth = 40;
            dgvSinhVien.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(1029, 359);
            dgvSinhVien.TabIndex = 2;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            dgvSinhVien.RowPostPaint += dgvSinhVien_RowPostPaint;
            // 
            // colMaSV
            // 
            colMaSV.DataPropertyName = "MaSV";
            colMaSV.FillWeight = 80F;
            colMaSV.HeaderText = "Mã sv";
            colMaSV.MinimumWidth = 6;
            colMaSV.Name = "colMaSV";
            colMaSV.ReadOnly = true;
            // 
            // colHoten
            // 
            colHoten.DataPropertyName = "HoTen";
            colHoten.HeaderText = "Họ và tên";
            colHoten.MinimumWidth = 6;
            colHoten.Name = "colHoten";
            colHoten.ReadOnly = true;
            // 
            // colNgaysinh
            // 
            colNgaysinh.DataPropertyName = "NgaySinh";
            colNgaysinh.HeaderText = "Ngày sinh";
            colNgaysinh.MinimumWidth = 6;
            colNgaysinh.Name = "colNgaysinh";
            colNgaysinh.ReadOnly = true;
            // 
            // colGioitinh
            // 
            colGioitinh.DataPropertyName = "GioiTinh";
            colGioitinh.HeaderText = "Giới tính";
            colGioitinh.MinimumWidth = 6;
            colGioitinh.Name = "colGioitinh";
            colGioitinh.ReadOnly = true;
            // 
            // colNgaynhaphoc
            // 
            colNgaynhaphoc.DataPropertyName = "NgayNhapHoc";
            colNgaynhaphoc.HeaderText = "Ngày nhập học";
            colNgaynhaphoc.MinimumWidth = 6;
            colNgaynhaphoc.Name = "colNgaynhaphoc";
            colNgaynhaphoc.ReadOnly = true;
            // 
            // colQuequan
            // 
            colQuequan.DataPropertyName = "QueQuan";
            colQuequan.HeaderText = "Quê Quán";
            colQuequan.MinimumWidth = 6;
            colQuequan.Name = "colQuequan";
            colQuequan.ReadOnly = true;
            // 
            // colDiachi
            // 
            colDiachi.DataPropertyName = "DiaChi";
            colDiachi.HeaderText = "Địa chỉ";
            colDiachi.MinimumWidth = 6;
            colDiachi.Name = "colDiachi";
            colDiachi.ReadOnly = true;
            // 
            // colKhoa
            // 
            colKhoa.DataPropertyName = "Khoa";
            colKhoa.HeaderText = "Khoa";
            colKhoa.MinimumWidth = 6;
            colKhoa.Name = "colKhoa";
            colKhoa.ReadOnly = true;
            // 
            // colMalop
            // 
            colMalop.DataPropertyName = "MaLop";
            colMalop.HeaderText = "Mã Lớp";
            colMalop.MinimumWidth = 6;
            colMalop.Name = "colMalop";
            colMalop.ReadOnly = true;
            // 
            // button1
            // 
            button1.BackColor = Color.IndianRed;
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            button1.Location = new Point(413, 491);
            button1.Name = "button1";
            button1.Size = new Size(111, 53);
            button1.TabIndex = 3;
            button1.Text = "Thêm";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnThem_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.IndianRed;
            button2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            button2.Location = new Point(757, 491);
            button2.Name = "button2";
            button2.Size = new Size(111, 53);
            button2.TabIndex = 4;
            button2.Text = "Xóa";
            button2.UseVisualStyleBackColor = false;
            button2.Click += btnXoa_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.IndianRed;
            button3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            button3.Location = new Point(588, 490);
            button3.Name = "button3";
            button3.Size = new Size(111, 53);
            button3.TabIndex = 5;
            button3.Text = "Sửa";
            button3.UseVisualStyleBackColor = false;
            button3.Click += btnSua_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.IndianRed;
            btnLamMoi.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnLamMoi.Location = new Point(1234, 491);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(111, 53);
            btnLamMoi.TabIndex = 6;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.ClientSizeChanged += btnLamMoi_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(415, 91);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Tìm kiếm sinh viên";
            txtTimKiem.Size = new Size(266, 27);
            txtTimKiem.TabIndex = 7;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.Aquamarine;
            btnTimKiem.Location = new Point(687, 88);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(47, 33);
            btnTimKiem.TabIndex = 8;
            btnTimKiem.Text = "🔍 ";
            btnTimKiem.UseVisualStyleBackColor = false;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1436, 555);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnLamMoi);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dgvSinhVien);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Location = new Point(12, 50);
            Name = "Form1";
            Text = "Form1";
            Click += btnSua_Click;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private GroupBox groupBox1;
        private DateTimePicker dtpNgaySinh;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;

        private TextBox txtHoTen;
    
        private TextBox txtMaSV;
        private TextBox txtDiaChi;
        private ComboBox cboQueQuan;
        private DateTimePicker dtpNgayNhapHoc;
        private RadioButton rbNu;
        private RadioButton rbNam;
        private ComboBox cboKhoa;
        private TextBox txtMaLop;
        private DataGridView dgvSinhVien;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button btnLamMoi;
        private DataGridViewTextBoxColumn colMaSV;
        private DataGridViewTextBoxColumn colHoten;
        private DataGridViewTextBoxColumn colNgaysinh;
        private DataGridViewTextBoxColumn colGioitinh;
        private DataGridViewTextBoxColumn colNgaynhaphoc;
        private DataGridViewTextBoxColumn colQuequan;
        private DataGridViewTextBoxColumn colDiachi;
        private DataGridViewTextBoxColumn colKhoa;
        private DataGridViewTextBoxColumn colMalop;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
    }
}