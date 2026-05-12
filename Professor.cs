using System;
using System.Collections.Generic;

namespace UniSystem
{
    internal class Professor : UniversityMember
    {
        // attributes
        protected List<string> _subjects;

        // constructor
        public Professor(string name, int id, string email, string phone, List<string> subjects)
            : base(name, id, email, phone)
        {
            _subjects = subjects;
        }

        // accessors
        public List<string> Subjects
        {
            get { return _subjects; }
            set { _subjects = value; }
        }

        // methods
        public void AddSubject(string s)
        {
            _subjects.Add(s);
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("--- TEACHING COURSES ---");
            if (Subjects.Count > 0)
            {
                foreach (var s in Subjects) Console.WriteLine(" * " + s);
            }
            else
            {
                Console.WriteLine(" No courses assigned.");
            }
            Console.WriteLine("------------------------");
        }
    }
}