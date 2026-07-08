using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_4
{
    internal class Student
    {
        // we use properties to access private variables outside the class
        // properties are wrappers around variables
        // properties has to public, they have 2 methods
        // get > used to return value of variable
        // set > put value in variable
        int rn;
        public int Rn
        {
            get
            {
                return rn;
            }
            set
            {
                rn = value;
            }
        }
        string name;
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }
        string dept;
        public string Dept
        {
            get
            {
                return dept;
            }
            set
            {
                dept = value;
            }
        }

    }

    class Dept
    {
        private int id;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        private string name;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int marks { get; private set; }
        public int Standard { get; set; }


    }
}
