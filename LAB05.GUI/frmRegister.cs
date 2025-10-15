using Lab05.BUS.Services;
using LAB05.BUS.Services;
using LAB05.DAL.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
    
namespace Lab05.GUI
{
    public partial class frmRegister : Form
    {
        private readonly FacultyService facultyService = new FacultyService();
        private readonly MajorService majorService = new MajorService();
        private readonly StudentService studentService = new StudentService();

        public frmRegister()
        {
            InitializeComponent();
        }

        private void frmRegister_Load(object sender, EventArgs e)
        {
            try
            {
                var listFaculties = facultyService.GetAll();
                FillFacultyCombobox(listFaculties);

                // === PHẦN CẬP NHẬT ĐỂ SỬA LỖI ===
                // Sau khi đã có danh sách Khoa, ta chủ động gọi sự kiện changed
                // để tải dữ liệu Chuyên ngành và Sinh viên cho khoa được chọn đầu tiên.
                if (cmbFaculty.Items.Count > 0)
                {
                    // Giả lập việc người dùng vừa chọn một mục
                    cmbFaculty_SelectedIndexChanged(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FillFacultyCombobox(List<Faculty> listFaculties)
        {
            this.cmbFaculty.DataSource = listFaculties;
            this.cmbFaculty.DisplayMember = "FacultyName";
            this.cmbFaculty.ValueMember = "FacultyID";
        }

        private void FillMajorCombobox(List<Major> listMajors)
        {
            this.cmbMajor.DataSource = listMajors;
            this.cmbMajor.DisplayMember = "Name";
            this.cmbMajor.ValueMember = "MajorID";
        }

        private void BindGrid(List<Student> listStudents)
        {
            dgvStudent.Rows.Clear();
            foreach (var item in listStudents)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells[0].Value = false; // Checkbox column
                dgvStudent.Rows[index].Cells[1].Value = item.StudentID;
                dgvStudent.Rows[index].Cells[2].Value = item.FullName;
                dgvStudent.Rows[index].Cells[3].Value = item.Faculty.FacultyName;
                dgvStudent.Rows[index].Cells[4].Value = item.AverageScore;
            }
        }

        private void cmbFaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFaculty.SelectedItem is Faculty selectedFaculty)
            {
                var listMajors = majorService.GetAllByFaculty(selectedFaculty.FacultyID);
                FillMajorCombobox(listMajors);

                var listStudents = studentService.GetAllHasNoMajorByFaculty(selectedFaculty.FacultyID);
                BindGrid(listStudents);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (cmbMajor.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn chuyên ngành!");
                return;
            }

            var listStudentToRegister = new List<string>();
            foreach (DataGridViewRow row in dgvStudent.Rows)
            {
                var isChecked = (bool?)row.Cells[0].Value ?? false;
                if (isChecked)
                {
                    listStudentToRegister.Add(row.Cells[1].Value.ToString());
                }
            }

            if (listStudentToRegister.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một sinh viên!");
                return;
            }

            int majorID = (int)cmbMajor.SelectedValue;
            studentService.RegisterMajor(listStudentToRegister, majorID);

            MessageBox.Show("Đăng ký chuyên ngành thành công!");
            // Tải lại danh sách sinh viên chưa có chuyên ngành của khoa hiện tại
            cmbFaculty_SelectedIndexChanged(sender, e);
        }
    }
}