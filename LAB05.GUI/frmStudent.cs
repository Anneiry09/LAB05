using Lab05.BUS.Services;
using LAB05.BUS.Services;
using LAB05.DAL.Models;
using LAB05.GUI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Lab05.GUI
{
    public partial class frmStudent : Form
    {
        private readonly StudentService studentService = new StudentService();
        private readonly FacultyService facultyService = new FacultyService();
        private string uploadedAvatarPath = string.Empty; // Lưu đường dẫn ảnh mới tải lên

        public frmStudent()
        {
            InitializeComponent();
        }

        private void frmStudent_Load(object sender, EventArgs e)
        {
            try
            {
                var listFaculties = facultyService.GetAll();
                var listStudents = studentService.GetAll();
                FillFacultyCombobox(listFaculties);
                BindGrid(listStudents);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BindGrid(List<Student> listStudents)
        {
            dgvStudent.Rows.Clear();
            foreach (var item in listStudents)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells[0].Value = item.StudentID;
                dgvStudent.Rows[index].Cells[1].Value = item.FullName;
                dgvStudent.Rows[index].Cells[2].Value = item.Faculty.FacultyName;
                dgvStudent.Rows[index].Cells[3].Value = item.AverageScore;
                dgvStudent.Rows[index].Cells[4].Value = item.Major != null ? item.Major.Name : "";
            }
        }

        private void FillFacultyCombobox(List<Faculty> listFaculties)
        {
            this.cmbFaculty.DataSource = listFaculties;
            this.cmbFaculty.DisplayMember = "FacultyName";
            this.cmbFaculty.ValueMember = "FacultyID";
        }

        private void ShowAvatar(string avatarName)
        {
            if (string.IsNullOrEmpty(avatarName))
            {
                picAvatar.Image = null;
            }
            else
            {
                string parentDirectory = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName;
                string imagePath = Path.Combine(parentDirectory, "Images", avatarName);
                if (File.Exists(imagePath))
                {
                    picAvatar.Image = Image.FromFile(imagePath);
                }
                else
                {
                    picAvatar.Image = null;
                }
            }
        }

        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string studentID = dgvStudent.Rows[e.RowIndex].Cells[0].Value.ToString();
                var student = studentService.FindById(studentID);
                if (student != null)
                {
                    txtStudentID.Text = student.StudentID;
                    txtFullName.Text = student.FullName;
                    txtAverageScore.Text = student.AverageScore.ToString();
                    cmbFaculty.SelectedValue = student.FacultyID;
                    ShowAvatar(student.Avatar);
                    uploadedAvatarPath = ""; // Reset đường dẫn ảnh tạm
                }
            }
        }

        private void btnAddUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation logic (cần tự thêm)
                var student = studentService.FindById(txtStudentID.Text) ?? new Student();

                student.StudentID = txtStudentID.Text;
                student.FullName = txtFullName.Text;
                student.AverageScore = float.Parse(txtAverageScore.Text);
                student.FacultyID = (int)cmbFaculty.SelectedValue;

                if (!string.IsNullOrEmpty(uploadedAvatarPath))
                {
                    string parentDirectory = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName;
                    string imageFolderPath = Path.Combine(parentDirectory, "Images");
                    if (!Directory.Exists(imageFolderPath))
                    {
                        Directory.CreateDirectory(imageFolderPath);
                    }
                    string extension = Path.GetExtension(uploadedAvatarPath);
                    string newFileName = $"{student.StudentID}{extension}";
                    string destinationPath = Path.Combine(imageFolderPath, newFileName);
                    File.Copy(uploadedAvatarPath, destinationPath, true);
                    student.Avatar = newFileName;
                }

                studentService.InsertUpdate(student);
                BindGrid(studentService.GetAll());
                MessageBox.Show("Cập nhật sinh viên thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}");
            }
        }

        private void chkUnregisterMajor_CheckedChanged(object sender, EventArgs e)
        {
            var listStudents = this.chkUnregisterMajor.Checked
                ? studentService.GetAllHasNoMajor()
                : studentService.GetAll();
            BindGrid(listStudents);
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                uploadedAvatarPath = ofd.FileName;
                picAvatar.Image = Image.FromFile(uploadedAvatarPath);
            }
        }

        // Mở form đăng ký chuyên ngành
        private void đăngKýChuyênNgànhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRegister frm = new frmRegister();
            frm.ShowDialog();
            // Sau khi form đăng ký đóng, tải lại danh sách sinh viên
            BindGrid(studentService.GetAll());
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy mã số sinh viên từ TextBox
                string studentID = txtStudentID.Text;

                // 2. Kiểm tra xem người dùng đã chọn sinh viên nào chưa
                if (string.IsNullOrEmpty(studentID))
                {
                    MessageBox.Show("Vui lòng chọn một sinh viên để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. Hiển thị hộp thoại xác nhận trước khi xóa
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                // 4. Nếu người dùng nhấn "Yes"
                if (result == DialogResult.Yes)
                {
                    // Gọi phương thức Delete từ StudentService
                    studentService.Delete(studentID);

                    MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Tải lại dữ liệu trên DataGridView
                    BindGrid(studentService.GetAll());

                    // Xóa trống các ô nhập liệu
                    ClearInputFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa sinh viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

            private void ClearInputFields()
        {
            txtStudentID.Text = "";
            txtFullName.Text = "";
            txtAverageScore.Text = "";
            cmbFaculty.SelectedIndex = 0;
            picAvatar.Image = null;
            uploadedAvatarPath = "";
        }
    }
}