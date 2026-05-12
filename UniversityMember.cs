using System;

namespace UniSystem
{
    internal class UniversityMember
    {
        // attributes
        protected string _name = string.Empty;
        protected int _id;
        protected string _email = string.Empty;
        protected string _phone = string.Empty;

        // constructors
        public UniversityMember()
        {
            _name = "N/A";
            _id = 0;
            _email = "N/A";
            _phone = "N/A";
        }

        public UniversityMember(string name, int id, string email, string phone)
        {
            _name = name;
            _id = id;
            _email = email;
            _phone = phone;
        }

        // accessors
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public string Phone
        {
            get { return _phone; }
            set { _phone = value; }
        }

        // methods
        public virtual void DisplayInfo()
        {
            Console.WriteLine("-----------------------------");
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("ID: " + Id);
            Console.WriteLine("Email: " + Email);
            Console.WriteLine("Phone: " + Phone);
        }
    }
}