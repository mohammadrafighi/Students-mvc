using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MvcStudent.Models
{
    public class StudentRepository
    {
        private static List<Student> Students = new List<Student>();
        public IEnumerable<Student> GetAll() => Students;
        public static int Nextid = 1;
        public Student GetbyId(int id) => Students.FirstOrDefault(s => s.Id == id);
        public void Add(Student student)
        {
            student.Id = Nextid++;
            Students.Add(student);
        }
        public void Update(Student student)
        {
            var update = GetbyId(student.Id);
            if(update != null)
            {
                update.Name = student.Name;
                update.Major = student.Major;
                update.Grades = student.Grades;
            }
        }
        public void Delete(int id)
        {
            var student = GetbyId(id);
            if (student != null)
            {
                Students.Remove(student);
            }
        }
        //public void AddGrade(int id,Grade grade)
        //{
        //    var student = GetbyId(id);
        //    if (student != null)
        //    {
        //        student.Grades.Add(grade);
        //    }
        //}

    }
}
