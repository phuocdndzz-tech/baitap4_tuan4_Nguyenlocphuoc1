using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace baitap4_tuan4_Nguyenlocphuoc
{
    public partial class Form1 : Form
    {
        private readonly BindingList<NhanVien> _danhSachNV = new BindingList<NhanVien>();

        public Form1()
        {
            InitializeComponent();
        }

        private void CauHinhGrid()
        {
            dgvNhanVien.AutoGenerateColumns = false;
            dgvNhanVien.DataSource = _danhSachNV;

            if (dgvNhanVien.Columns.Count >= 3)
            {
                dgvNhanVien.Columns[0].DataPropertyName = nameof(NhanVien.MSNV);
                dgvNhanVien.Columns[1].DataPropertyName = nameof(NhanVien.TenNV);
                dgvNhanVien.Columns[2].DataPropertyName = nameof(NhanVien.LuongCB);
            }
        }

        private void NapDuLieuMau()
        {
            _danhSachNV.Add(new NhanVien
            {
                MSNV = "NV001",
                TenNV = "Nguyễn Thị Thu Hiền",
                LuongCB = 8500000
            });
        }

        private void SuaNhanVien()
        {
            if (dgvNhanVien.CurrentRow == null || dgvNhanVien.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int index = dgvNhanVien.CurrentRow.Index;
            NhanVien current = _danhSachNV[index];

            using (var frm = new FormNhanVien(current))
            {
                if (frm.ShowDialog(this) == DialogResult.OK && frm.ThongTinNV != null)
                {
                    _danhSachNV[index] = frm.ThongTinNV;
                    dgvNhanVien.Refresh();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SuaNhanVien();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            SuaNhanVien();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CauHinhGrid();
            NapDuLieuMau();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (var frm = new FormNhanVien())
            {
                if (frm.ShowDialog(this) == DialogResult.OK && frm.ThongTinNV != null)
                {
                    _danhSachNV.Add(frm.ThongTinNV);
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null || dgvNhanVien.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int index = dgvNhanVien.CurrentRow.Index;
            NhanVien target = _danhSachNV[index];

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa nhân viên \"{target.TenNV}\" ({target.MSNV})?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _danhSachNV.RemoveAt(index);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }

    public class NhanVien
    {
        public string MSNV { get; set; } = string.Empty;
        public string TenNV { get; set; } = string.Empty;
        public decimal LuongCB { get; set; }
    }
}