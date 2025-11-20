using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace StudentManager
{
    public partial class Form1 : Form
    {
        List<Student> students = new List<Student>();

        public Form1()
        {
            InitializeComponent();
            cboGioTinh.Items.Clear();
            cboGioTinh.Items.Add("Nam");
            cboGioTinh.Items.Add("Nữ");
            cboGioTinh.SelectedIndex = 0;
            dgvStudents.CellClick += dgvStudents_CellClick;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên.");
                return;
            }

            Student s = new Student()
            {
                Name = txtName.Text.Trim(),
                Gender = cboGioTinh.Text,
                Class = txtClass.Text.Trim()
            };

            students.Add(s);
            RefreshGrid();
            ClearInputs();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow != null && dgvStudents.CurrentRow.Index >= 0 && dgvStudents.CurrentRow.Index < students.Count)
            {
                int index = dgvStudents.CurrentRow.Index;
                students[index].Name = txtName.Text.Trim();
                students[index].Gender = cboGioTinh.Text;
                students[index].Class = txtClass.Text.Trim();
                RefreshGrid();
                ClearInputs();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow != null && dgvStudents.CurrentRow.Index >= 0 && dgvStudents.CurrentRow.Index < students.Count)
            {
                int index = dgvStudents.CurrentRow.Index;
                var confirm = MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    students.RemoveAt(index);
                    RefreshGrid();
                    ClearInputs();
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtName.Text.Trim().ToLower();
            var result = students.FindAll(s => s.Name != null && s.Name.ToLower().Contains(keyword));
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = result;
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvStudents.Rows.Count)
            {
                var row = dgvStudents.Rows[e.RowIndex];
                txtName.Text = row.Cells[0].Value?.ToString() ?? "";
                cboGioTinh.Text = row.Cells[1].Value?.ToString() ?? "Nam";
                txtClass.Text = row.Cells[2].Value?.ToString() ?? "";
            }
        }

        private void RefreshGrid()
        {
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = students;
        }

        private void ClearInputs()
        {
            txtName.Text = "";
            txtClass.Text = "";
            cboGioTinh.SelectedIndex = 0;
        }
    }
}
