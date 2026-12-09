namespace baitap4_tuan4_Nguyenlocphuoc
{
    partial class FormNhanVien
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
            btnDongY = new Button();
            btnBoQua = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtMSNV = new TextBox();
            txtTenNV = new TextBox();
            txtLuongCB = new TextBox();
            SuspendLayout();
            // 
            // btnDongY
            // 
            btnDongY.BackColor = SystemColors.AppWorkspace;
            btnDongY.Location = new Point(62, 117);
            btnDongY.Name = "btnDongY";
            btnDongY.Size = new Size(82, 32);
            btnDongY.TabIndex = 0;
            btnDongY.Text = "Đồng Ý";
            btnDongY.UseVisualStyleBackColor = false;
            btnDongY.Click += btnDongY_Click;
            // 
            // btnBoQua
            // 
            btnBoQua.BackColor = SystemColors.AppWorkspace;
            btnBoQua.Location = new Point(188, 117);
            btnBoQua.Name = "btnBoQua";
            btnBoQua.Size = new Size(82, 32);
            btnBoQua.TabIndex = 1;
            btnBoQua.Text = "Bỏ Qua";
            btnBoQua.UseVisualStyleBackColor = false;
            btnBoQua.Click += btnBoQua_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 18);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 2;
            label1.Text = "MSNV:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 50);
            label2.Name = "label2";
            label2.Size = new Size(84, 15);
            label2.TabIndex = 3;
            label2.Text = "Tên nhân viên:";
            label2.Click += this.label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 86);
            label3.Name = "label3";
            label3.Size = new Size(89, 15);
            label3.TabIndex = 4;
            label3.Text = "Lương căn bản:";
            label3.Click += this.label3_Click;
            // 
            // txtMSNV
            // 
            txtMSNV.Location = new Point(131, 10);
            txtMSNV.Name = "txtMSNV";
            txtMSNV.Size = new Size(110, 23);
            txtMSNV.TabIndex = 5;
            // 
            // txtTenNV
            // 
            txtTenNV.Location = new Point(131, 50);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.Size = new Size(201, 23);
            txtTenNV.TabIndex = 6;
            // 
            // txtLuongCB
            // 
            txtLuongCB.Location = new Point(131, 79);
            txtLuongCB.Name = "txtLuongCB";
            txtLuongCB.Size = new Size(110, 23);
            txtLuongCB.TabIndex = 7;
            // 
            // FormNhanVien
            // 
            AcceptButton = btnDongY;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnBoQua;
            ClientSize = new Size(344, 161);
            Controls.Add(txtLuongCB);
            Controls.Add(txtTenNV);
            Controls.Add(txtMSNV);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnBoQua);
            Controls.Add(btnDongY);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "FormNhanVien";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nhân Viên";
            Load += FormNhanVien_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDongY;
        private Button btnBoQua;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtMSNV;
        private TextBox txtTenNV;
        private TextBox txtLuongCB;
    }
}