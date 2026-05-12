using System;
using System.Collections.Generic;

namespace UniSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            int role;
            bool valid;

            List<Students> allStudents = CSVReader.LoadStudents("students.csv");
            List<Professor> allProfessors = CSVReader.LoadProfessors("professors.csv");

            do
            {
                Console.Clear();
                Console.WriteLine("================================");
                Console.WriteLine("    UNIVERSITY SYSTEM LOGIN");
                Console.WriteLine("================================");
                Console.WriteLine("Welcome to Engineering Management System");
                Console.WriteLine("[1] Student\n[2] Professor\n[3] Administrator\n[0] Exit");
                Console.Write("\nSelect Role: ");

                do
                {
                    valid = int.TryParse(Console.ReadLine(), out role);
                    if (!valid || role < 0 || role > 3)
                    {
                        Console.WriteLine("Invalid choice! Enter 0-3:");
                        valid = false;
                    }
                } while (!valid);

                if (role == 1)
                {
                    Console.Write("Enter Student ID: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                        Students s = allStudents.Find(x => x.Id == id)!;
                        if (s != null) s.DisplayInfo();
                        else Console.WriteLine("ID not found.");
                    }
                }
                else if (role == 2)
                {
                    Console.Write("Enter Professor ID: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                        Professor p = allProfessors.Find(x => x.Id == id)!;
                        if (p != null) p.DisplayInfo();
                        else Console.WriteLine("ID not found.");
                    }
                }
                else if (role == 3)
                {
                    Administrator admin = new Administrator("System Admin", 100, "admin@univ.edu", "010");
                    admin.ManageStudents(allStudents, allProfessors);
                }

                if (role != 0)
                {
                    Console.WriteLine("\nPress Enter to return to menu...");
                    Console.ReadLine();
                }

            } while (role != 0);
        }
    }
}