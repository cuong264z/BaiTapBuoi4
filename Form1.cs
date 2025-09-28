using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTB4
{
    public partial class FrmQLTTSV : Form
    {
        public FrmQLTTSV()
        {
            InitializeComponent();
        }

        private void labCN_Click(object sender, EventArgs e)
        {

        }

        private void dgvTT_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTT.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvTT.SelectedRows[0];
                txtMa.Text = row.Cells[0].Value?.ToString();
                txtHoten.Text = row.Cells[1].Value?.ToString();
                string gender = row.Cells[2].Value?.ToString();
                if (gender == "Nam") radNam.Checked = true;
                else radNu.Checked = true;
                txtDiem.Text = row.Cells[3].Value?.ToString();
                cmbCN.Text = row.Cells[4].Value?.ToString();
            }
        }

        private void FrmQLTTSV_Load(object sender, EventArgs e)
        {
            cmbCN.SelectedIndex = 0;
        }
        private int GetSelectedRow(string maSV)
        {
            for (int i = 0; i < dgvTT.Rows.Count; i++)
            {
                if (dgvTT.Rows[i].Cells[0].Value.ToString() == maSV)
                    return i;
            }
            return -1;
        }
        private void InsertUpdate(int selectedRow)
        {
            dgvTT.Rows[selectedRow].Cells[0].Value = txtMa.Text;
            dgvTT.Rows[selectedRow].Cells[1].Value = txtHoten.Text;
            dgvTT.Rows[selectedRow].Cells[2].Value = radNu.Checked ? "Nữ" : "Nam";
            dgvTT.Rows[selectedRow].Cells[3].Value = float.Parse(txtDiem.Text).ToString();
            dgvTT.Rows[selectedRow].Cells[4].Value = cmbCN.Text;
        }
        private void butThem_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == "" || txtHoten.Text == "" || txtDiem.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            int selectedRow = GetSelectedRow(txtMa.Text);

            if (selectedRow == -1) // chưa có, thêm mới
            {
                dgvTT.Rows.Add(txtMa.Text, txtHoten.Text,
                    radNu.Checked ? "Nữ" : "Nam",
                    float.Parse(txtDiem.Text).ToString(),
                    cmbCN.Text);

                MessageBox.Show("Thêm mới dữ liệu thành công!");
            }
            else // đã có, cập nhật
            {
                InsertUpdate(selectedRow);
                MessageBox.Show("Cập nhật dữ liệu thành công!");
            }

            DemNN();
        }
        private void DemNN()
        {
            int male = 0, female = 0;
            foreach (DataGridViewRow row in dgvTT.Rows)
            {
                if (row.Cells[2].Value != null)
                {
                    if (row.Cells[2].Value.ToString() == "Nam") male++;
                    else female++;
                }
            }
            txtTNam.Text = "" + male;
            txtTNu.Text = "" + female;
        }

        private void butXoa_Click(object sender, EventArgs e)
        {
            int selectedRow = GetSelectedRow(txtMa.Text);

            if (selectedRow == -1)
            {
                MessageBox.Show("Không tìm thấy MSSV cần xóa!");
                return;
            }

            DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa không?", "Xác nhận",
                                              MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                dgvTT.Rows.RemoveAt(selectedRow);
                MessageBox.Show("Xóa sinh viên thành công!");
            }

            DemNN();
        }
    }
}
