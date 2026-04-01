using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace StudentManagementSystem
{
    class Program
    {
        static List<Student> students = new List<Student>();

        static void Main(string[] args)
        {
            Console.WriteLine("Student Management System.");
            int choice;
            do
            {
                Console.WriteLine("Menu:");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Remove Student");
                Console.WriteLine("3. Display All Students");
                Console.WriteLine("4. Search for Student");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");
                bool valid = int.TryParse(Console.ReadLine(), out choice);
                if (!valid) { Console.WriteLine("Invalid input. Try again."); continue; }

                switch (choice)
                {
                    case 1: AddStudent(); break;
                    case 2: RemoveStudent(); break;
                    case 3: DisplayAll(); break;
                    case 4: SearchStudent(); break;
                    case 5: Console.WriteLine("Exiting..."); break;
                    default: Console.WriteLine("Invalid choice. Try again."); break;
                }
            } while (choice != 5);
        }

        static void AddStudent()
        {
            Console.Write("Enter Student ID (Format S12345 Enter): ");
            string id = Console.ReadLine();

            if (!Regex.IsMatch(id, @"^S\d{5}$"))
            {
                Console.WriteLine(" Invalid ID format.");
                return;
            }

            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("How many grades? ");
            int gradeCount;
            if (!int.TryParse(Console.ReadLine(), out gradeCount) || gradeCount <= 0)
            {
                Console.WriteLine(" Invalid number of grades.");
                return;
            }

            int[] grades = new int[gradeCount];
            for (int i = 0; i < gradeCount; i++)
            {
                Console.Write($"Enter grade {i + 1}: ");
                try
                {
                    grades[i] = int.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine(" Invalid input. Grade must be a number.");
                    i--; // Repeat this grade entry
                }
            }

            students.Add(new Student(id, name, grades));
            Console.WriteLine(" Student added successfully.");
        }

        static void RemoveStudent()
        {
            Console.Write("Enter Student ID to remove: ");
            string id = Console.ReadLine();

            var student = students.FirstOrDefault(s => s.StudentID == id);
            if (student != null)
            {
                students.Remove(student);
                Console.WriteLine(" Student removed.");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }

        static void DisplayAll()
        {
            Console.WriteLine("\n--- Student List ---");
            foreach (var s in students)
            {
                Console.WriteLine($"ID: {s.StudentID,-8} | Name: {s.Name,-15} | Average: {s.GetAverageGrade(),6:F2}");
            }
        }

        static void SearchStudent()
        {
            Console.Write("Enter Student ID to search: ");
            string id = Console.ReadLine();

            var student = students.FirstOrDefault(s => s.StudentID == id);
            if (student != null)
            {
                Console.WriteLine($"ID: {student.StudentID}");
                Console.WriteLine($"Name: {student.Name}");
                Console.WriteLine($"Grades: {string.Join(", ", student.Grades)}");
                Console.WriteLine($"Average: {student.GetAverageGrade():F2}");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }
    }

    class Student
    {
        public string StudentID { get; set; }
        public string Name { get; set; }
        public int[] Grades { get; set; }

        public Student(string id, string name, int[] grades)
        {
            StudentID = id;
            Name = name;
            Grades = grades;
        }

        public double GetAverageGrade()
        {
            return Grades.Length > 0 ? Grades.Average() : 0;
        }

        ~Student()
        {
            Console.WriteLine("Destructor called. Student object destroyed.");
        }
    }
}

