using System;
using System.Collections.Generic;

namespace UniSystem
{
    internal class Course
    {
        // attributes
        protected string _courseName = string.Empty;
        protected Professor _professor = null!;
        protected List<Students> _students;

        // constructors
        public Course()
        {
            _courseName = "N/A";
            _students = new List<Students>();
        }

        public Course(string courseName, Professor professor)
        {
            _courseName = courseName;
            _professor = professor;
            _students = new List<Students>();
        }

        // accessors
        public string Course_Name
        {
            get { return _courseName; }
            set { _courseName = value; }
        }

        public Professor AssignedProfessor
        {
            get { return _professor; }
            set { _professor = value; }
        }

        // methods
        public void AddStudent(Students student)
        {
            _students.Add(student);
        }

        public void ShowCourseInfo()
        {
            Console.WriteLine("Course: " + Course_Name);
            Console.WriteLine("Professor: " + (_professor != null ? _professor.Name : "No Professor Assigned"));

            Console.WriteLine("\nStudents:");
            foreach (var s in _students)
            {
                Console.WriteLine(s.Name);
            }
        }
    }
}