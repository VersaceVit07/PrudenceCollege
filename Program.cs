using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrudenceCollege
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Prudence College - Student Management");
            Console.WriteLine();

            Student studentOne = new Student(
                studentID: "PC-2025-001",
                fullName: "Amara Nkosi",
                course: "BSc Computer Science",
                attendanceRate: 92.5
            );

            Student studentTwo = new Student(
                studentID: "PC-2025-002",
                fullName: "Liam Hamutenya",
                course: "BCom Accounting",
                attendanceRate: 67.3
            );

            Console.WriteLine("Student Records:");
            Console.WriteLine();

            studentOne.DisplayDetails();
            Console.WriteLine();
            studentTwo.DisplayDetails();

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}