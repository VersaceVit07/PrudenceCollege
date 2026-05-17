using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrudenceCollege
{
    public class Student
    {
        public string StudentID { get; set; }
        public string FullName { get; set; }
        public string Course { get; set; }
        public double AttendanceRate { get; set; }

        public Student(string studentID, string fullName, string course, double attendanceRate)
        {
            StudentID = studentID;
            FullName = fullName;
            Course = course;
            AttendanceRate = attendanceRate;
        }

        public string GetAcademicStatus()
        {
            return AttendanceRate < 80.0 ? "At Risk" : "Good Standing";
        }

        public void DisplayDetails()
        {
            string separator = new string('-', 45);
            Console.WriteLine(separator);
            Console.WriteLine($"  Student ID      : {StudentID}");
            Console.WriteLine($"  Full Name       : {FullName}");
            Console.WriteLine($"  Course          : {Course}");
            Console.WriteLine($"  Attendance Rate : {AttendanceRate:F1}%");
            Console.WriteLine($"  Academic Status : {GetAcademicStatus()}");
            Console.WriteLine(separator);
        }
    }
}