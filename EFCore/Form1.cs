using EFCore.model;
using Microsoft.EntityFrameworkCore;
namespace EFCore
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private async void Form1_Load(object sender, EventArgs e)
        {
            lblTrangThai.Text = "Sẵn sàng. Hãy chạy Migration trước khi dùng (xem README.md).";
            await TaiDanhSach();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private async void bntThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }
            if (!double.TryParse(txtDiem.Text, out double diem))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }
            try
            {
                using (var context = new AppDbContext())
                {
                    context.Student.Add(new Student { name = txtName.Text, gray = diem });
                    await context.SaveChangesAsync();
                }
                lblTrangThai.Text = "Đã thêm sinh viên mới!";
                lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
                txtName.Clear();
                txtDiem.Clear();
                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = System.Drawing.Color.Red;
            }
        }

        private async void bntLoad_Click(object sender, EventArgs e)
        {
            await TaiDanhSach();
        }
        private async Task TaiDanhSach()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    List<Student> danhSach = await context.Student.ToListAsync();
                    dgvStudent.DataSource = null;
                    dgvStudent.DataSource = danhSach;

                    // Đổi tên hiển thị 3 cột đầu mà không ảnh hưởng dữ liệu bên dưới
                    if (dgvStudent.Columns["id"] != null)
                        dgvStudent.Columns["id"].HeaderText = "Mã số SV";

                    if (dgvStudent.Columns["name"] != null)
                        dgvStudent.Columns["name"].HeaderText = "Họ và tên";

                    if (dgvStudent.Columns["gray"] != null)
                        dgvStudent.Columns["gray"].HeaderText = "Điểm TB";

                    lblTrangThai.Text = $"Đã tải {danhSach.Count} sinh viên.";
                    lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
                }
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void dgvStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvStudent.CurrentRow?.DataBoundItem is Student sv)
            {
                txtID.Text = sv.id.ToString();
                txtName.Text = sv.name;
                txtDiem.Text = sv.gray.ToString();
            }
        }

        private async void bntSua_Click(object sender, EventArgs e)
        {
            if (dgvStudent.CurrentRow?.DataBoundItem is not Student svDangChon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }
            if (!double.TryParse(txtDiem.Text, out double diemMoi))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }
            try
            {
                using (var context = new AppDbContext())
                {
                    Student sv = await context.Student.FindAsync(svDangChon.id);
                    if (sv != null)
                    {
                        sv.name = txtName.Text;
                        sv.gray = diemMoi;

                        await context.SaveChangesAsync();
                    }
                }
                lblTrangThai.Text = "Đã cập nhật thông tin!";
                lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = System.Drawing.Color.Red;
            }
        }

        private async void bntXoa_Click(object sender, EventArgs e)
        {
            if (dgvStudent.CurrentRow?.DataBoundItem is not Student svDangChon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!");
                return;
            }
            DialogResult ketQua = MessageBox.Show(
            $"Bạn có chắc muốn xóa \"{svDangChon.name}\"?",
            "Xác nhận xóa",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
            );
            if (ketQua != DialogResult.Yes) return;
            try
            {
                using (var context = new AppDbContext())
                {
                    Student sv = await context.Student.FindAsync(svDangChon.id);
                    if (sv != null)
                    {
                        context.Student.Remove(sv);
                        await context.SaveChangesAsync();
                    }
                }
                lblTrangThai.Text = "Đã xóa sinh viên!";



                lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
                txtName.Clear();
                txtDiem.Clear();
                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}
