using System;
using System.Globalization;
using System.Windows.Forms;

namespace baitap4_tuan4_Nguyenlocphuoc
{
    public partial class FormNhanVien : Form
    {
        public NhanVien? ThongTinNV { get; private set; }
        private readonly bool _isEdit;

        public FormNhanVien(NhanVien? nv = null)
        {
            InitializeComponent();
            _isEdit = nv != null;

            if (_isEdit && nv != null)
            {
                txtMSNV.Text = nv.MSNV;
                txtTenNV.Text = nv.TenNV;
                txtLuongCB.Text = nv.LuongCB.ToString(CultureInfo.InvariantCulture);
            }
        }
        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }
        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void FormNhanVien_Load(object sender, EventArgs e)
        {
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            string msnv = txtMSNV.Text.Trim();
            string tenNV = txtTenNV.Text.Trim();
            string luongText = txtLuongCB.Text.Trim();

            if (string.IsNullOrWhiteSpace(msnv) || string.IsNullOrWhiteSpace(tenNV))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ MSNV và Tên nhân viên.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if ((!decimal.TryParse(luongText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal luong) &&
                 !decimal.TryParse(luongText, NumberStyles.Number, CultureInfo.CurrentCulture, out luong)) || luong < 0)
            {
                MessageBox.Show("Lương căn bản phải là số không âm.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLuongCB.Focus();
                return;
            }

            ThongTinNV = new NhanVien
            {
                MSNV = msnv,
                TenNV = tenNV,
                LuongCB = luong
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}