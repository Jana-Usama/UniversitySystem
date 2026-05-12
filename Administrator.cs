using System;
using System.Collections.Generic;
using System.Linq;

namespace UniSystem
{
    internal class Administrator : UniversityMember
    {
        // constructor
        public Administrator(string name, int id, string email, string phone)
            : base(name, id, email, phone) { }

        // methods
        public void ManageStudents(List<Students> students, List<Professor> professors)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("ADMINISTRATOR CONTROL PANEL");
                Console.WriteLine(" [1] Search Student by ID");
                Console.WriteLine(" [2] Add New Student");
                Console.WriteLine(" [3] View All Students (Highest to Lowest GPA)");
                Console.WriteLine(" [4] View Top 10 Students");
                Console.WriteLine(" [5] Add Course to Professor");
                Console.WriteLine(" [6] Logout");
                Console.WriteLine("================================");
                Console.Write("Selection: ");

                string choice = Console.ReadLine() ?? string.Empty;

                switch (choice)
                {
                    case "1":
                        int sid = GetValidInt("Enter Student ID (1-400): ");
                        Students sFound = students.FirstOrDefault(s => s.Id == sid)!;
                        if (sFound != null) sFound.DisplayInfo();
                        else ErrorMessage("Student not found.");
                        break;

                    case "2":
                        AddNewStudent(students);
                        break;

                    case "3":
                        Console.WriteLine("\n--- All Students (Sorted by GPA) ---");
                        var sortedAll = students.OrderByDescending(s => s.Gpa).ToList();
                        foreach (var s in sortedAll)
                            Console.WriteLine("ID: " + s.Id + " | Name: " + s.Name + " | GPA: " + s.Gpa);
                        break;

                    case "4":
                        Console.WriteLine("\n--- Top 10 Students ---");
                        var top10 = students.OrderByDescending(s => s.Gpa).Take(10).ToList();
                        for (int i = 0; i < top10.Count; i++)
                            Console.WriteLine((i + 1) + ". " + top10[i].Name + " | GPA: " + top10[i].Gpa);
                        break;

                    case "5":
                        AssignCourse(professors);
                        break;

                    case "6":
                        back = true;
                        break;
                }
                if (!back) { Console.WriteLine("\nPress Enter to continue..."); Console.ReadLine(); }
            }
        }

        private void AddNewStudent(List<Students> students)
        {
            Console.WriteLine("\n--- Add New Student ---");
            string name = GetInput("Name: ");
            int id = GetValidInt("ID ( Greater than 400): ");

            string email;
            while (true)
            {
                email = GetInput("Email: ");
                if (email.Contains("@")) break;
                ErrorMessage("Invalid Email! Must contain '@'.");
            }

            string phone;
            while (true)
            {
                phone = GetInput("Phone Number: ");
                if (long.TryParse(phone, out _)) break;
                ErrorMessage("Invalid Phone! Use numbers only.");
            }

            string major = GetInput("Major: ");
            students.Add(new Students(name, id, email, phone, 0.0, major));

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✔ Student added successfully!");
            Console.ResetColor();
        }

        private void AssignCourse(List<Professor> professors)
        {
            int pid = GetValidInt("Professor ID (1001 - 1100): ");
            Professor p = professors.FirstOrDefault(x => x.Id == pid)!;
            if (p != null)
            {
                string course = GetInput("New Course Name: ");
                p.AddSubject(course);
                Console.WriteLine("✔ Course Assigned!");
            }
            else ErrorMessage("Professor not found.");
        }

        private string GetInput(string p) { Console.Write(p); return Console.ReadLine() ?? string.Empty; }

        private int GetValidInt(string p)
        {
            int res;
            while (true)
            {
                Console.Write(p);
                if (int.TryParse(Console.ReadLine(), out res)) return res;
                ErrorMessage("Invalid input! Enter a number.");
            }
        }

        private void ErrorMessage(string m)
        {
            Console.WriteLine("[!] " + m);
        }
    }
}