using LAB05.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace LAB05.BUS.Services
{

    public class StudentService
    {
        public List<Student> GetAll()
        {
            StudentContextDB context = new StudentContextDB();
            return context.Student.ToList();
        }

        public List<Student> GetAllHasNoMajor()
        {
            StudentContextDB context = new StudentContextDB();
            return context.Student.Where(p => p.MajorID == null).ToList();
        }

        public List<Student> GetAllHasNoMajorByFaculty(int facultyID)
        {
            StudentContextDB context = new  StudentContextDB();
            return context.Student.Where(p => p.MajorID == null && p.FacultyID == facultyID).ToList();
        }

        public Student FindById(string studentId)
        {
            StudentContextDB context = new StudentContextDB();
            return context.Student.FirstOrDefault(p => p.StudentID == studentId);
        }

        public void InsertUpdate(Student s)
        {
            StudentContextDB context = new StudentContextDB();
            context.Student.AddOrUpdate(s);
            context.SaveChanges();
        }

        public void RegisterMajor(List<string> listStudentID, int majorID)
        {
            StudentContextDB context = new StudentContextDB();
            var major = context.Major.FirstOrDefault(p => p.MajorID == majorID);
            if (major == null) return;

            foreach (var studentID in listStudentID)
            {
                var student = context.Student.FirstOrDefault(s => s.StudentID == studentID);
                if (student != null)
                {
                    student.MajorID = major.MajorID;
                }
            }
            context.SaveChanges();
        }

        public void Delete(string studentID)
        {
            // Tạo một đối tượng context để làm việc với CSDL
            StudentContextDB context = new StudentContextDB();

            // Tìm sinh viên trong CSDL dựa trên mã số được cung cấp
            var studentToDelete = context.Student.FirstOrDefault(s => s.StudentID == studentID);

            // Nếu tìm thấy sinh viên
            if (studentToDelete != null)
            {
                // Ra lệnh xóa sinh viên khỏi context
                context.Student.Remove(studentToDelete);

                // Lưu các thay đổi vào CSDL
                context.SaveChanges();
            }
        }
    }
}