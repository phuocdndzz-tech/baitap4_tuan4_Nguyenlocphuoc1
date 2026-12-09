namespace baitap4_tuan4_Nguyenlocphuoc
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvNhanVien = new DataGridView();
            colMSNV = new DataGridViewTextBoxColumn();
            colTenNV = new DataGridViewTextBoxColumn();
            colLuongCB = new DataGridViewTextBoxColumn();
            btnThem = new Button();
            btnsua = new Button();
            btnXoa = new Button();
            btnDong = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            SuspendLayout();
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.BackgroundColor = SystemColors.ButtonHighlight;
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhanVien.Columns.AddRange(new DataGridViewColumn[] { colMSNV, colTenNV, colLuongCB });
            dgvNhanVien.Location = new Point(25, 12);
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.Size = new Size(371, 277);
            dgvNhanVien.TabIndex = 0;
            // 
            // colMSNV
            // 
            colMSNV.HeaderText = "MSNV";
            colMSNV.Name = "colMSNV";
            colMSNV.Width = 70;
            // 
            // colTenNV
            // 
            colTenNV.HeaderText = "Tên NV";
            colTenNV.Name = "colTenNV";
            colTenNV.Width = 160;
            // 
            // colLuongCB
            // 
            colLuongCB.HeaderText = "Lương CB";
            colLuongCB.Name = "colLuongCB";
            // 
            // btnThem
            // 
            btnThem.BackColor = SystemColors.ControlDark;
            btnThem.Location = new Point(402, 12);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(96, 39);
            btnThem.TabIndex = 1;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnsua
            // 
            btnsua.BackColor = SystemColors.ButtonShadow;
            btnsua.Location = new Point(402, 57);
            btnsua.Name = "btnsua";
            btnsua.Size = new Size(96, 36);
            btnsua.TabIndex = 2;
            btnsua.Text = "Sửa";
            btnsua.UseVisualStyleBackColor = false;
            btnsua.Click += button2_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = SystemColors.ButtonShadow;
            btnXoa.Location = new Point(402, 99);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(96, 32);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnDong
            // 
            btnDong.BackColor = SystemColors.ButtonShadow;
            btnDong.Location = new Point(402, 137);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(96, 35);
            btnDong.TabIndex = 4;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(504, 301);
            Controls.Add(btnDong);
            Controls.Add(btnXoa);
            Controls.Add(btnsua);
            Controls.Add(btnThem);
            Controls.Add(dgvNhanVien);
            Name = "Form1";
            Text = "List View";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvNhanVien;
        private Button btnThem;
        private Button btnsua;
        private Button btnXoa;
        private Button btnDong;
        private DataGridViewTextBoxColumn colMSNV;
        private DataGridViewTextBoxColumn colTenNV;
        private DataGridViewTextBoxColumn colLuongCB;
    }
}
