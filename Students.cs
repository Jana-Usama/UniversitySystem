using System;

namespace UniSystem
{
    internal class Students : UniversityMember
    {
        // attributes
        protected double _gpa;
        protected string _major = string.Empty;
        protected int _rank;

        // constructors
        public Students() : base()
        {
            _gpa = 0.0;
            _major = "N/A";
            _rank = 0;
        }

        public Students(string name, int id, string email, string phone, double gpa, string major)
            : base(name, id, email, phone)
        {
            _gpa = gpa;
            _major = major;
            _rank = 0;
        }

        // accessors
        public double Gpa
        {
            get { return _gpa; }
            set { _gpa = value; }
        }

        public string Major
        {
            get { return _major; }
            set { _major = value; }
        }

        public int Rank
        {
            get { return _rank; }
            set { _rank = value; }
        }

        // methods
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Major: " + Major);
            Console.WriteLine("GPA: " + Gpa);
            if (Rank > 0)
            {
                Console.WriteLine("Current Rank: " + Rank);
            }
            Console.WriteLine("-----------------------------");
        }
    }
}