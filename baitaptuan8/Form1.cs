using baitaptuan8.Model;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace baitaptuan8
{
    public partial class Form1 : Form
    {
        // Khởi tạo context kết nối DB và nguồn dữ liệu BindingSource
        SchoolContext db = new SchoolContext();
        BindingSource studentBindingSource = new BindingSource();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Tải dữ liệu từ database lên
            db.Students.Load();

            // Thiết lập nguồn dữ liệu cho BindingSource
            studentBindingSource.DataSource = db.Students.Local.ToBindingList();
            dgvStudents.DataSource = studentBindingSource;

            // Thực hiện Data Binding cho các control nhập liệu
            txtFullName.DataBindings.Add(
                "Text", studentBindingSource, "FullName", true, DataSourceUpdateMode.OnPropertyChanged);
            txtAge.DataBindings.Add(
                "Text", studentBindingSource, "Age", true, DataSourceUpdateMode.OnPropertyChanged);
            cmbMajor.DataBindings.Add(
                "Text", studentBindingSource, "Major", true, DataSourceUpdateMode.OnPropertyChanged);
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show("Vui lòng nhập họ tên!");
                    return;
                }

                var newStudent = new Student
                {
                    FullName = txtFullName.Text.Trim(),
                    Age = int.TryParse(txtAge.Text, out int age) ? age : 0,
                    Major = cmbMajor.Text
                };

                db.Students.Add(newStudent);
                db.SaveChanges(); // Sau lệnh này, dòng mới tự hiện lên Grid với ID thật [cite: 37]

                MessageBox.Show("Thêm sinh viên thành công!");

                // Thiết lập lại liên kết để các nút Kế tiếp/Trước đó hoạt động lại
                ResetDataBindings();
                studentBindingSource.MoveLast();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        // Hàm bổ trợ thiết lập lại Binding
        private void ResetDataBindings()
        {
            txtFullName.DataBindings.Clear();
            txtAge.DataBindings.Clear();
            cmbMajor.DataBindings.Clear();

            txtFullName.DataBindings.Add("Text", studentBindingSource, "FullName", true, DataSourceUpdateMode.OnPropertyChanged);
            txtAge.DataBindings.Add("Text", studentBindingSource, "Age", true, DataSourceUpdateMode.OnPropertyChanged);
            cmbMajor.DataBindings.Add("Text", studentBindingSource, "Major", true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (studentBindingSource.Current != null)
            {
                var confirm = MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        // Lấy đúng đối tượng đang được trỏ tới trên Grid 
                        var currentStudent = (Student)studentBindingSource.Current;

                        db.Students.Remove(currentStudent);
                        db.SaveChanges(); // Xóa trong Database [cite: 37]

                       // Không cần Load lại, Grid sẽ tự mất dòng đó [cite: 28]
                        MessageBox.Show("Đã xóa thành công!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi xóa: " + ex.Message);
                    }
                }
            }
        }

        // 3. Chức năng Sửa thông tin
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                db.SaveChanges(); // BindingSource đã tự cập nhật dữ liệu vào object
                dgvStudents.Refresh(); // Làm mới hiển thị trên lưới
                MessageBox.Show("Cập nhật thông tin thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // 4. Điều hướng về phía trước
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            studentBindingSource.MovePrevious();
        }

        // 5. Điều hướng về phía sau
        private void btnNext_Click(object sender, EventArgs e)
        {
            studentBindingSource.MoveNext();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            // Ngắt kết nối để việc gõ phím không đè lên sinh viên cũ
            txtFullName.DataBindings.Clear();
            txtAge.DataBindings.Clear();
            cmbMajor.DataBindings.Clear();

            txtFullName.Text = "";
            txtAge.Text = "";
            cmbMajor.SelectedIndex = -1;
            txtFullName.Focus();
        }
    }
}
