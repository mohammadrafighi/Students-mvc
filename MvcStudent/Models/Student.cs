using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MvcStudent.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Major { get; set; }
        public List<Grade> Grades { get; set; } = new List<Grade>();
        public double Average()
        {
            if (Grades == null || Grades.Count == 0)
            {
                return 0;
            }
            double sum = 0;
            foreach(var grade in Grades)
            {
                sum += grade.Score;
            }
             double average = sum / Grades.Count;
            return average;
        }
        //public enum MajorType
        //{
        //    Computer,
        //    English,
        //    Design
        //}

    }
}
